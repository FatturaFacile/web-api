// <copyright file="CorporateGroupOperationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Intercompany operations and consolidation runs of the corporate group, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CorporateGroupOperationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Companies = "/api/v1/corporate-group/companies";
    private const string Transactions = "/api/v1/corporate-group/intercompany/transactions";
    private const string Runs = "/api/v1/corporate-group/consolidation/runs";

    /// <summary>An operation is booked on both companies, eliminated by a consolidation and cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Operation_IsBooked_Consolidated_AndCancelled()
    {
        var world = await SeedAsync("CgFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (seller, buyer) = await TwoCompaniesAsync(client, world.Tenant);

        var first = await DataAsync(await client.PostJsonAsync(Transactions, Body(seller, buyer)), HttpStatusCode.Created);
        var second = await DataAsync(await client.PostJsonAsync(Transactions, Body(seller, buyer)), HttpStatusCode.Created);
        var id = first.GetProperty("id").GetGuid();
        var listed = await DataAsync(await client.GetAtAsync(Transactions));
        var shown = await DataAsync(await client.GetAtAsync($"{Transactions}/{id}"));
        var run = await DataAsync(await client.PostJsonAsync(Runs, new { period_start = "2026-01-01", period_end = "2026-12-31" }), HttpStatusCode.Created);
        var runId = run.GetProperty("run").GetProperty("id").GetGuid();
        var runs = await DataAsync(await client.GetAtAsync(Runs));
        var report = await DataAsync(await client.GetAtAsync($"{Runs}/{runId}"));
        var cancelled = await DataAsync(await client.PostJsonAsync($"{Transactions}/{id}/cancel", new { reversal_date = "2026-03-20", reason = "Wrong" }));
        using var again = await client.PostJsonAsync($"{Transactions}/{id}/cancel", new { });
        var after = await DataAsync(await client.PostJsonAsync(Runs, new { period_start = "2026-01-01", period_end = "2026-12-31" }), HttpStatusCode.Created);

        Assert.Equal("posted", first.GetProperty("status").GetString());
        Assert.Equal(1220m, first.GetProperty("gross_amount").GetDecimal());
        Assert.Equal(4, first.GetProperty("documents").GetArrayLength());
        Assert.Equal("ICSI-2026-00001", first.GetProperty("reference").GetString());
        Assert.Equal("ICSI-2026-00002", second.GetProperty("reference").GetString());
        Assert.Equal(2, listed.GetArrayLength());
        Assert.Equal("A", shown.GetProperty("seller").GetProperty("code").GetString());
        Assert.Equal(1, runs.GetArrayLength());
        Assert.Equal(4, report.GetProperty("eliminations").GetArrayLength());
        Assert.Equal(2440m, Line(report, "1400").GetProperty("aggregated_debit").GetDecimal());
        Assert.Equal(0m, Net(report, "1400"));
        Assert.Equal(0m, Net(report, "2400"));
        Assert.Equal(0m, Net(report, "4200"));
        Assert.Equal(0m, Net(report, "5200"));
        Assert.True(report.GetProperty("balance_sheet").GetProperty("is_balanced").GetBoolean());
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.All(cancelled.GetProperty("documents").EnumerateArray(), d => Assert.Equal("cancelled", d.GetProperty("status").GetString()));
        Assert.Equal("corporate_ic_already_cancelled", await CodeAsync(again, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(2, after.GetProperty("eliminations").GetArrayLength());
        Assert.Equal(1220m, Line(after, "1400").GetProperty("aggregated_debit").GetDecimal() - Line(after, "1400").GetProperty("aggregated_credit").GetDecimal());

        var entries = await factory.InGlobalScopeAsync(context => context.Set<JournalEntry>()
            .IgnoreQueryFilters()
            .Where(e => e.TenantId == world.Tenant)
            .ToListAsync());
        Assert.Equal(6, entries.Count);
        Assert.Equal(3, entries.Count(e => e.CompanyId == seller));
        Assert.Equal(3, entries.Count(e => e.CompanyId == buyer));
    }

    /// <summary>Refused operations and runs book nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task InvalidRequests_AreRefused()
    {
        var world = await SeedAsync("CgInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (seller, buyer) = await TwoCompaniesAsync(client, world.Tenant);
        var bare = await CompanyAsync(client, "C", "EUR");
        var franc = await CompanyAsync(client, "D", "CHF");

        using var invalid = await client.PostJsonAsync(Transactions, new { seller_company_id = seller, buyer_company_id = seller, transaction_date = "bad", net_amount = -5 });
        using var unknown = await client.PostJsonAsync(Transactions, Body(seller, Guid.NewGuid()));
        using var currency = await client.PostJsonAsync(Transactions, Body(seller, franc));
        using var accounts = await client.PostJsonAsync(Transactions, Body(seller, bare));
        using var period = await client.PostJsonAsync(Transactions, new { seller_company_id = seller, buyer_company_id = buyer, transaction_date = "2031-01-01", net_amount = 10 });
        using var missing = await client.GetAtAsync($"{Transactions}/{Guid.NewGuid()}");
        using var backwards = await client.PostJsonAsync(Runs, new { period_start = "2026-02-01", period_end = "2026-01-01" });
        using var foreign = await client.PostJsonAsync(Runs, new { period_start = "2026-01-01", period_end = "2026-12-31", company_ids = new[] { Guid.NewGuid() } });
        using var rate = await client.PostJsonAsync(Runs, new { period_start = "2026-01-01", period_end = "2026-12-31" });
        using var noRun = await client.GetAtAsync($"{Runs}/{Guid.NewGuid()}");
        var listed = await DataAsync(await client.GetAtAsync(Transactions));

        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("transaction_date"));
        Assert.True(errors.HasError("net_amount"));
        Assert.True(errors.HasError("seller_company_id"));
        Assert.Equal("company_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal("corporate_ic_currency_mismatch", await CodeAsync(currency, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("corporate_ic_account_missing", await CodeAsync(accounts, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, period.StatusCode);
        Assert.Equal("corporate_ic_transaction_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
        Assert.True((await backwards.ReadJsonAsync()).HasError("period_end"));
        Assert.True((await foreign.ReadJsonAsync()).HasError("company_ids"));
        Assert.Equal("corporate_consolidation_rate_missing", await CodeAsync(rate, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("corporate_consolidation_run_not_found", await CodeAsync(noRun, HttpStatusCode.NotFound));
        Assert.Equal(0, listed.GetArrayLength());
    }

    /// <summary>A member of one company looks at its side only and books nothing on the other.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Members_SeeTheirSideOnly()
    {
        var world = await SeedAsync("CgSides");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var (seller, buyer) = await TwoCompaniesAsync(owner, world.Tenant);
        _ = await DataAsync(await owner.PostJsonAsync($"{Companies}/{seller}/members", new { user_id = world.Member, role = "company_admin" }), HttpStatusCode.Created);
        var created = await DataAsync(await owner.PostJsonAsync(Transactions, Body(seller, buyer)), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetGuid();
        var full = await DataAsync(await owner.PostJsonAsync(Runs, new { period_start = "2026-01-01", period_end = "2026-12-31" }), HttpStatusCode.Created);

        var shown = await DataAsync(await member.GetAtAsync($"{Transactions}/{id}"));
        using var store = await member.PostJsonAsync(Transactions, Body(seller, buyer));
        using var cancel = await member.PostJsonAsync($"{Transactions}/{id}/cancel", new { });
        using var all = await member.PostJsonAsync(Runs, new { period_start = "2026-01-01", period_end = "2026-12-31" });
        using var hidden = await member.GetAtAsync($"{Runs}/{full.GetProperty("run").GetProperty("id").GetString()}");
        _ = await DataAsync(await member.PostJsonAsync(Runs, new { period_start = "2026-01-01", period_end = "2026-12-31", company_ids = new[] { seller } }), HttpStatusCode.Created);
        var visible = await DataAsync(await member.GetAtAsync(Runs));

        Assert.Equal(2, shown.GetProperty("documents").GetArrayLength());
        Assert.Equal("company_permission_denied", await CodeAsync(store, HttpStatusCode.Forbidden));
        Assert.Equal("company_permission_denied", await CodeAsync(cancel, HttpStatusCode.Forbidden));
        Assert.Equal("company_permission_denied", await CodeAsync(all, HttpStatusCode.Forbidden));
        Assert.Equal("company_permission_denied", await CodeAsync(hidden, HttpStatusCode.Forbidden));
        Assert.Equal(1, visible.GetArrayLength());
    }

    private static object Body(Guid seller, Guid buyer) =>
        new { seller_company_id = seller, buyer_company_id = buyer, transaction_date = "2026-03-10", net_amount = 1000, tax_amount = 220, transaction_type = "services" };

    private static JsonElement Line(JsonElement report, string code) =>
        report.GetProperty("trial_balance").GetProperty("accounts").EnumerateArray()
            .Single(a => string.Equals(a.GetProperty("account_code").GetString(), code, StringComparison.Ordinal));

    private static decimal Net(JsonElement report, string code) =>
        Line(report, code).GetProperty("consolidated_debit").GetDecimal() - Line(report, code).GetProperty("consolidated_credit").GetDecimal();

    private static async Task<Guid> CompanyAsync(HttpClient client, string code, string currency) =>
        (await DataAsync(await client.PostJsonAsync(Companies, new { code, legal_name = code, currency }), HttpStatusCode.Created)).GetProperty("id").GetGuid();

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private async Task<(Guid Seller, Guid Buyer)> TwoCompaniesAsync(HttpClient client, Guid tenant)
    {
        _ = await factory.SeedPostingLedgerAsync(tenant);

        // The companies of the tests are in euro: so are the books, which then need no exchange rate
        await factory.UseEuroBooksAsync(tenant);
        var receivable = await AccountAsync(tenant, "1400", "asset", "debit");
        var payable = await AccountAsync(tenant, "2400", "liability", "credit");
        var revenue = await AccountAsync(tenant, "4200", "revenue", "credit");
        var expense = await AccountAsync(tenant, "5200", "expense", "debit");
        var outputVat = await AccountAsync(tenant, "2500", "liability", "credit");
        var inputVat = await AccountAsync(tenant, "1500", "asset", "debit");
        var seller = await CompanyAsync(client, "A", "EUR");
        var buyer = await CompanyAsync(client, "B", "EUR");
        foreach (var company in new[] { seller, buyer })
        {
            _ = await DataAsync(await client.PutJsonAsync($"{Companies}/{company}/accounting-settings", new
            {
                ic_receivable_account_id = receivable,
                ic_payable_account_id = payable,
                ic_revenue_account_id = revenue,
                ic_expense_account_id = expense,
                vat_payable_account_id = outputVat,
                vat_receivable_account_id = inputVat,
            }));
        }

        return (seller, buyer);
    }

    private Task<(Guid Tenant, string OwnerEmail, Guid Member, string MemberEmail)> SeedAsync(string label) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var tenant = await TestData.AddTenantAsync(context, $"{label} {suffix}");
            var owner = await TestData.AddUserAsync(context, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var member = await TestData.AddUserAsync(context, $"{label}-member-{suffix}@api.test", activeTenantId: tenant.Id);
            _ = await TestData.AddMembershipAsync(context, tenant.Id, owner.Id, TenantRoles.Owner);
            _ = await TestData.AddMembershipAsync(context, tenant.Id, member.Id, TenantRoles.Member);
            return (tenant.Id, owner.Email!, member.Id, member.Email!);
        });

    private Task<Guid> AccountAsync(Guid tenant, string code, string type, string normalBalance) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var account = new LedgerAccount(code, "Account " + code, type, normalBalance);
            account.AssignTenant(tenant);
            _ = context.Set<LedgerAccount>().Add(account);
            _ = await context.SaveChangesAsync();
            return account.Id;
        });
}
