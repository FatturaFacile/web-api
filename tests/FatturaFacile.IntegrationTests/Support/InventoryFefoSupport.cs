// <copyright file="InventoryFefoSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the FEFO allocation and pick confirmation HTTP tests.
/// </summary>
public static class InventoryFefoSupport
{
    /// <summary>
    /// Makes an item track its shelf life in the strict first-expired-first-out mode.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>A task that completes when the item is stored.</returns>
    public static Task MakeFefoStrictAsync(this ApiFactory factory, Guid itemId) => TrackShelfLifeAsync(factory, itemId, "fefo_strict");

    /// <summary>Picks an item by expiry, a later lot being accepted with a confirmation.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>A task that completes when the item is saved.</returns>
    public static Task MakeFefoAsync(this ApiFactory factory, Guid itemId) => TrackShelfLifeAsync(factory, itemId, "fefo");

    private static Task TrackShelfLifeAsync(ApiFactory factory, Guid itemId, string mode)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId);
            item.SetPickingRules(pickingStrategy: null, shelfLifeTrackingMode: mode, 0, expiryBasis: null);
            return await ctx.SaveChangesAsync();
        });
    }
}
