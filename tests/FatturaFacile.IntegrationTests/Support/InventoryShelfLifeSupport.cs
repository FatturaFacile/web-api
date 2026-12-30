// <copyright file="InventoryShelfLifeSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

#pragma warning disable S107 // test seeding helpers take what a scenario needs

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and reading helpers of the shelf-life dashboard, override log and quarantine sweep HTTP tests.
/// </summary>
public static class InventoryShelfLifeSupport
{
    /// <summary>
    /// Adds a lot with dates and its stock in a bin.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <param name="quantity">The quantity on hand.</param>
    /// <param name="expiration">The expiration date.</param>
    /// <param name="bestBefore">The best-before date.</param>
    /// <param name="production">The production date.</param>
    /// <param name="status">The compliance status.</param>
    /// <returns>The lot and its stock record.</returns>
    public static Task<DatedLot> AddDatedLotAsync(this ApiFactory factory, Guid tenantId, Guid itemId, Guid binId, string lotNumber, decimal quantity, DateOnly? expiration, DateOnly? bestBefore = null, DateOnly? production = null, string? status = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = new StockLot(itemId, lotNumber);
            lot.AssignTenant(tenantId);
            lot.SetDates(supplierLotNumber: null, manufacturingDate: null, expiration, bestBefore, receivedAt: null);
            lot.SetProductionDates(manufacturingDate: null, production, removalAlertDate: expiration);
            lot.Classify(isQuarantined: null, status);
            _ = ctx.StockLots.Add(lot);
            var quant = new StockQuant(binId, itemId, lot.Id);
            quant.AssignTenant(tenantId);
            quant.Add(quantity);
            _ = ctx.StockQuants.Add(quant);
            _ = await ctx.SaveChangesAsync();
            return new DatedLot(lot.Id, quant.Id);
        });
    }

    /// <summary>
    /// Moves the expiry day of a lot, as time passing after stock of it was reserved would.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lotId">The lot.</param>
    /// <param name="expiration">The new expiry day.</param>
    /// <returns>A task that completes when the lot is stored.</returns>
    public static Task ExpireLotAsync(this ApiFactory factory, Guid lotId, DateOnly expiration)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = await ctx.StockLots.IgnoreQueryFilters().FirstAsync(l => l.Id == lotId);
            lot.SetDates(supplierLotNumber: null, manufacturingDate: null, expiration, bestBeforeDate: null, receivedAt: null);
            lot.SetProductionDates(manufacturingDate: null, productionDate: null, removalAlertDate: expiration);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Sets the expiry basis, the shelf life and the costs of an item.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="expiryBasis">The expiry basis.</param>
    /// <param name="shelfLifeDays">The shelf life in days.</param>
    /// <param name="standardCost">The standard cost.</param>
    /// <param name="averageCost">The moving average cost.</param>
    /// <returns>A task that completes when the item is stored.</returns>
    public static Task SetItemShelfLifeAsync(this ApiFactory factory, Guid itemId, string? expiryBasis, int? shelfLifeDays, decimal standardCost, decimal averageCost)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId);
            item.SetPickingRules(pickingStrategy: null, shelfLifeTrackingMode: null, 0, expiryBasis);
            item.SetLogistics(new StockItemLogistics(shelfLifeDays, DefaultMinResidualPercent: null, AlertLeadDays: null, NetWeightKg: null, UnitsPerCarton: null, CartonsPerPallet: null, CartonTareKg: null, PalletTareKg: null));
            item.SetCostAndSize(standardCost, averageCost, weightKg: null, volumeM3: null);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Adds a bin in a new zone of a given type of a warehouse.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="zoneType">The zone type.</param>
    /// <returns>The bin.</returns>
    public static Task<Guid> AddZoneBinAsync(this ApiFactory factory, Guid tenantId, Guid warehouseId, string zoneType)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var zone = new WarehouseZone(warehouseId, "Z-" + suffix, "Zone " + suffix);
            zone.SetType(zoneType);
            zone.AssignTenant(tenantId);
            var aisle = new WarehouseAisle(zone.Id, "A-" + suffix);
            aisle.AssignTenant(tenantId);
            var rack = new WarehouseRack(aisle.Id, "R-" + suffix);
            rack.AssignTenant(tenantId);
            var bin = new WarehouseBin(rack.Id, "B-" + suffix, "BIN-" + suffix);
            bin.AssignTenant(tenantId);
            _ = ctx.WarehouseZones.Add(zone);
            _ = ctx.WarehouseAisles.Add(aisle);
            _ = ctx.WarehouseRacks.Add(rack);
            _ = ctx.WarehouseBins.Add(bin);
            _ = await ctx.SaveChangesAsync();
            return bin.Id;
        });
    }

    /// <summary>
    /// Adds a pick list with one pending pick stop that holds stock of a lot.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="binId">The bin to pick from.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="lotId">The lot.</param>
    /// <param name="quantity">The quantity to pick, held on the stock record.</param>
    /// <returns>The pick list and its stop.</returns>
    public static Task<PendingPick> AddPendingPickAsync(this ApiFactory factory, Guid tenantId, Guid warehouseId, Guid binId, Guid itemId, Guid lotId, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var list = new StockPickList(warehouseId, "PL-" + Guid.NewGuid().ToString("N")[..8]);
            list.AssignTenant(tenantId);
            var line = new StockPickLine(list.Id, itemId, binId, lotId, quantity, 1);
            line.AssignTenant(tenantId);
            _ = ctx.StockPickLists.Add(list);
            _ = ctx.StockPickLines.Add(line);
            var quant = await ctx.StockQuants.IgnoreQueryFilters().FirstAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.LotId == lotId);
            quant.SetReserved(quant.QuantityReserved + quantity);
            _ = await ctx.SaveChangesAsync();
            return new PendingPick(list.Id, line.Id);
        });
    }

    /// <summary>
    /// Adds an override log.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="authorizedBy">The user that authorised the override.</param>
    /// <param name="violation">The violation type.</param>
    /// <param name="reason">The reason code.</param>
    /// <param name="authorizedAt">When the override was authorised.</param>
    /// <param name="pickListId">The pick list, if any.</param>
    /// <param name="selectedLot">The lot that was picked, if any.</param>
    /// <returns>The log.</returns>
    public static Task<Guid> AddOverrideLogAsync(this ApiFactory factory, Guid tenantId, Guid itemId, Guid authorizedBy, string violation, string reason, DateTime authorizedAt, Guid? pickListId = null, Guid? selectedLot = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var log = new AllocationOverrideLog(violation, "warn_with_override", reason, "Because " + reason, authorizedBy, authorizedAt);
            log.AssignTenant(tenantId);
            log.ReferToDocuments(Guid.NewGuid(), salesOrderLineId: null, pickListId, pickLineId: null);
            log.ReferToStock(itemId, productId: null, selectedLot, selectedLot);
            log.Measure(5, 12.5m, 30, 50m);
            log.Request(authorizedBy, "10.0.0.9");
            _ = ctx.AllocationOverrideLogs.Add(log);
            _ = await ctx.SaveChangesAsync();
            return log.Id;
        });
    }

    /// <summary>
    /// Gets the state of a lot as stored.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lotId">The lot.</param>
    /// <returns>The compliance status, the quarantine flag and the quarantine bin.</returns>
    public static Task<LotState> LotStateAsync(this ApiFactory factory, Guid lotId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = await ctx.StockLots.IgnoreQueryFilters().FirstAsync(l => l.Id == lotId);
            return new LotState(lot.ComplianceStatus, lot.IsQuarantined, lot.QuarantineLocationId);
        });
    }

    /// <summary>
    /// Gets the quantity on hand of a lot in a bin.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="lotId">The lot.</param>
    /// <returns>The quantity on hand.</returns>
    public static Task<decimal> BinLotQuantityAsync(this ApiFactory factory, Guid binId, Guid lotId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.WarehouseBinId == binId && q.LotId == lotId).ToListAsync()).Sum(q => q.QuantityOnHand));
    }

    /// <summary>
    /// Gets where the stock of a lot is, by the type of the zone of its bin.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lotId">The lot.</param>
    /// <returns>The quantity on hand by zone type.</returns>
    public static Task<IReadOnlyDictionary<string, decimal>> LotQuantityByZoneAsync(this ApiFactory factory, Guid lotId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rows = await (from q in ctx.StockQuants.IgnoreQueryFilters()
                              where q.LotId == lotId && q.QuantityOnHand > 0
                              join b in ctx.WarehouseBins.IgnoreQueryFilters() on q.WarehouseBinId equals b.Id
                              join r in ctx.WarehouseRacks.IgnoreQueryFilters() on b.WarehouseRackId equals r.Id
                              join a in ctx.WarehouseAisles.IgnoreQueryFilters() on r.WarehouseAisleId equals a.Id
                              join z in ctx.WarehouseZones.IgnoreQueryFilters() on a.WarehouseZoneId equals z.Id
                              select new { z.ZoneType, q.QuantityOnHand }).ToListAsync();
            return (IReadOnlyDictionary<string, decimal>)rows.GroupBy(r => r.ZoneType, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Sum(r => r.QuantityOnHand), StringComparer.Ordinal);
        });
    }

    /// <summary>
    /// Gets the status of a pick stop.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lineId">The pick stop.</param>
    /// <returns>The status.</returns>
    public static Task<string> PickLineStatusAsync(this ApiFactory factory, Guid lineId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockPickLines.IgnoreQueryFilters().FirstAsync(l => l.Id == lineId)).Status);
    }
}
