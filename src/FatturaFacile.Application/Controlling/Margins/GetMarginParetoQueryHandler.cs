// <copyright file="GetMarginParetoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Handles <see cref="GetMarginParetoQuery"/>.</summary>
/// <param name="reader">The reader of the facts.</param>
public sealed class GetMarginParetoQueryHandler(MarginReader reader) : IRequestHandler<GetMarginParetoQuery, MarginParetoDto>
{
    /// <inheritdoc/>
    public Task<MarginParetoDto> Handle(GetMarginParetoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private static int Count(IReadOnlyList<MarginRowDto> rows, string abcClass) =>
        rows.Count(r => string.Equals(r.AbcClass, abcClass, StringComparison.Ordinal));

    private static List<MarginOutlierDto> Outliers(IReadOnlyList<MarginRowDto> rows, decimal overallPercent) =>
    [
        .. rows
            .Where(r => r.Metrics.NetRevenue > 0m && (r.Metrics.MarginPercent < 0m || r.Metrics.MarginPercent < overallPercent / 2m))
            .Select(r => new MarginOutlierDto(r.Key, r.Label, r.Metrics.NetRevenue, r.Metrics.Margin, r.Metrics.MarginPercent)),
    ];

    private async Task<MarginParetoDto> HandleCoreAsync(MarginFilter filter, CancellationToken cancellationToken)
    {
        var selection = reader.Select(filter);
        var groupBy = filter.GroupBy ?? "product";
        var facts = await reader.ReadAsync(selection, selection.From, selection.To, cancellationToken).ConfigureAwait(false);
        var rows = MarginRanking.Classify(await reader.RowsAsync(facts, groupBy, MarginContract.Column(groupBy, 0), selection.Tier, cancellationToken).ConfigureAwait(false));
        var totals = MarginCalculator.Metrics(facts, selection.Tier);
        return new MarginParetoDto
        {
            GroupBy = groupBy,
            MarginTier = selection.Tier,
            Totals = totals,
            ClassCounts = new MarginClassCountsDto(Count(rows, "A"), Count(rows, "B"), Count(rows, "C")),
            Curve = [.. rows.Select(r => new MarginCurvePointDto(r.Key, r.Label, r.Metrics.NetRevenue, r.CumulativeShare, r.AbcClass))],
            Outliers = Outliers(rows, totals.MarginPercent),
        };
    }
}
