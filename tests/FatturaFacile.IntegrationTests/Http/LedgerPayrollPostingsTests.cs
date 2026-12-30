// <copyright file="LedgerPayrollPostingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerPayrollPostingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Payload = /*lang=json,strict*/ """{"year":2026,"month":3,"totals":{"payout_amount":"100"},"amounts_by_code":{"1000":"100"},"kinds":{"1000":"Earning"},"payslip_count":1}""";

    [Fact]
    public async Task Post_PostsAWaitingRunAndRepeatingItChangesNothing()
    {
        var (client, accounts, world) = await SetUpAsync("PpPost");
        using var http = client;
        await ConfigureAccountsAsync(http, accounts);
        var run = await SeedPostingAsync(world.Tenant, "2026-03-31");

        using var first = await http.PostAsJsonAsync($"{PayrollPostingsRoot}/{run}/post", new { });
        using var again = await http.PostAsJsonAsync($"{PayrollPostingsRoot}/{run}/post", new { });
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        var repeated = (await again.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("posted", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(data.GetProperty("journal_entry_id").GetString(), repeated.GetProperty("journal_entry_id").GetString());
    }

    [Fact]
    public async Task Post_WithoutTheConfiguredAccounts_RefusesAndKeepsTheReason()
    {
        var (client, _, world) = await SetUpAsync("PpRefused");
        using var http = client;
        var run = await SeedPostingAsync(world.Tenant, "2026-03-31");

        using var response = await http.PostAsJsonAsync($"{PayrollPostingsRoot}/{run}/post", new { });
        var listed = await http.ReadDataAsync(PayrollPostingsRoot);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("payroll_posting", (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name));
        var posting = Assert.Single(listed.EnumerateArray());
        Assert.Equal("pending", posting.GetProperty("status").GetString());
        Assert.Contains("configure the", posting.GetProperty("last_error").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_ARunInAForeignCurrencyIsRefused()
    {
        var (client, accounts, world) = await SetUpAsync("PpCurrency");
        using var http = client;
        await ConfigureAccountsAsync(http, accounts);
        var run = await SeedPostingAsync(world.Tenant, "2026-03-31", currency: "USD");

        using var response = await http.PostAsJsonAsync($"{PayrollPostingsRoot}/{run}/post", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("the run is in USD", (await response.ReadJsonAsync()).GetProperty("errors").GetProperty("payroll_posting")[0].GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_ARunWithoutAPeriodWaits()
    {
        var (client, accounts, world) = await SetUpAsync("PpPeriod");
        using var http = client;
        await ConfigureAccountsAsync(http, accounts);
        var run = await SeedPostingAsync(world.Tenant, "2030-03-31");

        using var response = await http.PostAsJsonAsync($"{PayrollPostingsRoot}/{run}/post", new { });
        var listed = await http.ReadDataAsync(PayrollPostingsRoot);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("pending", Assert.Single(listed.EnumerateArray()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Post_AnUnknownRunAnswers404()
    {
        var (client, _, _) = await SetUpAsync("PpMissing");
        using var http = client;

        using var response = await http.PostAsJsonAsync($"{PayrollPostingsRoot}/{Guid.NewGuid()}/post", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_AWithdrawnRunIsRefused()
    {
        var (client, accounts, world) = await SetUpAsync("PpWithdrawn");
        using var http = client;
        await ConfigureAccountsAsync(http, accounts);
        var run = await SeedPostingAsync(world.Tenant, "2026-03-31", status: PayrollPostingStatuses.Withdrawn);

        using var response = await http.PostAsJsonAsync($"{PayrollPostingsRoot}/{run}/post", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("[withdrawn]", (await response.ReadJsonAsync()).GetProperty("errors").GetProperty("payroll_posting")[0].GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Index_ListsLatestRunFirstAndFiltersByStatus()
    {
        var (client, _, world) = await SetUpAsync("PpList");
        using var http = client;
        var older = await SeedPostingAsync(world.Tenant, "2026-02-28");
        var newer = await SeedPostingAsync(world.Tenant, "2026-03-31");
        _ = await SeedPostingAsync(world.Tenant, "2026-01-31", status: PayrollPostingStatuses.Withdrawn);

        var all = await http.ReadDataAsync(PayrollPostingsRoot);
        var pending = await http.ReadDataAsync(PayrollPostingsRoot + "?status=pending");
        var posted = await http.ReadDataAsync(PayrollPostingsRoot + "?status=posted");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal([newer, older], pending.EnumerateArray().Select(r => r.GetProperty("payroll_run_id").GetString()));
        Assert.Equal(0, posted.GetArrayLength());
    }

    [Fact]
    public async Task Postings_AreIsolatedBetweenTenants()
    {
        var (client, _, world) = await SetUpAsync("PpIsolation");
        using var http = client;
        var mine = await SeedPostingAsync(world.Tenant, "2026-03-31");
        var (otherClient, _, otherWorld) = await SetUpAsync("PpIsolationOther");
        using var other = otherClient;
        var theirs = await SeedPostingAsync(otherWorld.Tenant, "2026-03-31");

        var list = await http.ReadDataAsync(PayrollPostingsRoot);
        using var cross = await http.PostAsJsonAsync($"{PayrollPostingsRoot}/{theirs}/post", new { });

        Assert.Equal([mine], list.EnumerateArray().Select(r => r.GetProperty("payroll_run_id").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, cross.StatusCode);
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("PpAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var path = $"{PayrollPostingsRoot}/{Guid.NewGuid()}/post";

        using var anonymousRead = await anonymous.GetAtAsync(PayrollPostingsRoot);
        using var deniedRead = await denied.GetAtAsync(PayrollPostingsRoot);
        using var readerRead = await reader.GetAtAsync(PayrollPostingsRoot);
        using var anonymousWrite = await anonymous.PostAsJsonAsync(path, new { });
        using var deniedWrite = await denied.PostAsJsonAsync(path, new { });
        using var readerWrite = await reader.PostAsJsonAsync(path, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync($"{PayrollPostingsRoot}/{Guid.NewGuid()}/post", new { });

        Assert.Equal(419, (int)response.StatusCode);
    }

    private static Task<HttpResponseMessage> ConfigureAccountsAsync(HttpClient http, LedgerJournalsTests.JournalAccounts accounts) =>
        http.PutAsJsonAsync(new Uri(PayrollSettingsRoot, UriKind.Relative), new { salary_expense_account_id = accounts.Debit, employee_payable_account_id = accounts.Credit });

    private async Task<string> SeedPostingAsync(Guid tenant, string runDate, string currency = "EUR", string status = PayrollPostingStatuses.Pending)
    {
        var runId = Guid.CreateVersion7();
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var posting = new PayrollLedgerPosting(runId, DateOnly.ParseExact(runDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), currency, Payload);
            posting.AssignTenant(tenant);
            if (!string.Equals(status, PayrollPostingStatuses.Pending, StringComparison.Ordinal))
            {
                ctx.Entry(posting).Property(nameof(PayrollLedgerPosting.Status)).CurrentValue = status;
            }

            _ = ctx.Set<PayrollLedgerPosting>().Add(posting);
            return await ctx.SaveChangesAsync();
        });
        return runId.ToString();
    }

    private async Task<(HttpClient Client, LedgerJournalsTests.JournalAccounts Accounts, LedgerWorld World)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        // The seeded runs are in euro, so are the books
        await factory.UseEuroBooksAsync(world.Tenant);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await LedgerJournalsTests.SeedAsync(http), world);
    }
}
