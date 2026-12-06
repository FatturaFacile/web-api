// <copyright file="LedgerAccrualsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerAccrualsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_PostsTheEntryOfTheAccrual()
    {
        var (client, accounts) = await SetUpAsync("AcStore");
        using var http = client;

        using var response = await http.PostAsJsonAsync(AccrualsRoot, Body(accounts));
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Accrual posted", json.GetProperty("message").GetString());
        Assert.Equal(("accrued_revenue", "2026-03-31"), (data.GetProperty("accrual_type").GetString(), data.GetProperty("cutoff_date").GetString()));
        Assert.NotEqual(Guid.Empty.ToString(), data.GetProperty("journal_entry_id").GetString());
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422()
    {
        var (client, accounts) = await SetUpAsync("AcInvalid");
        using var http = client;
        var backwards = Body(accounts);
        backwards["coverage_end"] = "2026-02-01";
        var unknownType = Body(accounts);
        unknownType["accrual_type"] = "other";

        using var empty = await http.PostAsJsonAsync(AccrualsRoot, new { });
        using var order = await http.PostAsJsonAsync(AccrualsRoot, backwards);
        using var type = await http.PostAsJsonAsync(AccrualsRoot, unknownType);
        using var types = await http.PostAsJsonAsync(AccrualsRoot, new { accrual_type = 1, total_amount = "x", cutoff_date = "yesterday" });

        Assert.All(new[] { empty, order, type, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Contains("accrual_type", await ErrorKeysAsync(empty));
        Assert.Contains("coverage_end", await ErrorKeysAsync(order));
        Assert.Contains("accrual_type", await ErrorKeysAsync(type));
        Assert.Contains("cutoff_date", await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_PostsOnlyOnce()
    {
        var (client, accounts) = await SetUpAsync("AcIdem");
        using var http = client;
        var key = "ac-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(AccrualsRoot, Body(accounts), key);
        using var replay = await http.PostIdempotentAsync(AccrualsRoot, Body(accounts), key);
        var list = await http.ReadDataAsync(AccrualsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Index_ListsFiltersAndPages()
    {
        var (client, accounts) = await SetUpAsync("AcList");
        using var http = client;
        _ = await CreateAsync(http, accounts);
        var second = Body(accounts);
        second["cutoff_date"] = "2026-04-30";
        using var created = await http.PostAsJsonAsync(AccrualsRoot, second);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var all = await http.ReadDataAsync(AccrualsRoot);
        var byDate = await http.ReadDataAsync(AccrualsRoot + "?cutoff_date=2026-04-30");
        var byType = await http.ReadDataAsync(AccrualsRoot + "?accrual_type=deferred_revenue");
        using var page = await http.GetAtAsync(AccrualsRoot + "?per_page=1&page=2");
        using var values = await http.GetAtAsync(AccrualsRoot + "?grid_values=accrual_type");
        using var badDate = await http.GetAtAsync(AccrualsRoot + "?cutoff_date=soon");

        Assert.Equal(["2026-04-30", "2026-03-31"], all.EnumerateArray().Select(r => r.GetProperty("cutoff_date").GetString()));
        Assert.Equal(1, byDate.GetArrayLength());
        Assert.Equal(0, byType.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(1, (await page.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheAccrualOrNotFound()
    {
        var (client, accounts) = await SetUpAsync("AcShow");
        using var http = client;
        var id = await CreateAsync(http, accounts);

        using var shown = await http.GetAtAsync($"{AccrualsRoot}/{id}");
        using var missing = await http.GetAtAsync($"{AccrualsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(id, (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Preview_SplitsTheAmountWithoutPosting()
    {
        var (client, _) = await SetUpAsync("AcPreview");
        using var http = client;
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["accrual_type"] = "prepaid_expense",
            ["total_amount"] = 1200,
            ["competence_start_date"] = "2026-03-01",
            ["competence_end_date"] = "2026-05-31",
            ["cutoff_date"] = "2026-03-31",
        };

        using var preview = await http.PostAsJsonAsync(AccrualsRoot + "/preview", body);
        using var invalid = await http.PostAsJsonAsync(AccrualsRoot + "/preview", new { total_amount = 0 });
        var list = await http.ReadDataAsync(AccrualsRoot);

        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(92, (await preview.ReadJsonAsync()).GetProperty("data").GetProperty("total_days").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Summary_ReportsTheScheduleOfTheYear()
    {
        var (client, _) = await SetUpAsync("AcSummary");
        using var http = client;

        using var summary = await http.GetAtAsync(AccrualsRoot + "/summary?year=2026");
        using var invalid = await http.GetAtAsync(AccrualsRoot + "/summary?year=1800");
        using var typed = await http.GetAtAsync(AccrualsRoot + "/summary?year=abc");

        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
        Assert.Equal("2026", (await summary.ReadJsonAsync()).GetProperty("data").GetProperty("year_label").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    [Fact]
    public async Task ReconciliationExport_DownloadsTheScheduleAsCsvOrXlsx()
    {
        var (client, _) = await SetUpAsync("AcExport");
        using var http = client;

        using var csv = await http.GetAtAsync(AccrualsRoot + "/reconciliation-export?year=2026&format=csv");
        using var xlsx = await http.GetAtAsync(AccrualsRoot + "/reconciliation-export?year=2026&format=xlsx");
        using var invalid = await http.GetAtAsync(AccrualsRoot + "/reconciliation-export?year=2026&format=pdf");

        Assert.Equal(HttpStatusCode.OK, csv.StatusCode);
        Assert.StartsWith("text/csv", csv.Content.Headers.ContentType!.MediaType, StringComparison.Ordinal);
        Assert.Contains("no-store", csv.Headers.CacheControl!.ToString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.Contains("spreadsheetml", xlsx.Content.Headers.ContentType!.MediaType, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task ClosingEntries_ProcessesTheYear()
    {
        var (client, _) = await SetUpAsync("AcClosing");
        using var http = client;

        using var closing = await http.PostAsJsonAsync(AccrualsRoot + "/closing-entries", new { year = 2026 });
        using var invalid = await http.PostAsJsonAsync(AccrualsRoot + "/closing-entries", new { year = 1800, item_keys = new[] { new { source_type = "nope" } } });
        var json = await closing.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, closing.StatusCode);
        Assert.Equal("Year-end accrual closing entries processed", json.GetProperty("message").GetString());
        Assert.Equal("2026-12-31", json.GetProperty("data").GetProperty("cutoff_date").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Contains("year", await ErrorKeysAsync(invalid));
        Assert.Contains("item_keys.0.source_type", await ErrorKeysAsync(invalid));
    }

    [Fact]
    public async Task Reversals_ProcessesTheAccruals()
    {
        var (client, accounts) = await SetUpAsync("AcReversals");
        using var http = client;
        var id = await CreateAsync(http, accounts);

        using var reversals = await http.PostAsJsonAsync(AccrualsRoot + "/reversals", new { accrual_ids = new[] { id }, reversal_date = "2026-04-01" });
        using var invalid = await http.PostAsJsonAsync(AccrualsRoot + "/reversals", new { accrual_ids = new object[] { "not-a-uuid" } });
        var json = await reversals.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, reversals.StatusCode);
        Assert.Equal("Accrual reversal entries processed", json.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Contains("accrual_ids.0", await ErrorKeysAsync(invalid));
    }

    [Fact]
    public async Task Accruals_AreIsolatedBetweenTenants()
    {
        var (client, accounts) = await SetUpAsync("AcIsolation");
        using var http = client;
        var mine = await CreateAsync(http, accounts);
        var (otherClient, otherAccounts) = await SetUpAsync("AcIsolationOther");
        using var other = otherClient;
        var theirs = await CreateAsync(other, otherAccounts);

        var list = await http.ReadDataAsync(AccrualsRoot);
        using var show = await http.GetAtAsync($"{AccrualsRoot}/{theirs}");

        Assert.Equal([mine], list.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("AcAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(owner);
        var id = await CreateAsync(owner, new Accounts(accounts.Debit, accounts.Credit));
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { AccrualsRoot, $"{AccrualsRoot}/{id}", AccrualsRoot + "/summary", AccrualsRoot + "/reconciliation-export" })
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        foreach (var path in new[] { AccrualsRoot, AccrualsRoot + "/preview", AccrualsRoot + "/closing-entries", AccrualsRoot + "/reversals" })
        {
            using var anonymousWrite = await anonymous.PostAsJsonAsync(path, new { });
            using var deniedWrite = await denied.PostAsJsonAsync(path, new { });
            using var readerWrite = await reader.PostAsJsonAsync(path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        foreach (var path in new[] { AccrualsRoot, AccrualsRoot + "/preview", AccrualsRoot + "/closing-entries", AccrualsRoot + "/reversals" })
        {
            using var response = await client.PostAsJsonAsync(path, new { });
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    private static Dictionary<string, object?> Body(Accounts accounts) =>
        new(StringComparer.Ordinal)
        {
            ["accrual_type"] = "accrued_revenue",
            ["description"] = "Consulting delivered, invoice due",
            ["total_amount"] = 1200,
            ["coverage_start"] = "2026-03-01",
            ["coverage_end"] = "2026-05-31",
            ["cutoff_date"] = "2026-03-31",
            ["income_statement_account_id"] = accounts.Income,
            ["balance_sheet_account_id"] = accounts.Balance,
        };

    private static async Task<string> CreateAsync(HttpClient http, Accounts accounts)
    {
        using var response = await http.PostAsJsonAsync(AccrualsRoot, Body(accounts));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private async Task<(HttpClient Client, Accounts Accounts)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await LedgerJournalsTests.SeedAsync(http);
        return (http, new Accounts(seeded.Debit, seeded.Credit));
    }

    private sealed record Accounts(string Balance, string Income);
}
