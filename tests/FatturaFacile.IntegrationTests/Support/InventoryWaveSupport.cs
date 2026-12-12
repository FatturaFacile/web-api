// <copyright file="InventoryWaveSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the picking wave HTTP tests.
/// </summary>
public static class InventoryWaveSupport
{
    /// <summary>
    /// The route of the waves.
    /// </summary>
    public const string Root = InventoryTestSupport.Root + "/waves";

    /// <summary>
    /// Adds a bin of a given type in the rack of an existing bin.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="siblingBinId">A bin of the same rack.</param>
    /// <param name="binType">The bin type, for example "staging".</param>
    /// <returns>The new bin.</returns>
    public static Task<Guid> AddTypedBinAsync(this ApiFactory factory, Guid tenantId, Guid siblingBinId, string binType)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var sibling = await ctx.WarehouseBins.IgnoreQueryFilters().FirstAsync(b => b.Id == siblingBinId);
            var suffix = Guid.NewGuid().ToString("N")[..6];
            var bin = new WarehouseBin(sibling.WarehouseRackId, "S" + suffix, "STG-" + suffix);
            bin.AssignTenant(tenantId);
            bin.SetTypes(binType, "floor_bulk");
            _ = ctx.WarehouseBins.Add(bin);
            _ = await ctx.SaveChangesAsync();
            return bin.Id;
        });
    }

    /// <summary>
    /// Counts the pick lists of a wave by status.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="waveId">The wave.</param>
    /// <param name="status">The status.</param>
    /// <returns>The count.</returns>
    public static Task<int> WaveListsAsync(this ApiFactory factory, Guid waveId, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<StockPickList>().IgnoreQueryFilters().CountAsync(l => l.PickWaveId == waveId && l.Status == status));
    }
}
