// <copyright file="GetMarginSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Handles <see cref="GetMarginSummaryQuery"/>.</summary>
/// <param name="reader">The reader of the facts.</param>
public sealed class GetMarginSummaryQueryHandler(MarginReader reader) : IRequestHandler<GetMarginSummaryQuery, MarginSummaryDto>
{
    /// <inheritdoc/>
    public Task<MarginSummaryDto> Handle(GetMarginSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(reader.Select(request.Filter), cancellationToken);
    }

    private async Task<MarginSummaryDto> HandleCoreAsync(MarginSelection selection, CancellationToken cancellationToken)
    {
        var rows = await reader.ReadAsync(selection, selection.From, selection.To, cancellationToken).ConfigureAwait(false);
        var summary = new MarginSummaryDto
        {
            DateFrom = selection.From,
            DateTo = selection.To,
            MarginTier = selection.Tier,
            CompareMode = selection.CompareMode,
            Totals = MarginCalculator.Metrics(rows, selection.Tier),
        };
        if (string.Equals(selection.CompareMode, MarginContract.NoComparison, StringComparison.Ordinal))
        {
            return summary;
        }

        var previous = selection.BaselinePeriod() is { } period
            ? await reader.ReadAsync(selection, period.From, period.To, cancellationToken).ConfigureAwait(false)
            : [];
        var baseline = MarginCalculator.Metrics(previous, selection.Tier);
        return summary with { Baseline = baseline, Deltas = MarginCalculator.Deltas(summary.Totals, baseline) };
    }
}
