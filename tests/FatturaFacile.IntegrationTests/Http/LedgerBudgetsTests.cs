// <copyright file="LedgerBudgetsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerBudgetsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_CreatesADraftOfVersionOne()
    {
        var (http, activity) = await SetUpAsync("BuStore");
        using var client = http;

        using var response = await client.PostAsJsonAsync(BudgetsRoot, new { fiscal_year_id = activity.Accounts.Year, name = "Plan 2026", notes = "First draft" });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Budget created", json.GetProperty("message").GetString());
        Assert.Equal(("Plan 2026", 1, "draft", "First draft"), (data.GetProperty("name").GetString(), data.GetProperty("version").GetInt32(), data.GetProperty("status").GetString(), data.GetProperty("notes").GetString()));
        Assert.Equal(activity.Accounts.Year, data.GetProperty("fiscal_year_id").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("lines").ValueKind);
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422()
    {
        var (http, activity) = await SetUpAsync("BuInvalid");
        using var client = http;
        _ = await CreateAsync(client, activity, "Taken");

        using var empty = await client.PostAsJsonAsync(BudgetsRoot, new { });
        using var unknownYear = await client.PostAsJsonAsync(BudgetsRoot, new { fiscal_year_id = Guid.NewGuid(), name = "X" });
        using var duplicate = await client.PostAsJsonAsync(BudgetsRoot, new { fiscal_year_id = activity.Accounts.Year, name = "Taken" });
        using var tooLong = await client.PostAsJsonAsync(BudgetsRoot, new { fiscal_year_id = activity.Accounts.Year, name = new string('n', 191), notes = new string('t', 5001) });
        using var types = await client.PostAsJsonAsync(BudgetsRoot, new { fiscal_year_id = 5, name = 1, notes = 2 });

        Assert.All(new[] { empty, unknownYear, duplicate, tooLong, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["fiscal_year_id", "name"], await ErrorKeysAsync(empty));
        Assert.Equal(["fiscal_year_id"], await ErrorKeysAsync(unknownYear));
        Assert.Equal(["name"], await ErrorKeysAsync(duplicate));
        Assert.Equal(["name", "notes"], await ErrorKeysAsync(tooLong));
        Assert.Equal(["fiscal_year_id", "name", "notes"], await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_CreatesOnlyOnce()
    {
        var (http, activity) = await SetUpAsync("BuIdem");
        using var client = http;
        var key = "bu-" + Guid.NewGuid().ToString("N");
        var body = new { fiscal_year_id = activity.Accounts.Year, name = "Once" };

        using var first = await client.PostIdempotentAsync(BudgetsRoot, body, key);
        using var replay = await client.PostIdempotentAsync(BudgetsRoot, body, key);
        var list = await client.ReadDataAsync(BudgetsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Index_ListsFiltersAndPages()
    {
        var (http, activity) = await SetUpAsync("BuList");
        using var client = http;
        var alpha = await CreateAsync(client, activity, "Alpha");
        _ = await CreateAsync(client, activity, "Beta");
        using var version = await client.PostAsJsonAsync($"{BudgetsRoot}/{alpha}/new-version", new { });
        Assert.Equal(HttpStatusCode.Created, version.StatusCode);
        var otherYear = await client.CreateFiscalYearAsync(2027);

        var all = await client.ReadDataAsync(BudgetsRoot);
        var byYear = await client.ReadDataAsync($"{BudgetsRoot}?fiscal_year_id={activity.Accounts.Year}");
        var byOtherYear = await client.ReadDataAsync($"{BudgetsRoot}?fiscal_year_id={otherYear.Id()}");
        using var page = await client.GetAtAsync(BudgetsRoot + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(BudgetsRoot + "?grid_values=status");
        using var badYear = await client.GetAtAsync(BudgetsRoot + "?fiscal_year_id=nope");

        Assert.Equal([("Alpha", 2), ("Alpha", 1), ("Beta", 1)], all.EnumerateArray().Select(r => (r.GetProperty("name").GetString()!, r.GetProperty("version").GetInt32())));
        Assert.Equal(3, byYear.GetArrayLength());
        Assert.Equal(0, byOtherYear.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(1, (await page.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheBudgetWithItsLinesOrNotFound()
    {
        var (http, activity) = await SetUpAsync("BuShow");
        using var client = http;
        var id = await CreateAsync(client, activity, "Shown");
        await SetLinesAsync(client, id, activity);

        using var shown = await client.GetAtAsync($"{BudgetsRoot}/{id}");
        using var missing = await client.GetAtAsync($"{BudgetsRoot}/{Guid.NewGuid()}");
        var lines = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(3, lines.GetArrayLength());
        Assert.Equal(3, lines[0].GetProperty("period_number").GetInt32());
        Assert.Contains("120.0000", lines.EnumerateArray().Select(l => l.GetProperty("amount").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Approve_LocksTheBudgetAndIsIdempotent()
    {
        var (http, activity) = await SetUpAsync("BuApprove");
        using var client = http;
        var id = await CreateAsync(client, activity, "Approved");

        using var first = await client.PostAsJsonAsync($"{BudgetsRoot}/{id}/approve", new { });
        var firstJson = await first.ReadJsonAsync();
        using var second = await client.PostAsJsonAsync($"{BudgetsRoot}/{id}/approve", new { });
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");
        using var missing = await client.PostAsJsonAsync($"{BudgetsRoot}/{Guid.NewGuid()}/approve", new { });
        var data = firstJson.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("Budget approved", firstJson.GetProperty("message").GetString());
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("approved_by").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(data.GetProperty("approved_at").GetString(), secondData.GetProperty("approved_at").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task SetLines_ReplacesTheLines()
    {
        var (http, activity) = await SetUpAsync("BuLines");
        using var client = http;
        var id = await CreateAsync(client, activity, "Lines");
        await SetLinesAsync(client, id, activity);

        using var replaced = await client.PutAsJsonAsync($"{BudgetsRoot}/{id}/lines", new { lines = new object[] { new { account_id = activity.Accounts.Credit, period_number = 1, amount = "10.5" } } });
        var json = await replaced.ReadJsonAsync();
        var shown = await client.ReadDataAsync($"{BudgetsRoot}/{id}");

        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal("Budget lines saved", json.GetProperty("message").GetString());
        Assert.Equal("10.5000", Assert.Single(json.GetProperty("data").GetProperty("lines").EnumerateArray()).GetProperty("amount").GetString());
        Assert.Equal(1, shown.GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task SetLines_RejectsInvalidInputWith422AndAnUnknownBudgetWith404()
    {
        var (http, activity) = await SetUpAsync("BuLinesInvalid");
        using var client = http;
        var id = await CreateAsync(client, activity, "Invalid");
        var path = $"{BudgetsRoot}/{id}/lines";
        var valid = new { lines = new object[] { new { account_id = activity.Accounts.Credit, period_number = 1, amount = 1 } } };

        using var absent = await client.PutAsJsonAsync(path, new { });
        using var none = await client.PutAsJsonAsync(path, new { lines = Array.Empty<object>() });
        using var wrongType = await client.PutAsJsonAsync(path, new { lines = "x" });
        using var bad = await client.PutAsJsonAsync(path, new { lines = new object[] { new { account_id = Guid.NewGuid(), cost_center_id = Guid.NewGuid(), period_number = 13, amount = 1.12345 } } });
        using var incomplete = await client.PutAsJsonAsync(path, new { lines = new object[] { new { } } });
        using var low = await client.PutAsJsonAsync(path, new { lines = new object[] { new { account_id = activity.Accounts.Credit, period_number = 0, amount = 1 } } });
        using var types = await client.PutAsJsonAsync(path, new { lines = new object[] { new { account_id = "nope", cost_center_id = 1, period_number = "x", amount = "y" } } });
        using var tooMany = await client.PutAsJsonAsync(path, new { lines = Enumerable.Repeat(new { account_id = activity.Accounts.Credit, period_number = 1, amount = 1 }, 5001) });
        using var missing = await client.PutAsJsonAsync($"{BudgetsRoot}/{Guid.NewGuid()}/lines", valid);

        Assert.All(new[] { absent, none, wrongType, bad, incomplete, low, types, tooMany }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["lines"], await ErrorKeysAsync(absent));
        Assert.Equal(["lines"], await ErrorKeysAsync(none));
        Assert.Equal(["lines"], await ErrorKeysAsync(wrongType));
        Assert.Equal(["lines.0.account_id", "lines.0.amount", "lines.0.cost_center_id", "lines.0.period_number"], await ErrorKeysAsync(bad));
        Assert.Equal(["lines.0.account_id", "lines.0.amount", "lines.0.period_number"], await ErrorKeysAsync(incomplete));
        Assert.Equal(["lines.0.period_number"], await ErrorKeysAsync(low));
        Assert.Equal(["lines.0.account_id", "lines.0.amount", "lines.0.cost_center_id", "lines.0.period_number"], await ErrorKeysAsync(types));
        Assert.Equal(["lines"], await ErrorKeysAsync(tooMany));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task SetLines_OfAnApprovedBudgetIsRefusedWith422()
    {
        var (http, activity) = await SetUpAsync("BuLocked");
        using var client = http;
        var id = await CreateAsync(client, activity, "Locked");
        using var approve = await client.PostAsJsonAsync($"{BudgetsRoot}/{id}/approve", new { });
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);

        using var response = await client.PutAsJsonAsync($"{BudgetsRoot}/{id}/lines", new { lines = new object[] { new { account_id = activity.Accounts.Credit, period_number = 1, amount = 1 } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines"], await ErrorKeysAsync(response));
    }

    [Fact]
    public async Task NewVersion_CopiesTheBudgetIntoANewDraft()
    {
        var (http, activity) = await SetUpAsync("BuVersion");
        using var client = http;
        var id = await CreateAsync(client, activity, "Versioned");
        await SetLinesAsync(client, id, activity);
        using var approve = await client.PostAsJsonAsync($"{BudgetsRoot}/{id}/approve", new { });
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);

        using var second = await client.PostAsJsonAsync($"{BudgetsRoot}/{id}/new-version", new { });
        var secondJson = await second.ReadJsonAsync();
        var secondData = secondJson.GetProperty("data");
        using var third = await client.PostAsJsonAsync($"{BudgetsRoot}/{id}/new-version", new { });
        using var missing = await client.PostAsJsonAsync($"{BudgetsRoot}/{Guid.NewGuid()}/new-version", new { });

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal("Budget version created", secondJson.GetProperty("message").GetString());
        Assert.NotEqual(id, secondData.Id());
        Assert.Equal((2, "draft", "Versioned"), (secondData.GetProperty("version").GetInt32(), secondData.GetProperty("status").GetString(), secondData.GetProperty("name").GetString()));
        Assert.Equal(3, secondData.GetProperty("lines").GetArrayLength());
        Assert.Equal(3, (await third.ReadJsonAsync()).GetProperty("data").GetProperty("version").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Variance_ComparesTheBudgetWithThePostedFigures()
    {
        var (http, activity) = await SetUpAsync("BuVariance");
        using var client = http;
        var id = await CreateAsync(client, activity, "Variance");
        await SetLinesAsync(client, id, activity);

        var all = await client.ReadDataAsync($"{BudgetsRoot}/{id}/variance");
        var byCenter = await client.ReadDataAsync($"{BudgetsRoot}/{id}/variance?cost_center_id={activity.CostCenter}");
        var later = await client.ReadDataAsync($"{BudgetsRoot}/{id}/variance?period_from=4&period_to=4");
        var clamped = await client.ReadDataAsync($"{BudgetsRoot}/{id}/variance?period_from=-3&period_to=99");
        var rows = all.GetProperty("rows");

        Assert.Equal(["1100", "4000", "6000"], await CodesOfAsync(client, rows));
        Assert.Equal(("0.0000", "110.0000", "110.0000", null, false), Row(rows[0]));
        Assert.Equal(("220.0000", "150.0000", "-70.0000", "-31.82", false), Row(rows[1]));
        Assert.Equal(("30.0000", "40.0000", "10.0000", "33.33", false), Row(rows[2]));
        Assert.Equal(("250.0000", "300.0000", "50.0000"), (all.GetProperty("totals").GetProperty("budget").GetString(), all.GetProperty("totals").GetProperty("actual").GetString(), all.GetProperty("totals").GetProperty("variance").GetString()));
        Assert.Equal(("0.0000", "100.0000", "100.0000", null, true), Row(byCenter.GetProperty("rows")[0]));
        Assert.Equal(activity.CostCenter, byCenter.GetProperty("cost_center_id").GetString());
        Assert.Equal(("100.0000", "0.0000", "-100.0000", "-100.00", false), Row(Assert.Single(later.GetProperty("rows").EnumerateArray())));
        Assert.Equal((1, 12), (clamped.GetProperty("period_from").GetInt32(), clamped.GetProperty("period_to").GetInt32()));
    }

    [Fact]
    public async Task Variance_RejectsBadValuesWith422AndAnUnknownBudgetWith404()
    {
        var (http, activity) = await SetUpAsync("BuVarianceInvalid");
        using var client = http;
        var id = await CreateAsync(client, activity, "VarianceInvalid");

        using var period = await client.GetAtAsync($"{BudgetsRoot}/{id}/variance?period_from=abc");
        using var center = await client.GetAtAsync($"{BudgetsRoot}/{id}/variance?cost_center_id=nope");
        using var missing = await client.GetAtAsync($"{BudgetsRoot}/{Guid.NewGuid()}/variance");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, period.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, center.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task RollingForecast_KeepsTheBudgetOrRepeatsTheRunRate()
    {
        var (http, activity) = await SetUpAsync("BuForecast");
        using var client = http;
        var id = await CreateAsync(client, activity, "Forecast");
        await SetLinesAsync(client, id, activity);

        var budget = await client.ReadDataAsync($"{BudgetsRoot}/{id}/rolling-forecast?as_of_period=3");
        var runRate = await client.ReadDataAsync($"{BudgetsRoot}/{id}/rolling-forecast?as_of_period=3&method=run_rate");
        var unknown = await client.ReadDataAsync($"{BudgetsRoot}/{id}/rolling-forecast?as_of_period=3&method=zzz");
        var over = await client.ReadDataAsync($"{BudgetsRoot}/{id}/rolling-forecast?as_of_period=99");
        var under = await client.ReadDataAsync($"{BudgetsRoot}/{id}/rolling-forecast?as_of_period=-5");
        var current = await client.ReadDataAsync($"{BudgetsRoot}/{id}/rolling-forecast");

        var revenue = budget.GetProperty("rows")[1];
        Assert.Equal(("budget", 3), (budget.GetProperty("method").GetString(), budget.GetProperty("as_of_period").GetInt32()));
        Assert.Equal(("150.0000", "100.0000", "250.0000", "220.0000", "30.0000"), Forecast(revenue));
        Assert.Equal(12, revenue.GetProperty("periods").GetArrayLength());
        Assert.Equal(("actual", "forecast"), (revenue.GetProperty("periods")[2].GetProperty("basis").GetString(), revenue.GetProperty("periods")[3].GetProperty("basis").GetString()));
        Assert.Equal(("110.0000", "0.0000", "110.0000", "0.0000", "110.0000"), Forecast(budget.GetProperty("rows")[0]));
        Assert.Equal(("40.0000", "0.0000", "40.0000", "30.0000", "10.0000"), Forecast(budget.GetProperty("rows")[2]));
        Assert.Equal(("300.0000", "100.0000", "400.0000", "250.0000", "150.0000"), (budget.GetProperty("totals").GetProperty("actual_to_date").GetString(), budget.GetProperty("totals").GetProperty("forecast_remaining").GetString(), budget.GetProperty("totals").GetProperty("full_year_forecast").GetString(), budget.GetProperty("totals").GetProperty("annual_budget").GetString(), budget.GetProperty("totals").GetProperty("variance").GetString()));
        Assert.Equal("run_rate", runRate.GetProperty("method").GetString());
        Assert.Equal(("150.0000", "450.0000", "600.0000", "220.0000", "380.0000"), Forecast(runRate.GetProperty("rows")[1]));
        Assert.Equal("budget", unknown.GetProperty("method").GetString());
        Assert.Equal(12, over.GetProperty("as_of_period").GetInt32());
        Assert.Equal("0.0000", over.GetProperty("rows")[0].GetProperty("forecast_remaining").GetString());
        Assert.Equal(0, under.GetProperty("as_of_period").GetInt32());
        Assert.Equal("0.0000", under.GetProperty("rows")[0].GetProperty("actual_to_date").GetString());
        Assert.InRange(current.GetProperty("as_of_period").GetInt32(), 1, 12);
    }

    [Fact]
    public async Task RollingForecast_RejectsABadPeriodWith422AndAnUnknownBudgetWith404()
    {
        var (http, activity) = await SetUpAsync("BuForecastInvalid");
        using var client = http;
        var id = await CreateAsync(client, activity, "ForecastInvalid");

        using var bad = await client.GetAtAsync($"{BudgetsRoot}/{id}/rolling-forecast?as_of_period=abc");
        using var missing = await client.GetAtAsync($"{BudgetsRoot}/{Guid.NewGuid()}/rolling-forecast");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Budgets_AreIsolatedBetweenTenants()
    {
        var (http, activity) = await SetUpAsync("BuIsolation");
        using var client = http;
        var mine = await CreateAsync(client, activity, "Mine");
        var (otherHttp, otherActivity) = await SetUpAsync("BuIsolationOther");
        using var other = otherHttp;
        var theirs = await CreateAsync(other, otherActivity, "Theirs");
        var lines = new { lines = new object[] { new { account_id = otherActivity.Accounts.Credit, period_number = 1, amount = 1 } } };

        var list = await client.ReadDataAsync(BudgetsRoot);
        using var show = await client.GetAtAsync($"{BudgetsRoot}/{theirs}");
        using var approve = await client.PostAsJsonAsync($"{BudgetsRoot}/{theirs}/approve", new { });
        using var put = await other.PutAsJsonAsync($"{BudgetsRoot}/{mine}/lines", lines);
        using var version = await client.PostAsJsonAsync($"{BudgetsRoot}/{theirs}/new-version", new { });
        using var variance = await client.GetAtAsync($"{BudgetsRoot}/{theirs}/variance");
        using var forecast = await client.GetAtAsync($"{BudgetsRoot}/{theirs}/rolling-forecast");

        Assert.Equal([mine], list.EnumerateArray().Select(r => r.Id()));
        Assert.All(new[] { show, approve, put, version, variance, forecast }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("BuAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var activity = await LedgerActivity.SeedAsync(owner);
        var id = await CreateAsync(owner, activity, "Access");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { BudgetsRoot, $"{BudgetsRoot}/{id}", $"{BudgetsRoot}/{id}/variance", $"{BudgetsRoot}/{id}/rolling-forecast" })
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        foreach (var path in new[] { BudgetsRoot, $"{BudgetsRoot}/{id}/approve", $"{BudgetsRoot}/{id}/new-version" })
        {
            using var anonymousWrite = await anonymous.PostAsJsonAsync(path, new { });
            using var deniedWrite = await denied.PostAsJsonAsync(path, new { });
            using var readerWrite = await reader.PostAsJsonAsync(path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        }

        using var anonymousPut = await anonymous.PutAsJsonAsync($"{BudgetsRoot}/{id}/lines", new { });
        using var deniedPut = await denied.PutAsJsonAsync($"{BudgetsRoot}/{id}/lines", new { });
        using var readerPut = await reader.PutAsJsonAsync($"{BudgetsRoot}/{id}/lines", new { });
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousPut.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPut.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPut.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var path in new[] { BudgetsRoot, $"{BudgetsRoot}/{id}/approve", $"{BudgetsRoot}/{id}/new-version" })
        {
            using var response = await client.PostAsJsonAsync(path, new { });
            Assert.Equal(419, (int)response.StatusCode);
        }

        using var put = await client.PutAsJsonAsync($"{BudgetsRoot}/{id}/lines", new { });
        Assert.Equal(419, (int)put.StatusCode);
    }

    private static (string Budget, string Actual, string Variance, string? Percent, bool Favorable) Row(JsonElement item) =>
        (item.GetProperty("budget").GetString()!, item.GetProperty("actual").GetString()!, item.GetProperty("variance").GetString()!, item.GetProperty("variance_percent").GetString(), item.GetProperty("favorable").GetBoolean());

    private static (string Actual, string Remaining, string FullYear, string Annual, string Variance) Forecast(JsonElement row) =>
        (row.GetProperty("actual_to_date").GetString()!, row.GetProperty("forecast_remaining").GetString()!, row.GetProperty("full_year_forecast").GetString()!, row.GetProperty("annual_budget").GetString()!, row.GetProperty("variance").GetString()!);

    private static Task<string[]> CodesOfAsync(HttpClient client, JsonElement rows)
    {
        ArgumentNullException.ThrowIfNull(client);
        return Task.FromResult<string[]>([.. rows.EnumerateArray().Select(r => r.GetProperty("account_code").GetString()!)]);
    }

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private static async Task<string> CreateAsync(HttpClient client, LedgerActivity activity, string name)
    {
        using var response = await client.PostAsJsonAsync(BudgetsRoot, new { fiscal_year_id = activity.Accounts.Year, name });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task SetLinesAsync(HttpClient client, string id, LedgerActivity activity)
    {
        var lines = new object[]
        {
            new { account_id = activity.Accounts.Credit, period_number = 3, amount = 120 },
            new { account_id = activity.Expense, cost_center_id = activity.CostCenter, period_number = 3, amount = 30 },
            new { account_id = activity.Accounts.Credit, period_number = 4, amount = 100 },
        };
        using var response = await client.PutAsJsonAsync($"{BudgetsRoot}/{id}/lines", new { lines });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<(HttpClient Client, LedgerActivity Activity)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await LedgerActivity.SeedAsync(http));
    }
}
