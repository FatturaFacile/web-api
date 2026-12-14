// <copyright file="PostingLedgerSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Opens the general ledger of a tenant for the tests of the modules that book their documents in it: the fiscal years with their
/// twelve periods, the default posting account of every role the automatic postings use, the bank account and the GR/IR accounts.
/// </summary>
public static class PostingLedgerSupport
{
    private static readonly (string Role, string Code, string Type)[] Roles =
    [
        (PostingAccountRoles.SalesRevenue, "4100", "revenue"),
        (PostingAccountRoles.PurchaseExpense, "6100", "expense"),
        (PostingAccountRoles.OutputVat, "2210", "liability"),
        (PostingAccountRoles.InputVat, "1170", "asset"),
        (PostingAccountRoles.Receivables, "1200", "asset"),
        (PostingAccountRoles.Payables, "2100", "liability"),
        (PostingAccountRoles.CashDiscountReceived, "4900", "revenue"),
        (PostingAccountRoles.BadDebtExpense, "6800", "expense"),
        (PostingAccountRoles.BadDebtProvision, "1190", "asset"),
        (PostingAccountRoles.Rounding, "7990", "expense"),
    ];

    /// <summary>
    /// Creates the fiscal years, the accounts of the posting roles, the bank and GR/IR accounts, and sets the default posting accounts.
    /// </summary>
    /// <param name="client">The client of an owner of the tenant.</param>
    /// <param name="firstYear">The first fiscal year.</param>
    /// <param name="lastYear">The last fiscal year.</param>
    /// <returns>The ids of the accounts by role, plus "bank", "grir_clearing" and "grir_accrued".</returns>
    public static Task<IReadOnlyDictionary<string, string>> SeedPostingLedgerAsync(this HttpClient client, int firstYear = 2026, int lastYear = 2026)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SeedPostingLedgerCoreAsync(client, firstYear, lastYear);
    }

    /// <summary>
    /// Opens the ledger of a tenant straight in the database (fast): the fiscal years with their twelve periods, the accounts of the
    /// posting roles and the default posting account of every role. The bank account is returned under "bank".
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="firstYear">The first fiscal year.</param>
    /// <param name="lastYear">The last fiscal year.</param>
    /// <returns>The ids of the accounts by role, plus "bank", "grir_clearing" and "grir_accrued".</returns>
    public static Task<IReadOnlyDictionary<string, Guid>> SeedPostingLedgerAsync(this ApiFactory factory, Guid tenantId, int firstYear = 2026, int lastYear = 2026)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyDictionary<string, Guid>>(async ctx =>
        {
            var existingYears = (await ctx.Set<FiscalYear>()
                .IgnoreQueryFilters([QueryFilterNames.Tenant])
                .Where(y => y.TenantId == tenantId)
                .ToListAsync())
                .ToDictionary(y => y.YearCode, StringComparer.Ordinal);
            var existingPeriods = (await ctx.Set<FiscalPeriod>()
                .IgnoreQueryFilters([QueryFilterNames.Tenant])
                .Where(p => p.TenantId == tenantId)
                .ToListAsync())
                .Select(p => (p.FiscalYearId, p.PeriodNumber))
                .ToHashSet();
            for (var year = firstYear; year <= lastYear; year++)
            {
                var name = string.Create(CultureInfo.InvariantCulture, $"FY{year}");
                if (!existingYears.TryGetValue(name, out var fiscalYear))
                {
                    fiscalYear = new FiscalYear(name, new DateOnly(year, 1, 1), new DateOnly(year, 12, 31));
                    fiscalYear.AssignTenant(tenantId);
                    _ = ctx.Set<FiscalYear>().Add(fiscalYear);
                    existingYears[name] = fiscalYear;
                }

                for (var number = 1; number <= 12; number++)
                {
                    if (!existingPeriods.Contains((fiscalYear.Id, number)))
                    {
                        var period = new FiscalPeriod(fiscalYear.Id, number, string.Create(CultureInfo.InvariantCulture, $"Period {number}"), new DateOnly(year, number, 1), new DateOnly(year, number, DateTime.DaysInMonth(year, number)));
                        period.AssignTenant(tenantId);
                        _ = ctx.Set<FiscalPeriod>().Add(period);
                        _ = existingPeriods.Add((fiscalYear.Id, number));
                    }
                }
            }

            var existingAccounts = (await ctx.Set<LedgerAccount>()
                .IgnoreQueryFilters([QueryFilterNames.Tenant])
                .Where(a => a.TenantId == tenantId)
                .ToListAsync())
                .ToDictionary(a => a.AccountCode, a => a.Id, StringComparer.Ordinal);
            var existingDefaults = (await ctx.Set<DefaultPostingAccount>()
                .IgnoreQueryFilters([QueryFilterNames.Tenant])
                .Where(d => d.TenantId == tenantId)
                .ToListAsync())
                .Select(d => d.Role)
                .ToHashSet(StringComparer.Ordinal);

            var accounts = new Dictionary<string, Guid>(StringComparer.Ordinal);
            foreach (var (role, code, type) in Roles)
            {
                if (!existingAccounts.TryGetValue(code, out var accountId))
                {
                    accountId = AddAccount(ctx, tenantId, code, type);
                    existingAccounts[code] = accountId;
                }

                accounts[role] = accountId;
                if (!existingDefaults.Contains(role))
                {
                    var posting = new DefaultPostingAccount(role, accountId);
                    posting.AssignTenant(tenantId);
                    _ = ctx.Set<DefaultPostingAccount>().Add(posting);
                    _ = existingDefaults.Add(role);
                }
            }

            var extraAccounts = new (string Key, string Code, string Type)[]
            {
                ("bank", "1010", "asset"),
                ("grir_clearing", "2010", "liability"),
                ("grir_accrued", "2020", "liability"),
                ("grir_accrued_swiss", "2300", "liability"),
            };
            foreach (var (key, code, type) in extraAccounts)
            {
                if (!existingAccounts.TryGetValue(code, out var accountId))
                {
                    accountId = AddAccount(ctx, tenantId, code, type);
                    existingAccounts[code] = accountId;
                }

                accounts[key] = accountId;
            }

            _ = await ctx.SaveChangesAsync();
            return accounts;
        });
    }

    /// <summary>
    /// Reads the accounts a ledger opened by <see cref="SeedPostingLedgerAsync(ApiFactory, Guid, int, int)"/> carries.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The ids of the accounts by role, plus "bank", "grir_clearing" and "grir_accrued".</returns>
    public static Task<IReadOnlyDictionary<string, Guid>> PostingAccountsAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyDictionary<string, Guid>>(async ctx =>
        {
            var accounts = (await ctx.Set<DefaultPostingAccount>().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(d => d.TenantId == tenantId).ToListAsync())
                .ToDictionary(d => d.Role, d => d.AccountId, StringComparer.Ordinal);
            var codes = new Dictionary<string, string>(StringComparer.Ordinal) { ["bank"] = "1010", ["grir_clearing"] = "2010", ["grir_accrued"] = "2020" };
            foreach (var (key, code) in codes)
            {
                accounts[key] = (await ctx.Set<LedgerAccount>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(a => a.TenantId == tenantId && a.AccountCode == code)).Id;
            }

            return accounts;
        });
    }

    /// <summary>
    /// Seeds a procurement world whose tenant has the ledger open and a parity rate between the euro and the Swiss franc, so the
    /// documents of the purchasing modules can be booked.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="label">The label of the world.</param>
    /// <returns>The world.</returns>
    public static Task<ProcurementWorld> SeedProcurementPostingWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedProcurementPostingWorldCoreAsync(factory, label);
    }

    /// <summary>
    /// Stores the parity rates between the euro and the Swiss franc that the booking of a document in the other currency of a tenant
    /// needs. A posting only accepts a rate of its day or of the five days before it, so one rate is stored every six days from
    /// 2020 until two years from now: every date the tests use finds one.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>A task that completes when the rates are saved.</returns>
    public static Task SeedParityRateAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var last = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(2);
            for (var date = new DateOnly(2020, 1, 1); date <= last; date = date.AddDays(InvoiceExchangeRateFreezer.WindowDays + 1))
            {
                var row = new ExchangeRate("EUR", "CHF", date, 1m);
                row.AssignTenant(tenantId);
                ctx.ExchangeRates.Add(row);
            }

            return await ctx.SaveChangesAsync();
        });
    }

    private static async Task<ProcurementWorld> SeedProcurementPostingWorldCoreAsync(ApiFactory factory, string label)
    {
        var world = await factory.SeedProcurementWorldAsync(label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2020, DateTime.UtcNow.Year + 2);
        await factory.SeedParityRateAsync(world.Tenant);
        return world;
    }

    private static Guid AddAccount(ApplicationDbContext ctx, Guid tenantId, string code, string type)
    {
        var debitSide = string.Equals(type, "asset", StringComparison.Ordinal) || string.Equals(type, "expense", StringComparison.Ordinal);
        var account = new LedgerAccount(code, "Account " + code, type, debitSide ? NormalBalances.Debit : NormalBalances.Credit);
        account.AssignTenant(tenantId);
        _ = ctx.Set<LedgerAccount>().Add(account);
        return account.Id;
    }

    private static async Task<IReadOnlyDictionary<string, string>> SeedPostingLedgerCoreAsync(HttpClient client, int firstYear, int lastYear)
    {
        for (var year = firstYear; year <= lastYear; year++)
        {
            var fiscalYear = await client.CreateFiscalYearAsync(year);
            for (var number = 1; number <= 12; number++)
            {
                _ = await client.CreateFiscalPeriodAsync(fiscalYear.Id(), year, number);
            }
        }

        var accounts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (role, code, type) in Roles)
        {
            accounts[role] = (await client.CreateAccountAsync(code, type: type)).Id();
        }

        accounts["bank"] = (await client.CreateAccountAsync("1010")).Id();
        accounts["grir_clearing"] = (await client.CreateAccountAsync("2010", type: "liability")).Id();
        accounts["grir_accrued"] = (await client.CreateAccountAsync("2020", type: "liability")).Id();
        var postingAccounts = Roles.ToDictionary(r => r.Role, r => accounts[r.Role], StringComparer.Ordinal);
        using var response = await client.PutAsJsonAsync(new Uri(SettingsRoot, UriKind.Relative), new { posting_accounts = postingAccounts });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return accounts;
    }
}
