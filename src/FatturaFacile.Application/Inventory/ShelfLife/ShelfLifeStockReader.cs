// <copyright file="ShelfLifeStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Reads the stock of the dated lots with the item, bin, zone and warehouse of each stock record (the base query of the legacy
/// "ShelfLifeDashboardService").
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="lots">The lots.</param>
/// <param name="items">The items.</param>
/// <param name="binZones">The bins with their zones.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class ShelfLifeStockReader(
    IRepository<StockQuant> quants,
    IRepository<StockLot> lots,
    IRepository<StockItem> items,
    BinZoneReader binZones,
    IRepository<Warehouse> warehouses)
{
    /// <summary>
    /// The zones that hold stock set apart from picking.
    /// </summary>
    public static readonly IReadOnlyList<string> SegregatedZones = ["quarantine", "scrap_expired"];

    /// <summary>
    /// Applies the filters.
    /// </summary>
    /// <param name="rows">The rows.</param>
    /// <param name="criteria">The filters.</param>
    /// <param name="today">The day the traffic light is judged on.</param>
    /// <param name="withTrafficLight">Whether the traffic-light filter applies (the KPIs do not use it).</param>
    /// <returns>The filtered rows.</returns>
    public static IQueryable<ShelfLifeStockRow> Apply(IQueryable<ShelfLifeStockRow> rows, ShelfLifeFilter criteria, DateOnly today, bool withTrafficLight)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(criteria);
        if (criteria.WarehouseId is { } warehouseId)
        {
            rows = rows.Where(r => r.WarehouseId == warehouseId);
        }

        if (criteria.StockItemId is { } itemId)
        {
            rows = rows.Where(r => r.StockItemId == itemId);
        }

        if (criteria.Status is { } status)
        {
            rows = rows.Where(r => r.ComplianceStatus == status);
        }

        if (criteria.Search is { } search)
        {
            var needle = search.ToLowerInvariant();
            rows = rows.Where(r => r.LotNumber.ToLowerInvariant().Contains(needle) || r.ItemName.ToLowerInvariant().Contains(needle) || r.Sku.ToLowerInvariant().Contains(needle));
        }

        return withTrafficLight && criteria.TrafficLight is { } light ? ByTrafficLight(rows, light, today) : rows;
    }

    /// <summary>
    /// Gets the unit cost of the item of a row: the moving average cost, or the standard cost when there is none.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns>The unit cost.</returns>
    public static decimal UnitCost(ShelfLifeStockRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return row.MovingAverageCost != 0m ? row.MovingAverageCost : row.StandardCost;
    }

    /// <summary>
    /// Builds the query over the stock records with stock on hand of lots that have a governing date.
    /// </summary>
    /// <returns>The query.</returns>
    public IQueryable<ShelfLifeStockRow> Rows() =>
        (from q in quants.Query()
         where q.LotId != null && q.QuantityOnHand > 0m
         join l in lots.Query() on q.LotId!.Value equals l.Id
         join i in items.Query() on q.StockItemId equals i.Id
         join b in binZones.Rows() on q.WarehouseBinId equals b.BinId
         join w in warehouses.Query() on b.WarehouseId equals w.Id
         select new ShelfLifeStockRow
         {
             QuantId = q.Id,
             LotId = l.Id,
             LotNumber = l.LotNumber,
             ProductionDate = l.ProductionDate,
             BestBeforeDate = l.BestBeforeDate,
             ExpirationDate = l.ExpirationDate,
             RemovalAlertDate = l.RemovalAlertDate,
             ComplianceStatus = l.ComplianceStatus,
             GoverningDate = i.ExpiryBasis == ShelfLifeCalculator.BestBeforeBasis ? l.BestBeforeDate ?? l.ExpirationDate : l.ExpirationDate ?? l.BestBeforeDate,
             StockItemId = i.Id,
             Sku = i.Sku,
             ItemName = i.Name,
             ShelfLifeDays = i.ShelfLifeDays,
             MovingAverageCost = i.CurrentMovingAverageCost,
             StandardCost = i.StandardCost,
             WarehouseId = w.Id,
             WarehouseName = w.Name,
             BinId = b.BinId,
             BinCode = b.BinCode,
             ZoneType = b.ZoneType,
             QuantityOnHand = q.QuantityOnHand,
             QuantityReserved = q.QuantityReserved,
         }).Where(r => r.GoverningDate != null);

    private static IQueryable<ShelfLifeStockRow> ByTrafficLight(IQueryable<ShelfLifeStockRow> rows, string light, DateOnly today)
    {
        var soon = today.AddDays(ShelfLifeTrafficLight.YellowFromDays);
        var far = today.AddDays(ShelfLifeTrafficLight.GreenAboveDays);
        return light switch
        {
            ShelfLifeTrafficLight.Black => rows.Where(r => r.GoverningDate < today),
            ShelfLifeTrafficLight.Red => rows.Where(r => r.GoverningDate >= today && r.GoverningDate < soon),
            ShelfLifeTrafficLight.Yellow => rows.Where(r => r.GoverningDate >= soon && r.GoverningDate <= far),
            _ => rows.Where(r => r.GoverningDate > far),
        };
    }
}
