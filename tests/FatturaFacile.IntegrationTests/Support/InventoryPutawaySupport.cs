// <copyright file="InventoryPutawaySupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the putaway, movement request and stock record HTTP tests.
/// </summary>
public static class InventoryPutawaySupport
{
    /// <summary>
    /// Adds an empty warehouse.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The warehouse.</returns>
    public static Task<Guid> AddWarehouseAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse($"WX-{suffix}", $"Extra {suffix}");
            warehouse.AssignTenant(tenantId);
            _ = ctx.Warehouses.Add(warehouse);
            _ = await ctx.SaveChangesAsync();
            return warehouse.Id;
        });
    }

    /// <summary>
    /// Deletes a zone, so the bins under it have no place in a warehouse any more.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="zoneId">The zone.</param>
    /// <returns>A task that completes when the zone is deleted.</returns>
    public static Task DeleteZoneAsync(this ApiFactory factory, Guid zoneId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var zone = await ctx.WarehouseZones.IgnoreQueryFilters().FirstAsync(z => z.Id == zoneId);
            _ = ctx.WarehouseZones.Remove(zone);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Adds a zone, an aisle, a rack and a bin to a warehouse.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="zoneType">The type of the new zone.</param>
    /// <param name="binType">The type of the new bin.</param>
    /// <param name="configure">Changes to the bin before it is stored.</param>
    /// <returns>The bin and its zone.</returns>
    public static Task<SeededBin> AddBinAsync(this ApiFactory factory, Guid tenantId, Guid warehouseId, string zoneType, string binType, Action<WarehouseBin>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..6];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var zone = new WarehouseZone(warehouseId, $"Z-{suffix}", $"Zone {suffix}");
            zone.AssignTenant(tenantId);
            zone.SetType(zoneType);
            _ = ctx.WarehouseZones.Add(zone);
            _ = await ctx.SaveChangesAsync();
            var aisle = new WarehouseAisle(zone.Id, $"A-{suffix}");
            aisle.AssignTenant(tenantId);
            _ = ctx.WarehouseAisles.Add(aisle);
            _ = await ctx.SaveChangesAsync();
            var rack = new WarehouseRack(aisle.Id, $"R-{suffix}");
            rack.AssignTenant(tenantId);
            _ = ctx.WarehouseRacks.Add(rack);
            _ = await ctx.SaveChangesAsync();
            var bin = new WarehouseBin(rack.Id, $"C-{suffix}", $"BIN-{suffix}");
            bin.AssignTenant(tenantId);
            bin.SetTypes(binType, WarehouseBin.DefaultStorageType);
            configure?.Invoke(bin);
            _ = ctx.WarehouseBins.Add(bin);
            _ = await ctx.SaveChangesAsync();
            return new SeededBin(bin.Id, zone.Id);
        });
    }

    /// <summary>
    /// Adds a bin under the zone of an existing bin of the warehouse (same rack).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="siblingBinId">A bin whose rack the new bin shares.</param>
    /// <param name="code">The code of the new bin.</param>
    /// <param name="configure">Changes to the bin before it is stored.</param>
    /// <returns>The new bin.</returns>
    public static Task<Guid> AddBinNextToAsync(this ApiFactory factory, Guid tenantId, Guid siblingBinId, string code, Action<WarehouseBin>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var sibling = await ctx.WarehouseBins.IgnoreQueryFilters().FirstAsync(b => b.Id == siblingBinId);
            var bin = new WarehouseBin(sibling.WarehouseRackId, code, $"BIN-{Guid.NewGuid():N}"[..14]);
            bin.AssignTenant(tenantId);
            configure?.Invoke(bin);
            _ = ctx.WarehouseBins.Add(bin);
            _ = await ctx.SaveChangesAsync();
            return bin.Id;
        });
    }

    /// <summary>
    /// Stores stock in a bin.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="quantity">The quantity on hand.</param>
    /// <param name="lotId">The lot, if any.</param>
    /// <returns>The stock record.</returns>
    public static Task<Guid> AddQuantAsync(this ApiFactory factory, Guid tenantId, Guid binId, Guid itemId, decimal quantity, Guid? lotId = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var quant = new StockQuant(binId, itemId, lotId);
            quant.AssignTenant(tenantId);
            quant.Add(quantity);
            _ = ctx.StockQuants.Add(quant);
            _ = await ctx.SaveChangesAsync();
            return quant.Id;
        });
    }

    /// <summary>
    /// Changes an item (size, ABC class) after it was seeded.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="weightKg">The weight of one unit.</param>
    /// <param name="abcClass">The ABC class.</param>
    /// <returns>A task that completes when the item is stored.</returns>
    public static Task ConfigureItemAsync(this ApiFactory factory, Guid itemId, decimal? weightKg, string? abcClass)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId);
            item.SetCostAndSize(item.StandardCost, item.CurrentMovingAverageCost, weightKg, volumeM3: null);
            if (abcClass is not null)
            {
                item.Classify(abcClass, DateTime.UtcNow);
            }

            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Gets the category of an item.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>The category.</returns>
    public static Task<Guid> CategoryOfAsync(this ApiFactory factory, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId)).CategoryId);
    }

    /// <summary>
    /// Adds a movement request of a customer.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="contactId">The customer.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="request">The kind of request and the quantity.</param>
    /// <param name="lotId">The lot, if any.</param>
    /// <returns>The request.</returns>
    public static Task<Guid> AddPortalRequestAsync(this ApiFactory factory, Guid tenantId, Guid contactId, Guid warehouseId, Guid itemId, (string Type, decimal Quantity) request, Guid? lotId = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var entity = new PortalMovementRequest(contactId, warehouseId, itemId, request.Type, request.Quantity);
            entity.AssignTenant(tenantId);
            entity.Detail(lotId, new DateOnly(2026, 12, 24), "Please prepare");
            _ = ctx.PortalMovementRequests.Add(entity);
            _ = await ctx.SaveChangesAsync();
            return entity.Id;
        });
    }
}
