// <copyright file="StockAlertsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Reads the stock alerts of the dashboard (Laravel "DatabaseWmsOperationsFeed::stockAlerts"): low stock, expiring lots and quarantined stock.
/// </summary>
/// <param name="quants">The stock quants.</param>
/// <param name="bins">The bins.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="items">The stock items.</param>
/// <param name="rules">The reorder rules.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="locator">The bin locator.</param>
public sealed class StockAlertsReader(
    IRepository<StockQuant> quants,
    IRepository<WarehouseBin> bins,
    IRepository<StockLot> lots,
    IRepository<StockItem> items,
    IRepository<StockReorderRule> rules,
    IRepository<Warehouse> warehouses,
    BinLocator locator)
{
    private const string QuarantineBinType = "quarantine";
    private const string CriticalLevel = "critical";
    private const string LowLevel = "low";

    /// <summary>Reads the alerts.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="today">The day the alerts are read for.</param>
    /// <param name="horizonDays">How many days ahead a lot counts as expiring.</param>
    /// <param name="limit">The most rows of each list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alerts.</returns>
    public Task<StockAlertsDto> ReadAsync(Guid? warehouseId, DateOnly today, int horizonDays, int limit, CancellationToken cancellationToken) =>
        ReadCoreAsync(warehouseId, today, horizonDays, limit, cancellationToken);

    private static List<LowStockCandidate> LowStock(IReadOnlyList<StockReorderRule> ruleRows, IReadOnlyDictionary<Guid, StockItem> itemRows, IReadOnlyDictionary<Guid, string> warehouseNames, IReadOnlyList<Row> rows)
    {
        var available = new Dictionary<(Guid WarehouseId, Guid StockItemId), decimal>();
        foreach (var row in rows.Where(r => !r.IsQuarantined))
        {
            var key = (row.WarehouseId, row.Quant.StockItemId);
            available[key] = available.GetValueOrDefault(key) + row.Quant.QuantityOnHand - row.Quant.QuantityReserved;
        }

        var result = new List<LowStockCandidate>();
        foreach (var rule in ruleRows)
        {
            var stock = available.GetValueOrDefault((rule.WarehouseId, rule.StockItemId));
            if (!itemRows.TryGetValue(rule.StockItemId, out var item) || stock > rule.ReorderPoint)
            {
                continue;
            }

            var critical = stock <= rule.MinStockLevel;
            var dto = new LowStockRowDto(
                item.Id,
                item.Sku,
                item.Name,
                rule.WarehouseId,
                warehouseNames.GetValueOrDefault(rule.WarehouseId),
                DashboardFormat.Quantity(stock),
                DashboardFormat.Quantity(rule.ReorderPoint),
                DashboardFormat.Quantity(rule.MinStockLevel),
                critical ? CriticalLevel : LowLevel);
            result.Add(new LowStockCandidate(dto, stock, critical));
        }

        return result;
    }

    private static List<ExpiringCandidate> ExpiringLots(IReadOnlyList<Row> rows, IReadOnlyDictionary<Guid, StockItem> itemRows, DateOnly today, int horizonDays)
    {
        var horizon = today.AddDays(horizonDays);
        var result = new List<ExpiringCandidate>();
        foreach (var group in rows.Where(r => r.Lot is not null).GroupBy(r => r.Lot!.Id))
        {
            var lot = group.First().Lot!;
            var expiry = lot.ExpirationDate ?? lot.BestBeforeDate;
            if (expiry is not { } date || date > horizon || !itemRows.TryGetValue(lot.StockItemId, out var item))
            {
                continue;
            }

            var quantity = DashboardFormat.Quantity(group.Sum(r => r.Quant.QuantityOnHand));
            var dto = new ExpiringLotDto(lot.Id, lot.LotNumber, item.Id, item.Sku, item.Name, DashboardFormat.Day(date), date.DayNumber - today.DayNumber, quantity, lot.IsQuarantined);
            result.Add(new ExpiringCandidate(date, dto));
        }

        return result;
    }

    private static List<QuarantinedStockDto> Quarantined(IReadOnlyList<Row> rows, IReadOnlyDictionary<Guid, StockItem> itemRows)
    {
        var result = new List<QuarantinedStockDto>();
        var held = rows
            .Where(r => r.IsQuarantined && itemRows.ContainsKey(r.Quant.StockItemId))
            .OrderBy(r => itemRows[r.Quant.StockItemId].Sku, StringComparer.Ordinal)
            .GroupBy(r => (r.Quant.StockItemId, r.Quant.LotId));
        foreach (var group in held)
        {
            var item = itemRows[group.Key.StockItemId];
            var lot = group.First().Lot;
            var binCodes = group.Select(r => r.Bin.Code).Distinct(StringComparer.Ordinal).ToList();
            var quantity = DashboardFormat.Quantity(group.Sum(r => r.Quant.QuantityOnHand));
            result.Add(new QuarantinedStockDto(item.Id, item.Sku, item.Name, group.Key.LotId, lot?.LotNumber, lot?.QuarantineReason, lot?.QuarantinedAt, binCodes, quantity));
        }

        return result;
    }

    private async Task<StockAlertsDto> ReadCoreAsync(Guid? warehouseId, DateOnly today, int horizonDays, int limit, CancellationToken cancellationToken)
    {
        var quantRows = await quants.ListAsync(q => q.QuantityOnHand > 0m, cancellationToken).ConfigureAwait(false);
        var binIds = quantRows.Select(q => q.WarehouseBinId).Distinct().ToArray();
        var binRows = binIds.Length == 0 ? [] : (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        var located = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        var lotIds = quantRows.Where(q => q.LotId is not null).Select(q => q.LotId!.Value).Distinct().ToArray();
        var lotRows = lotIds.Length == 0 ? [] : (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var ruleRows = await rules.ListAsync(r => warehouseId == null || r.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
        var itemIds = quantRows.Select(q => q.StockItemId).Concat(ruleRows.Select(r => r.StockItemId)).Distinct().ToArray();
        var itemRows = itemIds.Length == 0 ? [] : (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var warehouseNames = (await warehouses.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Name);

        var rows = new List<Row>(quantRows.Count);
        foreach (var quant in quantRows)
        {
            if (!binRows.TryGetValue(quant.WarehouseBinId, out var bin) || !located.TryGetValue(bin.Id, out var location) || (warehouseId is { } wanted && location.WarehouseId != wanted))
            {
                continue;
            }

            var lot = quant.LotId is { } lotId ? lotRows.GetValueOrDefault(lotId) : null;
            var quarantined = string.Equals(bin.BinType, QuarantineBinType, StringComparison.Ordinal) || lot?.IsQuarantined == true;
            rows.Add(new Row(quant, bin, lot, location.WarehouseId, quarantined));
        }

        var low = LowStock(ruleRows, itemRows, warehouseNames, rows)
            .OrderByDescending(c => c.IsCritical)
            .ThenBy(c => c.Available)
            .ThenBy(c => c.Dto.Sku, StringComparer.Ordinal)
            .Select(c => c.Dto)
            .ToList();
        var expiring = ExpiringLots(rows, itemRows, today, horizonDays)
            .OrderBy(c => c.Expiry)
            .ThenBy(c => c.Dto.Sku, StringComparer.Ordinal)
            .Select(c => c.Dto)
            .ToList();
        var quarantinedStock = Quarantined(rows, itemRows);
        var totals = new StockAlertTotalsDto(
            low.Count,
            low.Count(r => string.Equals(r.Level, CriticalLevel, StringComparison.Ordinal)),
            expiring.Count(e => e.DaysLeft >= 0),
            expiring.Count(e => e.DaysLeft < 0),
            quarantinedStock.Count);
        return new StockAlertsDto(totals, low.Take(limit).ToList(), expiring.Take(limit).ToList(), quarantinedStock.Take(limit).ToList());
    }

    private sealed record Row(StockQuant Quant, WarehouseBin Bin, StockLot? Lot, Guid WarehouseId, bool IsQuarantined);

    private sealed record LowStockCandidate(LowStockRowDto Dto, decimal Available, bool IsCritical);

    private sealed record ExpiringCandidate(DateOnly Expiry, ExpiringLotDto Dto);
}
