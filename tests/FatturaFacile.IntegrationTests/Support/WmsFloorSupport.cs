// <copyright file="WmsFloorSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Wms;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the bins, the stock, the picks and the tasks the wave and slotting tests work on.
/// </summary>
public static class WmsFloorSupport
{
    /// <summary>Seeds the warehouse, the bins, the stock and the picks of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The seeded records.</returns>
    public static Task<WmsFloorWorld> SeedWmsFloorAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedFloorCoreAsync(factory, tenantId);
    }

    /// <summary>Adds a bin to a zone.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="zone">The zone.</param>
    /// <param name="code">The bin code.</param>
    /// <param name="binType">The bin type.</param>
    /// <returns>The bin.</returns>
    public static Task<Guid> AddFloorBinAsync(this ApiFactory factory, Guid tenantId, Guid zone, string code, string binType = "storage")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rack = await AddRackAsync(ctx, tenantId, zone, code);
            var bin = NewBin(tenantId, rack, code, binType, pickSequence: null);
            _ = ctx.WarehouseBins.Add(bin);
            _ = await ctx.SaveChangesAsync();
            return bin.Id;
        });
    }

    /// <summary>Adds an open task.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="task">What the task is.</param>
    /// <returns>The task.</returns>
    public static Task<Guid> AddTaskAsync(this ApiFactory factory, Guid tenantId, Guid warehouse, WmsFloorTask task)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(task);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new WmsTask(warehouse, task.Type, 2m);
            row.AssignTenant(tenantId);
            row.Schedule(task.Priority, task.Reference, task.DueAt, null);
            _ = ctx.Set<WmsTask>().Add(row);
            _ = await ctx.SaveChangesAsync();
            if (!string.Equals(task.Status, WmsTaskStatuses.Open, StringComparison.Ordinal))
            {
                ctx.Entry(row).Property(nameof(WmsTask.Status)).CurrentValue = task.Status;
            }

            if (task.AssignedTo is { } user)
            {
                ctx.Entry(row).Property(nameof(WmsTask.AssignedTo)).CurrentValue = user;
            }

            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
    }

    /// <summary>Changes the status of a task.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="taskId">The task.</param>
    /// <param name="status">The new status.</param>
    /// <returns>A task that completes when the status is saved.</returns>
    public static Task SetTaskStatusAsync(this ApiFactory factory, Guid taskId, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<WmsTask>().IgnoreQueryFilters().SingleAsync(t => t.Id == taskId);
            ctx.Entry(row).Property(nameof(WmsTask.Status)).CurrentValue = status;
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>Reads the wave of a task.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="taskId">The task.</param>
    /// <returns>The wave, or null when the task is in none.</returns>
    public static Task<Guid?> WaveOfTaskAsync(this ApiFactory factory, Guid taskId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.Set<WmsTask>().IgnoreQueryFilters().SingleAsync(t => t.Id == taskId)).WaveId);
    }

    /// <summary>Reads a task.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="reference">The reference of the task.</param>
    /// <returns>The task.</returns>
    public static Task<WmsTask> TaskByReferenceAsync(this ApiFactory factory, string reference)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<WmsTask>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(t => t.Reference == reference));
    }

    /// <summary>Locks a bin.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="binId">The bin.</param>
    /// <returns>A task that completes when the bin is locked.</returns>
    public static Task LockBinAsync(this ApiFactory factory, Guid binId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var bin = await ctx.WarehouseBins.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(b => b.Id == binId);
            bin.SetLock(true, "Inventory");
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>Takes all the stock of an item out of a bin.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>A task that completes when the stock is gone.</returns>
    public static Task EmptyBinAsync(this ApiFactory factory, Guid binId, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            foreach (var quant in await ctx.Set<StockQuant>().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(q => q.WarehouseBinId == binId && q.StockItemId == itemId).ToListAsync())
            {
                quant.Add(-quant.QuantityOnHand);
            }

            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>Adds a stock movement that took an item out of a bin.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="movement">What the movement is.</param>
    /// <returns>A task that completes when the movement is saved.</returns>
    public static Task AddMovementAsync(this ApiFactory factory, Guid tenantId, WmsFloorMovement movement)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(movement);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            AddMovement(ctx, tenantId, movement);
            return await ctx.SaveChangesAsync();
        });
    }

    private static async Task<Guid> AddRackAsync(ApplicationDbContext ctx, Guid tenantId, Guid zone, string code)
    {
        var aisle = new WarehouseAisle(zone, "A-" + code);
        aisle.AssignTenant(tenantId);
        _ = ctx.WarehouseAisles.Add(aisle);
        _ = await ctx.SaveChangesAsync();
        var rack = new WarehouseRack(aisle.Id, "R-" + code);
        rack.AssignTenant(tenantId);
        _ = ctx.WarehouseRacks.Add(rack);
        _ = await ctx.SaveChangesAsync();
        return rack.Id;
    }

    private static WarehouseBin NewBin(Guid tenantId, Guid rack, string code, string binType, int? pickSequence)
    {
        var bin = new WarehouseBin(rack, code, "BC-" + code + "-" + Guid.NewGuid().ToString("N")[..6]);
        bin.AssignTenant(tenantId);
        bin.SetTypes(binType, WarehouseBin.DefaultStorageType);
        bin.SetGeometry(pickSequence, null, null, null, null, null, null);
        return bin;
    }

    private static void AddMovement(ApplicationDbContext ctx, Guid tenantId, WmsFloorMovement movement)
    {
        var row = new StockMovement(null, StockMovement.Out, 1m);
        row.AssignTenant(tenantId);
        row.RecordDoubleEntry(movement.Item, movement.Source, movement.Destination, null, "PCE", 0m, movement.Type);
        row.Execute(null, null, null, movement.At);
        _ = ctx.Set<StockMovement>().Add(row);
    }

    private static void AddQuant(ApplicationDbContext ctx, Guid tenantId, Guid bin, Guid item, decimal quantity)
    {
        var quant = new StockQuant(bin, item, null);
        quant.AssignTenant(tenantId);
        quant.Add(quantity);
        _ = ctx.Set<StockQuant>().Add(quant);
    }

    private static async Task<WmsFloorWorld> SeedFloorCoreAsync(ApiFactory factory, Guid tenantId)
    {
        var warehouse = await factory.AddWarehouseAsync(tenantId, "Floor-" + Guid.NewGuid().ToString("N")[..6]);
        var fast = await factory.AddStockItemAsync(tenantId, "FAST-" + Guid.NewGuid().ToString("N")[..6]);
        var medium = await factory.AddStockItemAsync(tenantId, "MED-" + Guid.NewGuid().ToString("N")[..6]);
        var slow = await factory.AddStockItemAsync(tenantId, "SLOW-" + Guid.NewGuid().ToString("N")[..6]);
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var zone = new WarehouseZone(warehouse, "FZ" + Guid.NewGuid().ToString("N")[..4], "Floor zone");
            zone.AssignTenant(tenantId);
            _ = ctx.WarehouseZones.Add(zone);
            _ = await ctx.SaveChangesAsync();
            var rack = await AddRackAsync(ctx, tenantId, zone.Id, "F");
            var storage = NewBin(tenantId, rack, "S1", "storage", pickSequence: 3);
            var pickNear = NewBin(tenantId, rack, "P1", "picking", pickSequence: 1);
            var pickFar = NewBin(tenantId, rack, "P2", "picking", pickSequence: 2);
            var pickLocked = NewBin(tenantId, rack, "P0", "picking", pickSequence: 0);
            pickLocked.SetLock(true, "Damaged");
            var pickHolding = NewBin(tenantId, rack, "P3", "picking", pickSequence: 4);
            var bulkNear = NewBin(tenantId, rack, "K1", "bulk", pickSequence: 5);
            var bulkFar = NewBin(tenantId, rack, "K2", "bulk", pickSequence: 9);
            ctx.WarehouseBins.AddRange(storage, pickNear, pickFar, pickLocked, pickHolding, bulkNear, bulkFar);
            AddQuant(ctx, tenantId, storage.Id, fast, 10m);
            AddQuant(ctx, tenantId, storage.Id, medium, 5m);
            AddQuant(ctx, tenantId, pickHolding.Id, slow, 7m);
            var recent = DateTime.UtcNow.AddDays(-2);
            for (var pick = 0; pick < 8; pick++)
            {
                AddMovement(ctx, tenantId, new WmsFloorMovement(fast, storage.Id, null, "PICK", recent));
            }

            AddMovement(ctx, tenantId, new WmsFloorMovement(medium, storage.Id, null, "PICK", recent));
            AddMovement(ctx, tenantId, new WmsFloorMovement(slow, pickHolding.Id, null, "ADJUSTMENT_OUT", recent));
            AddMovement(ctx, tenantId, new WmsFloorMovement(slow, pickHolding.Id, storage.Id, "PICK", recent));
            AddMovement(ctx, tenantId, new WmsFloorMovement(slow, pickHolding.Id, null, "PICK", DateTime.UtcNow.AddDays(-200)));
            _ = await ctx.SaveChangesAsync();
            return new WmsFloorWorld(warehouse, zone.Id, storage.Id, pickNear.Id, pickFar.Id, pickLocked.Id, pickHolding.Id, bulkNear.Id, bulkFar.Id, fast, medium, slow);
        });
    }
}
