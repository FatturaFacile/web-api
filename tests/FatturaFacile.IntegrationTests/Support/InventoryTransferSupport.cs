// <copyright file="InventoryTransferSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads the stock the handheld terminal and transfer order tests work on.
/// </summary>
public static class InventoryTransferSupport
{
    /// <summary>
    /// Adds a warehouse with one storage bin.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The warehouse and its bin.</returns>
    public static Task<(Guid Warehouse, Guid Bin)> AddTransferWarehouseAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse($"DW-{suffix}", $"Destination {suffix}");
            warehouse.AssignTenant(tenantId);
            _ = ctx.Warehouses.Add(warehouse);
            _ = await ctx.SaveChangesAsync();
            var zone = new WarehouseZone(warehouse.Id, "DZ", "Destination zone");
            zone.AssignTenant(tenantId);
            var aisle = new WarehouseAisle(zone.Id, "DA");
            aisle.AssignTenant(tenantId);
            var rack = new WarehouseRack(aisle.Id, "DR");
            rack.AssignTenant(tenantId);
            var bin = new WarehouseBin(rack.Id, "DB1", $"DBIN-{suffix}");
            bin.AssignTenant(tenantId);
            _ = ctx.WarehouseZones.Add(zone);
            _ = ctx.WarehouseAisles.Add(aisle);
            _ = ctx.WarehouseRacks.Add(rack);
            _ = ctx.WarehouseBins.Add(bin);
            _ = await ctx.SaveChangesAsync();
            return (warehouse.Id, bin.Id);
        });
    }

    /// <summary>
    /// Adds stock of an item without lot to a bin.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="quantity">The quantity on hand.</param>
    /// <returns>A task that completes when the stock is stored.</returns>
    public static Task AddLotlessStockAsync(this ApiFactory factory, Guid tenantId, Guid binId, Guid itemId, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var quant = new StockQuant(binId, itemId, lotId: null);
            quant.AssignTenant(tenantId);
            quant.Add(quantity);
            _ = ctx.StockQuants.Add(quant);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Gets the barcode of a bin.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="binId">The bin.</param>
    /// <returns>The barcode.</returns>
    public static Task<string> BinBarcodeAsync(this ApiFactory factory, Guid binId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.WarehouseBins.IgnoreQueryFilters().FirstAsync(b => b.Id == binId)).Barcode);
    }

    /// <summary>
    /// Gets the SKU of an item.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>The SKU.</returns>
    public static Task<string> ItemSkuAsync(this ApiFactory factory, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId)).Sku);
    }

    /// <summary>
    /// Gets the number of a lot.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="lotId">The lot.</param>
    /// <returns>The lot number.</returns>
    public static Task<string> LotNumberAsync(this ApiFactory factory, Guid lotId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockLots.IgnoreQueryFilters().FirstAsync(l => l.Id == lotId)).LotNumber);
    }

    /// <summary>
    /// Finds a lot of an item by its number.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="number">The lot number.</param>
    /// <returns>The lot with its expiration date, or <see langword="null"/>.</returns>
    public static Task<(Guid Id, DateOnly? Expiration)?> FindLotAsync(this ApiFactory factory, Guid itemId, string number)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = await ctx.StockLots.IgnoreQueryFilters().FirstOrDefaultAsync(l => l.StockItemId == itemId && l.LotNumber == number);
            return lot is null ? ((Guid, DateOnly?)?)null : (lot.Id, lot.ExpirationDate);
        });
    }

    /// <summary>
    /// Gets the quantity on hand of an item in a bin, over every lot.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>The quantity.</returns>
    public static Task<decimal> BinItemOnHandAsync(this ApiFactory factory, Guid binId, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.WarehouseBinId == binId && q.StockItemId == itemId).ToListAsync()).Sum(q => q.QuantityOnHand));
    }

    /// <summary>
    /// Gets the quantity of an item that waits on the transit bins.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>The quantity in transit.</returns>
    public static Task<decimal> InTransitAsync(this ApiFactory factory, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await (from q in ctx.StockQuants.IgnoreQueryFilters()
                                                               where q.StockItemId == itemId
                                                               join b in ctx.WarehouseBins.IgnoreQueryFilters() on q.WarehouseBinId equals b.Id
                                                               where b.BinType == "transit"
                                                               select q.QuantityOnHand).ToListAsync()).Sum());
    }

    /// <summary>
    /// Changes the tracking of an item.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="tracking">The tracking type.</param>
    /// <param name="barcode">The EAN-13 barcode.</param>
    /// <returns>A task that completes when the item is stored.</returns>
    public static Task TrackItemAsync(this ApiFactory factory, Guid itemId, string tracking, string? barcode)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId);
            item.Describe(null, barcode, null, "PCE", tracking);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Quarantines a lot.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="lotId">The lot.</param>
    /// <returns>A task that completes when the lot is stored.</returns>
    public static Task QuarantineTransferLotAsync(this ApiFactory factory, Guid lotId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = await ctx.StockLots.IgnoreQueryFilters().FirstAsync(l => l.Id == lotId);
            lot.SetStatus(isQuarantined: true, StockLot.ComplianceQuarantine);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Counts the discrepancies of a transfer order.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="orderId">The order.</param>
    /// <returns>The discrepancies, each as its units and status.</returns>
    public static Task<IReadOnlyList<(decimal Units, string Status)>> DiscrepanciesAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rows = await ctx.TransferDiscrepancies.IgnoreQueryFilters().Where(d => d.TransferOrderId == orderId).ToListAsync();
            return (IReadOnlyList<(decimal, string)>)[.. rows.Select(d => (d.DiscrepancyQty, d.Status))];
        });
    }

    /// <summary>
    /// Counts the terminal scans stored for a device.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="deviceId">The device.</param>
    /// <returns>The number of scans.</returns>
    public static Task<int> ScanCountAsync(this ApiFactory factory, string deviceId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => await ctx.StockTerminalScans.IgnoreQueryFilters().CountAsync(s => s.DeviceId == deviceId));
    }
}
