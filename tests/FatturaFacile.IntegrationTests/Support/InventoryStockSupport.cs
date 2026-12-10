// <copyright file="InventoryStockSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the warehouse structure, items, lots, quants and movements of the inventory stock tests.
/// </summary>
public static class InventoryStockSupport
{
    /// <summary>
    /// Seeds a warehouse with two bins, two items, a lot of the first item, 500 units of it in the first bin, and a second
    /// tenant administrator.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The seeded ids.</returns>
    public static Task<InventoryStockWorld> SeedStockAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse($"WH-{suffix}", $"Warehouse {suffix}");
            warehouse.AssignTenant(tenantId);
            var category = new StockItemCategory($"CAT-{suffix}", "Goods");
            category.AssignTenant(tenantId);
            _ = ctx.Warehouses.Add(warehouse);
            _ = ctx.StockItemCategories.Add(category);
            _ = await ctx.SaveChangesAsync();

            var zone = new WarehouseZone(warehouse.Id, "Z1", "Zone 1");
            zone.AssignTenant(tenantId);
            _ = ctx.WarehouseZones.Add(zone);
            _ = await ctx.SaveChangesAsync();
            var aisle = new WarehouseAisle(zone.Id, "A1");
            aisle.AssignTenant(tenantId);
            _ = ctx.WarehouseAisles.Add(aisle);
            _ = await ctx.SaveChangesAsync();
            var rack = new WarehouseRack(aisle.Id, "R1");
            rack.AssignTenant(tenantId);
            _ = ctx.WarehouseRacks.Add(rack);
            _ = await ctx.SaveChangesAsync();

            var bin = new WarehouseBin(rack.Id, "B1", $"BIN-{suffix}-1");
            var other = new WarehouseBin(rack.Id, "B2", $"BIN-{suffix}-2");
            bin.AssignTenant(tenantId);
            other.AssignTenant(tenantId);
            var itemA = new StockItem(category.Id, $"SKU-A-{suffix}", "Item A");
            var itemB = new StockItem(category.Id, $"SKU-B-{suffix}", "Item B");
            itemA.AssignTenant(tenantId);
            itemB.AssignTenant(tenantId);
            itemA.Describe(null, "4006381333931", null, "PCE", "lot");
            itemA.SetCostAndSize(2m, 2m, 1m, 0.01m);
            ctx.WarehouseBins.AddRange(bin, other);
            ctx.StockItems.AddRange(itemA, itemB);
            _ = await ctx.SaveChangesAsync();

            var lot = new StockLot(itemA.Id, $"LOT-{suffix}");
            lot.AssignTenant(tenantId);
            _ = ctx.StockLots.Add(lot);
            _ = await ctx.SaveChangesAsync();
            var quant = new StockQuant(bin.Id, itemA.Id, lot.Id);
            quant.AssignTenant(tenantId);
            quant.Add(500m);
            _ = ctx.StockQuants.Add(quant);

            var admin = await TestData.AddUserAsync(ctx, $"stock-admin-{suffix}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, admin.Id, TenantRoles.Admin);
            _ = await ctx.SaveChangesAsync();
            return new InventoryStockWorld(warehouse.Id, bin.Id, other.Id, itemA.Id, itemB.Id, lot.Id, admin.Email!);
        });
    }

    /// <summary>
    /// Adds a plain member that may write the inventory module but is neither owner nor administrator.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddWriterAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var member = await TestData.AddUserAsync(ctx, $"stock-writer-{Guid.NewGuid():N}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, member.Id, TenantRoles.Member, "inventory.write");
            _ = await ctx.SaveChangesAsync();
            return member.Email!;
        });
    }

    /// <summary>
    /// Records an executed outbound movement of an item from a bin, as consumption for the ABC classification.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="binId">The source bin.</param>
    /// <param name="valuation">The valuation of the movement.</param>
    /// <returns>A task that completes when the movement is saved.</returns>
    public static Task AddConsumptionAsync(this ApiFactory factory, Guid tenantId, Guid itemId, Guid binId, decimal valuation)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var movement = new StockMovement(null, StockMovement.Out, 1m);
            movement.AssignTenant(tenantId);
            movement.RecordDoubleEntry(itemId, binId, null, null, "PCE", valuation, "PICK");
            movement.Execute(null, null, null, DateTime.UtcNow.AddDays(-1));
            _ = ctx.StockMovements.Add(movement);
            return await ctx.SaveChangesAsync();
        });
    }
}
