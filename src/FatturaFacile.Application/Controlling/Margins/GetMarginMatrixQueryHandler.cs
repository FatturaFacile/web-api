// <copyright file="GetMarginMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Handles <see cref="GetMarginMatrixQuery"/>.</summary>
/// <param name="reader">The reader of the facts.</param>
/// <param name="labels">The labels of the keys.</param>
public sealed class GetMarginMatrixQueryHandler(MarginReader reader, MarginLabels labels) : IRequestHandler<GetMarginMatrixQuery, MarginMatrixDto>
{
    /// <inheritdoc/>
    public Task<MarginMatrixDto> Handle(GetMarginMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private static decimal CellValue(MarginMetricsDto metrics, string measure) => MarginCalculator.SortValue(metrics, measure);

    private async Task<MarginMatrixDto> HandleCoreAsync(MarginFilter filter, CancellationToken cancellationToken)
    {
        var selection = reader.Select(filter);
        var rowDimension = filter.RowDimension ?? "product_family";
        var colDimension = filter.ColDimension ?? "customer";
        var measure = filter.Measure ?? "margin_percent";
        var rowColumn = MarginContract.Column(rowDimension, 0);
        var colColumn = MarginContract.Column(colDimension, 0);
        var facts = await reader.ReadAsync(selection, selection.From, selection.To, cancellationToken).ConfigureAwait(false);
        var cells = facts
            .GroupBy(f => (Row: MarginFacts.Key(f, rowColumn), Col: MarginFacts.Key(f, colColumn)))
            .OrderBy(g => g.Key.Row, StringComparer.Ordinal)
            .ThenBy(g => g.Key.Col, StringComparer.Ordinal)
            .Select(g =>
            {
                var metrics = MarginCalculator.Metrics([.. g], selection.Tier);
                return new MarginCellDto(g.Key.Row, g.Key.Col, CellValue(metrics, measure), metrics);
            })
            .ToList();
        return new MarginMatrixDto
        {
            RowDimension = rowDimension,
            ColDimension = colDimension,
            Measure = measure,
            MarginTier = selection.Tier,
            Rows = await KeysAsync(rowDimension, cells.Select(c => c.Row), cancellationToken).ConfigureAwait(false),
            Columns = await KeysAsync(colDimension, cells.Select(c => c.Col), cancellationToken).ConfigureAwait(false),
            Cells = cells,
        };
    }

    private async Task<IReadOnlyList<MarginKeyDto>> KeysAsync(string dimension, IEnumerable<string> keys, CancellationToken cancellationToken)
    {
        var distinct = keys.Distinct(StringComparer.Ordinal).ToList();
        var names = await labels.ResolveAsync(dimension, distinct, cancellationToken).ConfigureAwait(false);
        return distinct.ConvertAll(k => new MarginKeyDto(k, names.TryGetValue(k, out var name) ? name : k));
    }
}
