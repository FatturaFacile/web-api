// <copyright file="InventoryValuationSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the valuation and warehouse HTTP tests.
/// </summary>
public static class InventoryValuationSupport
{
    /// <summary>
    /// Adds a ledger account of a tenant.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The account code.</param>
    /// <returns>The account.</returns>
    public static Task<Guid> AddValuationAccountAsync(this ApiFactory factory, Guid tenantId, string code)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new LedgerAccount(code, "Account " + code, LedgerAccountTypes.Asset, NormalBalances.Debit);
            account.AssignTenant(tenantId);
            _ = ctx.Set<LedgerAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });
    }

    /// <summary>
    /// Adds a warehouse that is not the one of <see cref="InventoryStockSupport.SeedStockAsync"/>.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The code.</param>
    /// <param name="isPrimary">Whether the warehouse is the primary one.</param>
    /// <returns>The warehouse.</returns>
    public static Task<Guid> AddPlainWarehouseAsync(this ApiFactory factory, Guid tenantId, string code, bool isPrimary = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse(code, "Warehouse " + code, isPrimary);
            warehouse.AssignTenant(tenantId);
            _ = ctx.Warehouses.Add(warehouse);
            _ = await ctx.SaveChangesAsync();
            return warehouse.Id;
        });
    }
}
