// <copyright file="LedgerReconciliationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerReconciliationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_ReconcilesTheReceivablesControlAccount()
    {
        var (client, accounts) = await SetUpAsync("RcStore");
        using var http = client;

        using var response = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = "subledger_ar", fiscal_period_id = accounts.MarchPeriod });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Reconciliation completed", json.GetProperty("message").GetString());
        Assert.Equal(("subledger_ar", "balanced", accounts.MarchPeriod), (data.GetProperty("reconciliation_type").GetString(), data.GetProperty("status").GetString(), data.GetProperty("period_id").GetString()));
    }

    [Fact]
    public async Task Store_ReportsADiscrepancyWhenTheLedgerHoldsABalanceWithoutOpenItems()
    {
        var (client, accounts) = await SetUpAsync("RcVariance");
        using var http = client;
        using var journal = await http.PostAsJsonAsync(JournalsRoot, LedgerJournalsTests.Body(accounts, "2026-03-31"));
        Assert.Equal(HttpStatusCode.Created, journal.StatusCode);

        using var response = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = "subledger_ar", fiscal_period_id = accounts.MarchPeriod });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(100m, data.GetProperty("gl_balance").GetDecimal());
        Assert.Equal("discrepancy", data.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422()
    {
        var (client, _) = await SetUpAsync("RcInvalid");
        using var http = client;

        using var empty = await http.PostAsJsonAsync(ReconciliationsRoot, new { });
        using var type = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = "other", fiscal_period_id = Guid.NewGuid() });
        using var period = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = "subledger_ar", fiscal_period_id = Guid.NewGuid() });
        using var malformed = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = "subledger_ar", fiscal_period_id = "nope" });
        using var types = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = 1, fiscal_period_id = 2 });

        Assert.All(new[] { empty, type, period, malformed, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["fiscal_period_id", "reconciliation_type"], await ErrorKeysAsync(empty));
        Assert.Contains("reconciliation_type", await ErrorKeysAsync(type));
        Assert.Contains("fiscal_period_id", await ErrorKeysAsync(period));
        Assert.Contains("fiscal_period_id", await ErrorKeysAsync(malformed));
        Assert.Equal(["fiscal_period_id", "reconciliation_type"], await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReconcilesOnlyOnce()
    {
        var (client, accounts) = await SetUpAsync("RcIdem");
        using var http = client;
        var key = "rc-" + Guid.NewGuid().ToString("N");
        var body = new { reconciliation_type = "subledger_ar", fiscal_period_id = accounts.MarchPeriod };

        using var first = await http.PostIdempotentAsync(ReconciliationsRoot, body, key);
        using var replay = await http.PostIdempotentAsync(ReconciliationsRoot, body, key);
        var list = await http.ReadDataAsync(ReconciliationsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Store_CreatesTheGrIrClearingAccountWhenTheChartHasNone()
    {
        var (client, accounts) = await SetUpAsync("RcGrIr");
        using var http = client;

        using var response = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = "gr_ir", fiscal_period_id = accounts.MarchPeriod });
        var codes = (await http.ReadDataAsync(AccountsRoot + "?per_page=200")).Codes();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("2010", codes);
    }

    [Fact]
    public async Task Index_ListsNewestFirstAndPages()
    {
        var (client, accounts) = await SetUpAsync("RcList");
        using var http = client;
        var first = await RunAsync(http, "subledger_ar", accounts.MarchPeriod);
        var second = await RunAsync(http, "gr_ir", accounts.MarchPeriod);

        var all = await http.ReadDataAsync(ReconciliationsRoot);
        using var page = await http.GetAtAsync(ReconciliationsRoot + "?per_page=1&page=2");
        using var values = await http.GetAtAsync(ReconciliationsRoot + "?grid_values=reconciliation_type");

        Assert.Equal([second, first], all.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(1, (await page.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheRunOrNotFound()
    {
        var (client, accounts) = await SetUpAsync("RcShow");
        using var http = client;
        var id = await RunAsync(http, "subledger_ar", accounts.MarchPeriod);

        using var shown = await http.GetAtAsync($"{ReconciliationsRoot}/{id}");
        using var missing = await http.GetAtAsync($"{ReconciliationsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(id, (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Reconciliations_AreIsolatedBetweenTenants()
    {
        var (client, accounts) = await SetUpAsync("RcIsolation");
        using var http = client;
        var mine = await RunAsync(http, "subledger_ar", accounts.MarchPeriod);
        var (otherClient, otherAccounts) = await SetUpAsync("RcIsolationOther");
        using var other = otherClient;
        var theirs = await RunAsync(other, "subledger_ar", otherAccounts.MarchPeriod);

        var list = await http.ReadDataAsync(ReconciliationsRoot);
        using var show = await http.GetAtAsync($"{ReconciliationsRoot}/{theirs}");
        using var foreignPeriod = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = "subledger_ar", fiscal_period_id = otherAccounts.MarchPeriod });

        Assert.Equal([mine], list.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignPeriod.StatusCode);
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("RcAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(owner);
        var id = await RunAsync(owner, "subledger_ar", accounts.MarchPeriod);
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { ReconciliationsRoot, $"{ReconciliationsRoot}/{id}" })
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        using var anonymousWrite = await anonymous.PostAsJsonAsync(ReconciliationsRoot, new { });
        using var deniedWrite = await denied.PostAsJsonAsync(ReconciliationsRoot, new { });
        using var readerWrite = await reader.PostAsJsonAsync(ReconciliationsRoot, new { });
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync(ReconciliationsRoot, new { });

        Assert.Equal(419, (int)response.StatusCode);
    }

    private static async Task<string> RunAsync(HttpClient http, string type, string period)
    {
        using var response = await http.PostAsJsonAsync(ReconciliationsRoot, new { reconciliation_type = type, fiscal_period_id = period });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private async Task<(HttpClient Client, LedgerJournalsTests.JournalAccounts Accounts)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await LedgerJournalsTests.SeedAsync(http));
    }
}
