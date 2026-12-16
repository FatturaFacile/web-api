// <copyright file="FxHedgingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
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

    /// <summary>Builds the body of a time deposit position that is valid as it is.</summary>
    /// <param name="changes">The fields to set or replace.</param>
    /// <returns>The body.</returns>
    public static IReadOnlyDictionary<string, object?> HoldingBody(params (string Key, object? Value)[] changes)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["isin_code"] = "CH0038863350",
            ["security_name"] = "Nestle time deposit",
            ["issuer_name"] = "Nestle SA",
            ["currency"] = "eur",
            ["asset_class"] = "time_deposit",
            ["coupon_rate"] = 3.65m,
            ["coupon_frequency"] = "at_maturity",
            ["purchase_date"] = "2030-01-01",
            ["maturity_date"] = "2031-01-01",
        };
        foreach (var (key, value) in changes)
        {
            body[key] = value;
        }

        return body;
    }

    /// <summary>Builds the body of a cash pool that is valid as it is: a lending rate of 3% and a borrowing rate of 1%.</summary>
    /// <param name="company">The holding company.</param>
    /// <param name="account">The master account.</param>
    /// <param name="changes">The fields to set or replace.</param>
    /// <returns>The body.</returns>
    public static IReadOnlyDictionary<string, object?> PoolBody(Guid company, Guid account, params (string Key, object? Value)[] changes)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["pool_name"] = "Group pool",
            ["group_holding_company_id"] = company,
            ["currency"] = "eur",
            ["header_master_account_id"] = account,
            ["pooling_type"] = "physical_zero_balancing",
            ["intercompany_lending_rate_rule"] = new { reference_rate = "EURIBOR", reference_rate_percent = 2.5m, spread_bps = 50 },
            ["intercompany_borrowing_rate_rule"] = new { reference_rate = "EURIBOR", reference_rate_percent = 1.0m },
        };
        foreach (var (key, value) in changes)
        {
            body[key] = value;
        }

        return body;
    }

    /// <summary>Adds a company in a country to a tenant.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The company code.</param>
    /// <param name="country">The country.</param>
    /// <returns>The identifier of the company.</returns>
    public static Task<Guid> AddFxCompanyInAsync(this ApiFactory factory, Guid tenantId, string code, string country)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var company = new Company(code, code + " Ltd", country, "EUR");
            company.AssignTenant(tenantId);
            _ = ctx.Companies.Add(company);
            _ = await ctx.SaveChangesAsync();
            return company.Id;
        });
    }

    /// <summary>Adds a bank account in a currency to a tenant.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="iban">The IBAN.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The identifier of the account.</returns>
    public static Task<Guid> AddFxBankAccountAsync(this ApiFactory factory, Guid tenantId, string iban, string currency)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new BankAccount("Pool bank", iban);
            account.AssignTenant(tenantId);
            account.Configure(currency, glAccountId: null, isDefault: false, isActive: true);
            _ = ctx.Set<BankAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });
    }

    /// <summary>Adds a participant to a pool, the way the participant routes of a later slice would.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="poolId">The pool.</param>
    /// <param name="companyId">The subsidiary.</param>
    /// <param name="accountId">The bank account of the subsidiary.</param>
    /// <param name="jurisdiction">The jurisdiction of the subsidiary.</param>
    /// <param name="isActive">Whether the participant takes part in the sweeps.</param>
    /// <returns>The identifier of the participant.</returns>
    public static Task<Guid> AddFxParticipantAsync(this ApiFactory factory, Guid tenantId, string poolId, Guid companyId, Guid accountId, string jurisdiction, bool isActive = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var pool = Guid.Parse(poolId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var participant = new FxCashPoolParticipant
            {
                PoolId = pool,
                SubsidiaryCompanyId = companyId,
                SubsidiaryBankAccountId = accountId,
                Jurisdiction = jurisdiction,
                IsActive = isActive,
            };
            participant.AssignTenant(tenantId);
            _ = ctx.Set<FxCashPoolParticipant>().Add(participant);
            _ = await ctx.SaveChangesAsync();
            return participant.Id;
        });
    }

    /// <summary>Adds a movement of the intercompany account of a participant.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="poolId">The pool.</param>
    /// <param name="participantId">The participant.</param>
    /// <param name="valueDate">The value date.</param>
    /// <param name="balanceAfter">The balance after the movement.</param>
    /// <returns>A task that completes when the movement is saved.</returns>
    public static Task AddFxScalarEntryAsync(this ApiFactory factory, Guid tenantId, string poolId, Guid participantId, DateOnly valueDate, decimal balanceAfter)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var pool = Guid.Parse(poolId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var entry = new FxCashPoolScalarEntry { PoolId = pool, ParticipantId = participantId, ValueDate = valueDate, MovementAmount = balanceAfter, BalanceAfter = balanceAfter };
            entry.AssignTenant(tenantId);
            _ = ctx.Set<FxCashPoolScalarEntry>().Add(entry);
            _ = await ctx.SaveChangesAsync();
            return true;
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

    /// <summary>Sets the balance of a bank account, the way the statement import of a bank would.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="accountId">The account.</param>
    /// <param name="balance">The balance.</param>
    /// <returns>A task that completes when the account is saved.</returns>
    public static Task SetFxBalanceAsync(this ApiFactory factory, Guid accountId, decimal balance)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var account = await ctx.Set<BankAccount>().IgnoreQueryFilters().SingleAsync(a => a.Id == accountId);
            account.OpenWith(balance);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>Reads the balance of a bank account.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="accountId">The account.</param>
    /// <returns>The balance.</returns>
    public static Task<decimal> FxBalanceAsync(this ApiFactory factory, Guid accountId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
            (await ctx.Set<BankAccount>().IgnoreQueryFilters().SingleAsync(a => a.Id == accountId)).CurrentBalance);
    }

    /// <summary>Tells whether a journal entry of the ledger exists.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="journalId">The journal entry.</param>
    /// <returns><see langword="true"/> when the entry exists.</returns>
    public static Task<bool> FxJournalExistsAsync(this ApiFactory factory, string journalId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var id = Guid.Parse(journalId);
        return factory.InGlobalScopeAsync(async ctx => await ctx.Set<JournalEntry>().IgnoreQueryFilters().AnyAsync(e => e.Id == id));
    }

    /// <summary>Sets the ledger account of the intercompany current account of a participant.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="participantId">The participant.</param>
    /// <param name="account">The ledger account, or <see langword="null"/> to clear it.</param>
    /// <returns>A task that completes when the participant is saved.</returns>
    public static Task SetFxParticipantAccountAsync(this ApiFactory factory, Guid participantId, Guid? account)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var participant = await ctx.Set<FxCashPoolParticipant>().IgnoreQueryFilters().SingleAsync(p => p.Id == participantId);
            participant.IntercompanyCurrentAccountId = account;
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }
}
