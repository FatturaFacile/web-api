// <copyright file="InventoryMovesDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Stock movements by type, item and day; the valuation is visible only to roles that can write inventory.</summary>
/// <param name="movements">The movements.</param>
/// <param name="items">The stock items.</param>
/// <param name="loader">The shared reader.</param>
public sealed class InventoryMovesDatasetSource(
    IRepository<StockMovement> movements,
    IRepository<StockItem> items,
    SemanticLoader loader) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "inventory_moves",
        "Inventory movements",
        "Stock movements by type, item and day. The valuation of a movement is a cost figure: it is visible only to roles that can write inventory data.",
        "inventory",
        "executed_at",
        [
            new("executed_at", "Movement date", SemanticFieldTypes.Date),
            new("movement_type", "Movement type"),
            new("origin_document_type", "Origin document"),
            new("sku", "SKU"),
            new("item", "Item"),
            new("uom", "Unit of measure"),
        ],
        [
            new("quantity", "Quantity", MeasureUnits.Quantity),
            new("total_valuation", "Valuation", MeasureUnits.Currency, RequiresWrite: true),
            new("average_unit_cost", "Average unit cost", MeasureUnits.Currency, MeasureAggregation.Average, RequiresWrite: true),
            new("movement_count", "Movements", MeasureUnits.Count, MeasureAggregation.Count),
        ]);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        var start = window?.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = window?.To.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
        var found = await SemanticLoader
            .ReadAsync(movements, m => start == null || (m.ExecutedAt >= start && m.ExecutedAt <= end), cancellationToken)
            .ConfigureAwait(false);
        var ids = found.Where(m => m.StockItemId != null).Select(m => m.StockItemId!.Value).Distinct().ToList();
        var names = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var rows = new List<IReadOnlyDictionary<string, object?>>(found.Count);
        foreach (var movement in found)
        {
            var item = movement.StockItemId is { } id ? names.GetValueOrDefault(id) : null;
            if (item is not null && !loader.InScope(item.CompanyId))
            {
                continue;
            }

            rows.Add(SemanticRows.Row(
                ("executed_at", movement.ExecutedAt is { } at ? DateOnly.FromDateTime(at) : null),
                ("movement_type", movement.MovementType),
                ("origin_document_type", movement.OriginDocumentType),
                ("sku", item?.Sku),
                ("item", item?.Name),
                ("uom", movement.Uom),
                ("quantity", movement.Quantity),
                ("total_valuation", movement.TotalValuation),
                ("average_unit_cost", movement.UnitCost),
                ("movement_count", null)));
        }

        return rows;
    }
}
