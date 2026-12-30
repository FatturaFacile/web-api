// <copyright file="ItalianPurchasesWorldSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The purchases world of an Italian company that keeps its books in euro.
/// </summary>
public static class ItalianPurchasesWorldSupport
{
    /// <summary>Seeds the purchases world and makes its companies Italian, with the euro as accounting currency.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="label">The label of the world.</param>
    /// <returns>The world.</returns>
    public static Task<PurchasesWorld> SeedItalianPurchasesWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory, label);
    }

    private static async Task<PurchasesWorld> SeedCoreAsync(ApiFactory factory, string label)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            foreach (var tenant in await ctx.Tenants.Where(t => t.Id == world.Tenant || t.Id == world.Foreign).ToListAsync())
            {
                ctx.Entry(tenant).Property(t => t.Country).CurrentValue = "IT";
                tenant.ChangeDefaultCurrency("EUR");
            }

            return await ctx.SaveChangesAsync();
        });
        return world;
    }
}
