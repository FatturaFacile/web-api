// <copyright file="StockValuationReporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Values the stock at a moment from the single ledger (the legacy "StockValuationReportService"): the quantities are what the bins held
/// then (today's quants with every later movement undone) and the unit cost follows the valuation method of the item.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="balances">The stock balances.</param>
/// <param name="locator">The bin locator.</param>
public sealed class StockValuationReporter(
    IRepository<Warehouse> warehouses,
    IRepository<StockItem> items,
    IRepository<StockItemCategory> categories,
    IRepository<StockMovement> movements,
    StockBalanceReader balances,
    BinLocator locator)
{
    /// <summary>
    /// Values the stock.
    /// </summary>
    /// <param name="moment">The moment (UTC).</param>
    /// <param name="warehouseId">The warehouse to limit the report to, or <see langword="null"/> for all of them.</param>
    /// <param name="forcedMethod">The canonical method that values every item instead of its own, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<ValuationReportDto> ReportAsync(DateTime moment, Guid? warehouseId, string? forcedMethod, CancellationToken cancellationToken) =>
        ReportCoreAsync(moment, warehouseId, forcedMethod, cancellationToken);

    /// <summary>
    /// Gets the unit cost of one item at a moment.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="method">The canonical method.</param>
    /// <param name="moment">The moment (UTC).</param>
    /// <param name="quantity">The quantity to value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The unit cost and its source.</returns>
    public Task<ValuationCost> UnitCostAtAsync(StockItem item, string method, DateTime moment, decimal quantity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return UnitCostCoreAsync(item, method, moment, quantity, cancellationToken);
    }

    private async Task<ValuationCost> UnitCostCoreAsync(StockItem item, string method, DateTime moment, decimal quantity, CancellationToken cancellationToken)
    {
        var history = await movements.ListAsync(m => m.StockItemId == item.Id && m.ExecutedAt <= moment, cancellationToken).ConfigureAwait(false);
        return ValuationCostCalculator.Calculate(item, method, quantity, history);
    }

    private async Task<ValuationReportDto> ReportCoreAsync(DateTime moment, Guid? warehouseId, string? forcedMethod, CancellationToken cancellationToken)
    {
        var selected = (await warehouses.ListAsync(w => warehouseId == null || w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
            .OrderBy(w => w.Code, StringComparer.Ordinal)
            .ToList();
        var stock = await balances.ReadAsync(moment, cancellationToken).ConfigureAwait(false);
        var located = await locator.LocateAsync([.. stock.Select(s => s.BinId).Distinct()], cancellationToken).ConfigureAwait(false);
        var wanted = selected.Select(w => w.Id).ToHashSet();
        var held = stock
            .Where(s => s.Quantity != 0m && located.TryGetValue(s.BinId, out var place) && wanted.Contains(place.WarehouseId))
            .GroupBy(s => (Item: s.StockItemId, Warehouse: located[s.BinId].WarehouseId))
            .Select(g => (g.Key.Item, g.Key.Warehouse, Quantity: g.Sum(s => s.Quantity)))
            .Where(g => g.Quantity != 0m)
            .ToList();

        var itemIds = held.Select(h => h.Item).Distinct().ToList();
        var stockItems = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var categoryIds = stockItems.Values.Select(i => i.CategoryId).Distinct().ToList();
        var categoryMethods = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.ValuationMethod);
        var history = (await movements.ListAsync(m => m.StockItemId != null && itemIds.Contains(m.StockItemId.Value) && m.ExecutedAt <= moment, cancellationToken).ConfigureAwait(false))
            .GroupBy(m => m.StockItemId!.Value)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<StockMovement>)[.. g]);

        var rows = new List<ValuationRowDto>();
        var perWarehouse = new Dictionary<Guid, decimal>();
        var total = 0m;
        foreach (var perItem in held.GroupBy(h => h.Item))
        {
            if (!stockItems.TryGetValue(perItem.Key, out var item))
            {
                continue;
            }

            var method = forcedMethod ?? ValuationMethods.Effective(item.ValuationMethod, categoryMethods.GetValueOrDefault(item.CategoryId)).Method;
            var itemQuantity = perItem.Sum(h => h.Quantity);
            var cost = ValuationCostCalculator.Calculate(item, method, itemQuantity, history.GetValueOrDefault(item.Id) ?? []);
            foreach (var (_, warehouse, quantity) in perItem)
            {
                var value = InventoryMath.ValueOf(quantity, cost.UnitCost);
                rows.Add(new ValuationRowDto(item.Id, item.Sku, item.Name, warehouse, InventoryMath.Quantity(quantity), cost.UnitCost, value, method, cost.Source));
                perWarehouse[warehouse] = perWarehouse.GetValueOrDefault(warehouse) + value;
                total += value;
            }
        }

        return new ValuationReportDto(
            moment,
            warehouseId,
            InventoryMath.Amount(total),
            [.. selected.Select(w => new ValuationWarehouseDto(w.Id, w.Code, InventoryMath.Amount(perWarehouse.GetValueOrDefault(w.Id))))],
            [.. rows.OrderBy(r => r.Sku, StringComparer.Ordinal).ThenBy(r => r.WarehouseId)]);
    }
}
