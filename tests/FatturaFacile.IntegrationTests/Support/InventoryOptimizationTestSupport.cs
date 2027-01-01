// <copyright file="InventoryOptimizationTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the inventory optimization tests.
/// </summary>
public static class InventoryOptimizationTestSupport
{
    /// <summary>The module route.</summary>
    public const string Root = "/api/v1/inventory-optimization";

    /// <summary>
    /// Adds a branch warehouse without stock that consumed both items every week of the two years before the current month.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="world">The seeded stock, whose main warehouse holds the first item.</param>
    /// <returns>The branch warehouse.</returns>
    public static Task<Guid> AddConsumingBranchAsync(this ApiFactory factory, Guid tenantId, InventoryStockWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse($"BR-{suffix}", $"Branch {suffix}");
            warehouse.AssignTenant(tenantId);
            _ = ctx.Warehouses.Add(warehouse);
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
            var bin = new WarehouseBin(rack.Id, "B1", $"BIN-{suffix}");
            bin.AssignTenant(tenantId);
            _ = ctx.WarehouseBins.Add(bin);
            var second = await ctx.StockItems.IgnoreQueryFilters().SingleAsync(i => i.Id == world.ItemB);
            second.SetCostAndSize(3m, 3m, 1m, 0.01m);
            _ = await ctx.SaveChangesAsync();

            var now = DateTime.UtcNow;
            var firstOfMonth = new DateTime(now.Year, now.Month, 1, 12, 0, 0, DateTimeKind.Utc);
            for (var week = 0; week < 104; week++)
            {
                foreach (var item in new[] { world.ItemA, world.ItemB })
                {
                    var movement = new StockMovement(null, StockMovement.Out, 10m);
                    movement.AssignTenant(tenantId);
                    movement.RecordDoubleEntry(item, bin.Id, null, null, "PCE", 20m, "PICK");
                    movement.Execute(null, null, null, firstOfMonth.AddDays(-(7 * week) - 1));
                    _ = ctx.StockMovements.Add(movement);
                }
            }

            _ = await ctx.SaveChangesAsync();
            return warehouse.Id;
        });
    }
}
