// <copyright file="FxHedgingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Ledger;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeding and request helpers shared by the FX hedging HTTP tests.</summary>
public static class FxHedgingTestSupport
{
    /// <summary>The root of the FX hedging routes.</summary>
    public const string Root = "/api/v1/fx-hedging";

    /// <summary>Builds the body of a contract that is valid as it is: a draft forward of 100000 EUR bought against CHF, maturing in 2030.</summary>
    /// <param name="changes">The fields to set or replace.</param>
    /// <returns>The body.</returns>
    public static IReadOnlyDictionary<string, object?> ContractBody(params (string Key, object? Value)[] changes)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["instrument_type"] = "fx_forward_outright",
            ["hedge_purpose"] = "cash_flow_hedge",
            ["buy_currency"] = "EUR",
            ["sell_currency"] = "CHF",
            ["notional_amount"] = 100_000m,
            ["spot_rate_at_inception"] = 0.93m,
            ["swap_points"] = 0.002m,
            ["trade_date"] = "2030-01-10",
            ["value_date"] = "2030-01-12",
            ["maturity_date"] = "2030-04-10",
            ["hedged_item_description"] = "Customer invoice",
        };
        foreach (var (key, value) in changes)
        {
            body[key] = value;
        }

        return body;
    }

    /// <summary>Sets the country and the default currency of a tenant.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="country">The country.</param>
    /// <param name="currency">The default currency.</param>
    /// <returns>A task that completes when the tenant is saved.</returns>
    public static Task SetTenantAsync(this ApiFactory factory, Guid tenantId, string country, string currency)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == tenantId);
            ctx.Entry(tenant).Property(t => t.Country).CurrentValue = country;
            ctx.Entry(tenant).Property(t => t.DefaultCurrency).CurrentValue = currency;
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>Adds a ledger account to a tenant.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The account code.</param>
    /// <returns>The identifier of the account.</returns>
    public static Task<Guid> AddFxAccountAsync(this ApiFactory factory, Guid tenantId, string code)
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

    /// <summary>Adds a company to a tenant.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The company code.</param>
    /// <returns>The identifier of the company.</returns>
    public static Task<Guid> AddFxCompanyAsync(this ApiFactory factory, Guid tenantId, string code)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await TestData.AddCompanyAsync(ctx, tenantId, code)).Id);
    }

    /// <summary>Changes a stored contract directly, the way a later slice (allocation, settlement) would.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="change">The change.</param>
    /// <returns>A task that completes when the contract is saved.</returns>
    public static Task ChangeContractAsync(this ApiFactory factory, string contractId, Action<FxDerivativeContract> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        var id = Guid.Parse(contractId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contract = await ctx.Set<FxDerivativeContract>().IgnoreQueryFilters().SingleAsync(c => c.Id == id);
            change(contract);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>Adds an open allocation to a contract.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="contractId">The contract.</param>
    /// <returns>The identifier of the allocation.</returns>
    public static Task<Guid> AddAllocationAsync(this ApiFactory factory, Guid tenantId, string contractId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var id = Guid.Parse(contractId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var allocation = new FxContractAllocation
            {
                ContractId = id,
                ItemType = FxCommercialItemTypes.CustomerInvoice,
                ItemId = Guid.NewGuid(),
                ItemCurrency = "EUR",
                AllocatedAmount = 500m,
                AllocatedNotional = 500m,
                LockedRate = 0.932m,
            };
            allocation.AssignTenant(tenantId);
            _ = ctx.Set<FxContractAllocation>().Add(allocation);
            _ = await ctx.SaveChangesAsync();
            return allocation.Id;
        });
    }

    /// <summary>Reads the status of an allocation.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="allocationId">The allocation.</param>
    /// <returns>The status.</returns>
    public static Task<string> AllocationStatusAsync(this ApiFactory factory, Guid allocationId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
            (await ctx.Set<FxContractAllocation>().IgnoreQueryFilters().SingleAsync(a => a.Id == allocationId)).Status);
    }
}
