// <copyright file="InventoryDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Stock on hand today, valued at the moving average cost of the item.</summary>
/// <param name="quants">The stock quants.</param>
/// <param name="items">The stock items.</param>
/// <param name="loader">The shared reader.</param>
public sealed class InventoryDatasetSource(IRepository<StockQuant> quants, IRepository<StockItem> items, SemanticLoader loader) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "inventory",
        "Inventory",
        "Stock on hand today, valued at the moving average cost of the item. It describes the present and has no period.",
        "inventory",
        PeriodDimension: null,
        [
            new("sku", "SKU"),
            new("item", "Item"),
            new("uom", "Unit of measure"),
            new("abc_class", "ABC class"),
            new("tracking_type", "Tracking"),
            new("is_active", "Item active", SemanticFieldTypes.Boolean),
        ],
        [
            new("quantity_on_hand", "Quantity on hand", MeasureUnits.Quantity),
            new("quantity_reserved", "Quantity reserved", MeasureUnits.Quantity),
            new("stock_value", "Stock value", MeasureUnits.Currency),
            new("item_count", "Items", MeasureUnits.Count, MeasureAggregation.CountDistinct),
        ]);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        // Decimal predicates are not portable between SQLite and PostgreSQL: the positive quants are picked in memory.
        var all = await SemanticLoader.ReadAsync(quants, predicate: null, cancellationToken).ConfigureAwait(false);
        var onHand = all.Where(q => q.QuantityOnHand > 0m && loader.InScope(q.CompanyId)).ToList();
        var ids = onHand.Select(q => q.StockItemId).Distinct().ToList();
        var found = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .Where(i => loader.InScope(i.CompanyId))
            .ToDictionary(i => i.Id);
        var rows = new List<IReadOnlyDictionary<string, object?>>(onHand.Count);
        foreach (var quant in onHand)
        {
            if (!found.TryGetValue(quant.StockItemId, out var item))
            {
                continue;
            }

            rows.Add(SemanticRows.Row(
                ("sku", item.Sku),
                ("item", item.Name),
                ("uom", item.Uom),
                ("abc_class", item.AbcClass),
                ("tracking_type", item.TrackingType),
                ("is_active", item.IsActive),
                ("quantity_on_hand", quant.QuantityOnHand),
                ("quantity_reserved", quant.QuantityReserved),
                ("stock_value", quant.QuantityOnHand * item.CurrentMovingAverageCost),
                ("item_count", item.Id)));
        }

        return rows;
    }
}
