// <copyright file="InventoryPeriodValuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Book;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Values what a warehouse holds at the moment of a closing (the legacy "StockValuationService::capturePeriodicSnapshot"): one line per
/// item with stock there, at the unit cost of the valuation method of its category. There are no cost layers yet, so a FIFO or
/// weighted average item is valued at its moving average cost and a standard cost item at its standard cost, as in the inventory book.
/// </summary>
/// <param name="balances">The stock balances.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="catalog">The master data of the book.</param>
public sealed class InventoryPeriodValuer(StockBalanceReader balances, BinLocator locator, InventoryBookCatalog catalog)
{
    /// <summary>
    /// Values a warehouse.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valuation lines, ordered by SKU.</returns>
    public Task<IReadOnlyList<InventoryPeriodValuation>> ValueAsync(Guid warehouseId, CancellationToken cancellationToken) =>
        ValueCoreAsync(warehouseId, cancellationToken);

    private async Task<IReadOnlyList<InventoryPeriodValuation>> ValueCoreAsync(Guid warehouseId, CancellationToken cancellationToken)
    {
        var stock = await balances.ReadAsync(asOf: null, cancellationToken).ConfigureAwait(false);
        var located = await locator.LocateAsync([.. stock.Select(s => s.BinId).Distinct()], cancellationToken).ConfigureAwait(false);
        var quantities = stock
            .Where(s => located.TryGetValue(s.BinId, out var place) && place.WarehouseId == warehouseId)
            .GroupBy(s => s.StockItemId)
            .Select(g => (ItemId: g.Key, Quantity: g.Sum(s => s.Quantity)))
            .Where(q => q.Quantity > 0m)
            .ToList();
        if (quantities.Count == 0)
        {
            return [];
        }

        var data = await catalog.LoadAsync([.. quantities.Select(q => q.ItemId)], [], [], cancellationToken).ConfigureAwait(false);
        var lines = new List<(string Sku, InventoryPeriodValuation Line)>();
        foreach (var (itemId, total) in quantities)
        {
            if (!data.Items.TryGetValue(itemId, out var item))
            {
                continue;
            }

            var method = data.Methods.GetValueOrDefault(item.CategoryId) ?? StockItemCategory.DefaultValuationMethod;
            var unitCost = InventoryMath.Quantity(string.Equals(method, InventoryBookBuilder.StandardCost, StringComparison.Ordinal) ? item.StandardCost : item.CurrentMovingAverageCost);
            var quantity = InventoryMath.Quantity(total);
            lines.Add((item.Sku, new InventoryPeriodValuation(itemId, method, quantity, unitCost, InventoryMath.ValueOf(quantity, unitCost))));
        }

        return
        [
            .. lines
                .OrderBy(l => l.Sku, StringComparer.Ordinal)
                .ThenBy(l => l.Line.StockItemId)
                .Select(l => l.Line),
        ];
    }
}
