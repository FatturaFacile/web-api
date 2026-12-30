// <copyright file="ExchangeRatesTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the accounting currency and of the exchange rates of a tenant: issuing a sales document freezes its exchange
/// rate against the default currency of the tenant (the test tenants account in CHF).
/// </summary>
public static class ExchangeRatesTestSupport
{
    /// <summary>
    /// Changes the accounting currency (the default currency) of a tenant, so the documents in that currency take the rate one
    /// without any exchange rate row.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="currency">The new accounting currency.</param>
    /// <returns>A task that completes when the tenant is saved.</returns>
    public static Task UseAccountingCurrencyAsync(this ApiFactory factory, Guid tenantId, string currency)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == tenantId);
            tenant.ChangeDefaultCurrency(currency);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>
    /// Removes the exchange rates of a tenant, such as the parity rates a purchases world comes with for its ledger.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>A task that completes when the rates are gone.</returns>
    public static Task ClearExchangeRatesAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.ExchangeRates.IgnoreQueryFilters().Where(r => r.TenantId == tenantId).ExecuteDeleteAsync());
    }

    /// <summary>
    /// Stores an exchange rate of a tenant.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="source">The source currency.</param>
    /// <param name="target">The target currency.</param>
    /// <param name="date">The day the rate applies to.</param>
    /// <param name="rate">The rate: units of the target currency for one unit of the source currency.</param>
    /// <returns>A task that completes when the rate is saved.</returns>
    public static Task SeedExchangeRateAsync(this ApiFactory factory, Guid tenantId, string source, string target, DateOnly date, decimal rate)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new ExchangeRate(source, target, date, rate);
            row.AssignTenant(tenantId);
            ctx.ExchangeRates.Add(row);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }
}
