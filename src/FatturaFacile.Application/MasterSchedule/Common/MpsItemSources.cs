// <copyright file="MpsItemSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>Reads the stock, forecasts, sales targets and confirmed orders of an item.</summary>
/// <param name="stockItems">The stock items.</param>
/// <param name="quants">The stock.</param>
/// <param name="zones">The warehouse zones.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="racks">The racks.</param>
/// <param name="bins">The bins.</param>
/// <param name="forecasts">The demand forecasts.</param>
/// <param name="targets">The sales targets.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="lines">The sales order lines.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one read, injected.")]
public sealed class MpsItemSources(
    IRepository<StockItem> stockItems,
    IRepository<StockQuant> quants,
    IRepository<WarehouseZone> zones,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseBin> bins,
    IRepository<ManufacturingDemandForecast> forecasts,
    IRepository<SalesTarget> targets,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> lines)
{
    /// <summary>Reads the free stock of an item, in one warehouse or in all.</summary>
    /// <param name="item">The item.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The free quantity.</returns>
    public Task<decimal> OnHandAsync(ManufacturingItem item, Guid? warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return OnHandAsyncCoreAsync(item, warehouseId, cancellationToken);
    }

    /// <summary>Reads the demand forecasts of an item per period.</summary>
    /// <param name="item">The item.</param>
    /// <param name="periods">The periods.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity per period index, only for periods with a forecast.</returns>
    public Task<IReadOnlyDictionary<int, decimal>> ForecastAsync(ManufacturingItem item, IReadOnlyList<MpsPeriod> periods, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(periods);
        return ForecastAsyncCoreAsync(item, periods, cancellationToken);
    }

    /// <summary>Turns the share of the sales targets into units; representative targets win over team targets.</summary>
    /// <param name="item">The item.</param>
    /// <param name="sharePct">The share.</param>
    /// <param name="periods">The periods.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity per period index.</returns>
    public Task<IReadOnlyDictionary<int, decimal>> QuotaAsync(ManufacturingItem item, decimal sharePct, IReadOnlyList<MpsPeriod> periods, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(periods);
        return QuotaAsyncCoreAsync(item, sharePct, periods, cancellationToken);
    }

    /// <summary>Reads the open quantity of confirmed orders per period; past due counts in the first one.</summary>
    /// <param name="item">The item.</param>
    /// <param name="periods">The periods.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity per period index.</returns>
    public Task<IReadOnlyDictionary<int, decimal>> FirmOrdersAsync(ManufacturingItem item, IReadOnlyList<MpsPeriod> periods, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(periods);
        return FirmOrdersAsyncCoreAsync(item, periods, cancellationToken);
    }

    private async Task<decimal> OnHandAsyncCoreAsync(ManufacturingItem item, Guid? warehouseId, CancellationToken cancellationToken)
    {
        if (item.StockItemId is not { } stockId)
        {
            return 0m;
        }

        var rows = await quants.ListAsync(q => q.StockItemId == stockId, cancellationToken).ConfigureAwait(false);
        if (warehouseId is { } warehouse)
        {
            var zoneIds = (await zones.ListAsync(z => z.WarehouseId == warehouse, cancellationToken).ConfigureAwait(false)).Select(z => z.Id).ToList();
            var aisleIds = (await aisles.ListAsync(a => zoneIds.Contains(a.WarehouseZoneId), cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToList();
            var rackIds = (await racks.ListAsync(r => aisleIds.Contains(r.WarehouseAisleId), cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToList();
            var binIds = (await bins.ListAsync(b => rackIds.Contains(b.WarehouseRackId), cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToHashSet();
            rows = [.. rows.Where(q => binIds.Contains(q.WarehouseBinId))];
        }

        return Math.Max(0m, rows.Sum(q => q.QuantityOnHand - q.QuantityReserved));
    }

    private async Task<IReadOnlyDictionary<int, decimal>> ForecastAsyncCoreAsync(ManufacturingItem item, IReadOnlyList<MpsPeriod> periods, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var from = periods[0].Start;
        var to = periods[^1].End;
        var rows = await forecasts.ListAsync(f => f.ItemId == itemId && f.ForecastDate >= from && f.ForecastDate <= to, cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(f => periods.First(p => p.Contains(f.ForecastDate)).Index).ToDictionary(g => g.Key, g => g.Sum(f => f.Quantity));
    }

    private async Task<IReadOnlyDictionary<int, decimal>> QuotaAsyncCoreAsync(ManufacturingItem item, decimal sharePct, IReadOnlyList<MpsPeriod> periods, CancellationToken cancellationToken)
    {
        var unitValue = item.ExwPrice > 0m ? item.ExwPrice : item.StandardUnitCost;
        var result = new Dictionary<int, decimal>();
        if (sharePct <= 0m || unitValue <= 0m)
        {
            return result;
        }

        var from = periods[0].Start;
        var to = periods[^1].End;
        var all = await targets.ListAsync(t => t.PeriodEnd >= from && t.PeriodStart <= to, cancellationToken).ConfigureAwait(false);
        var byPerson = all.Where(t => t.SalesRepresentativeId != null).ToList();
        foreach (var target in byPerson.Count > 0 ? byPerson : [.. all])
        {
            var length = target.PeriodEnd.DayNumber - target.PeriodStart.DayNumber + 1;
            foreach (var period in periods)
            {
                var overlap = period.OverlapDays(target.PeriodStart, target.PeriodEnd);
                if (overlap > 0)
                {
                    result[period.Index] = result.GetValueOrDefault(period.Index) + (target.TargetAmount * overlap / length * sharePct / 100m / unitValue);
                }
            }
        }

        return result.ToDictionary(p => p.Key, p => Math.Round(p.Value, 4, MidpointRounding.AwayFromZero));
    }

    private async Task<IReadOnlyDictionary<int, decimal>> FirmOrdersAsyncCoreAsync(ManufacturingItem item, IReadOnlyList<MpsPeriod> periods, CancellationToken cancellationToken)
    {
        var result = new Dictionary<int, decimal>();
        var productId = item.ProductId;
        if (productId is null && item.StockItemId is { } stockId)
        {
            productId = (await stockItems.GetByIdAsync(stockId, cancellationToken).ConfigureAwait(false))?.ProductId;
        }

        if (productId is not { } product)
        {
            return result;
        }

        var rows = await lines.ListAsync(l => l.ProductId == product, cancellationToken).ConfigureAwait(false);
        var orderIds = rows.Select(l => l.SalesOrderId).Distinct().ToList();
        var open = (await orders.ListAsync(
            o => orderIds.Contains(o.Id) && (o.Status == SalesOrderStatus.Confirmed || o.Status == SalesOrderStatus.InProduction), cancellationToken).ConfigureAwait(false))
            .ToDictionary(o => o.Id);
        foreach (var line in rows)
        {
            var quantity = line.Quantity - line.QuantityDelivered;
            if (quantity <= 0m || !open.TryGetValue(line.SalesOrderId, out var order))
            {
                continue;
            }

            var date = order.DueDate ?? order.Date;
            var period = date < periods[0].Start ? periods[0] : periods.FirstOrDefault(p => p.Contains(date));
            if (period is not null)
            {
                result[period.Index] = result.GetValueOrDefault(period.Index) + quantity;
            }
        }

        return result;
    }
}
