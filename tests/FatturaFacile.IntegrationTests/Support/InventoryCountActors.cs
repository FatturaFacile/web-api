// <copyright file="InventoryCountActors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The extra people of a count workflow: a finance approver (accountant) and a counter who only reads and counts.
/// </summary>
/// <param name="AccountantEmail">The accountant, who may approve level 2.</param>
/// <param name="CounterEmail">The counter, a plain member of the inventory module.</param>
/// <param name="CounterId">The user id of the counter.</param>
public sealed record InventoryCountActors(string AccountantEmail, string CounterEmail, Guid CounterId)
{
    /// <summary>
    /// Adds an accountant and a counter to a tenant.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The actors.</returns>
    public static Task<InventoryCountActors> SeedAsync(ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var accountant = await TestData.AddUserAsync(ctx, $"count-accountant-{suffix}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, accountant.Id, TenantRoles.Accountant, "inventory.read", "inventory.write");
            var counter = await TestData.AddUserAsync(ctx, $"count-counter-{suffix}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, counter.Id, TenantRoles.Member, "inventory.read", "inventory.write");
            _ = await ctx.SaveChangesAsync();
            return new InventoryCountActors(accountant.Email!, counter.Email!, counter.Id);
        });
    }
}
