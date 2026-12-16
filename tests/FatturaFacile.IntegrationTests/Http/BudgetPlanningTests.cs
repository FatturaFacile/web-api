// <copyright file="BudgetPlanningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The drivers, the grid and the version family of the budgets.</summary>
/// <param name="factory">The API host.</param>
public sealed class BudgetPlanningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/budgeting";
    private const string Versions = Root + "/versions";

    [Fact]
    public async Task Drivers_AreSavedListedGeneratedAndDeleted()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetDrivers");
        var version = await scene.VersionAsync("Budget", 2026);
        var drivers = version + "/drivers";

        var driver = await scene.Client.CreateAsync(drivers, new { name = "Staff", account_id = scene.Account, quantity = 3, rate = 100, spread_method = "even", start_period = 1, end_period = 3 });
        var idle = await scene.Client.CreateAsync(drivers, new { name = "Idle", account_id = scene.Account, quantity = 1, rate = 1, spread_method = "percentage", percentages = new[] { 100 }, start_period = 4, end_period = 4, is_active = false });
        using var invalid = await scene.Client.PostAsJsonAsync(drivers, new { });
        using var badRange = await scene.Client.PostAsJsonAsync(drivers, new { name = "x", account_id = scene.Account, quantity = 1, rate = 1, spread_method = "even", start_period = 3, end_period = 2 });
        using var noWeights = await scene.Client.PostAsJsonAsync(drivers, new { name = "x", account_id = scene.Account, quantity = 1, rate = 1, spread_method = "seasonal", start_period = 1, end_period = 2 });
        using var forbidden = await scene.Reader.PostAsync(new Uri($"{Root}/drivers/{driver.Id()}/generate", UriKind.Relative), content: null);
        using var generated = await scene.Client.PostAsync(new Uri($"{Root}/drivers/{driver.Id()}/generate", UriKind.Relative), content: null);
        using var updated = await scene.Client.PutAsJsonAsync($"{Root}/drivers/{driver.Id()}", new { rate = 200, end_period = 2 });
        using var all = await scene.Client.PostAsync(new Uri(version + "/generate-drivers", UriKind.Relative), content: null);
        using var lines = await scene.Reader.GetAtAsync(version + "/lines");
        using var listed = await scene.Reader.GetAtAsync(drivers);
        using var deleted = await scene.Client.DeleteAtAsync($"{Root}/drivers/{driver.Id()}");
        using var gone = await scene.Client.DeleteAtAsync($"{Root}/drivers/{driver.Id()}");
        using var left = await scene.Reader.GetAtAsync(version + "/lines");

        Assert.Equal("300.00", Text(driver, "total_amount"));
        Assert.False(idle.GetProperty("is_active").GetBoolean());
        (await invalid.ReadJsonAsync()).AssertErrors("name", "account_id", "quantity", "rate", "spread_method", "start_period", "end_period");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRange.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWeights.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(3, (await Data(generated)).GetArrayLength());
        Assert.Equal("600.00", Text(await Data(updated), "total_amount"));
        Assert.Equal(2, (await Data(all)).GetProperty("lines").GetInt32());
        Assert.Equal(["300.00", "300.00"], (await Data(lines)).EnumerateArray().Select(l => Text(l, "amount")));
        Assert.Equal(2, (await Data(listed)).GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(0, (await Data(left)).GetArrayLength());
    }

    [Fact]
    public async Task Grid_IsSavedByQuarterTransferredAndAudited()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetGrid");
        var version = await scene.VersionAsync("Budget", 2026, granularity: "quarterly");

        using var saved = await scene.Client.PutAsJsonAsync(version + "/grid", new { cells = new[] { new { account_id = scene.Account, cost_center_id = (Guid?)null, slot = 1, amount = 100m } } });
        using var outside = await scene.Client.PutAsJsonAsync(version + "/grid", new { cells = new[] { new { account_id = scene.Account, slot = 5, amount = 1 } } });
        using var empty = await scene.Client.PutAsJsonAsync(version + "/grid", new { cells = Array.Empty<object>() });
        using var badCell = await scene.Client.PutAsJsonAsync(version + "/grid", new { cells = new[] { new { slot = 0, amount = -1 } } });
        using var same = await scene.Client.PostAsJsonAsync(version + "/transfer", new { from = new { account_id = scene.Account }, to = new { account_id = scene.Account }, period = 1, amount = 1 });
        using var tooMuch = await scene.Client.PostAsJsonAsync(version + "/transfer", new { from = new { account_id = scene.Account }, to = new { account_id = scene.Account, cost_center_id = scene.CostCenter }, period = 1, amount = 1000 });
        using var missing = await scene.Client.PostAsJsonAsync(version + "/transfer", new { period = 1, amount = 1 });
        using var moved = await scene.Client.PostAsJsonAsync(version + "/transfer", new { from = new { account_id = scene.Account }, to = new { account_id = scene.Account, cost_center_id = scene.CostCenter }, period = 1, amount = 10, comment = "Move" });
        using var grid = await scene.Reader.GetAtAsync(version + "/grid");
        using var audit = await scene.Reader.GetAtAsync(version + "/audit");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("cells");
        (await badCell.ReadJsonAsync()).AssertErrors("cells.0.account_id", "cells.0.slot", "cells.0.amount");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, same.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        (await missing.ReadJsonAsync()).AssertErrors("from", "to");
        Assert.Equal(HttpStatusCode.NoContent, moved.StatusCode);
        var data = await Data(grid);
        Assert.Equal(4, data.GetProperty("slots").GetArrayLength());
        Assert.Equal(2, data.GetProperty("rows").GetArrayLength());
        Assert.Equal("100.00", Text(data.GetProperty("totals"), "total"));
        Assert.Equal(["transfer", "grid_saved"], (await Data(audit)).EnumerateArray().Select(e => Text(e, "action")));
    }

    [Fact]
    public async Task VersionFamily_IsBuiltFromApprovedVersions()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetFamily");
        var draft = await scene.VersionAsync("Budget", 2026);
        _ = await scene.Client.CreateAsync(draft + "/lines", new { account_id = scene.Account, period = 1, amount = 100 });
        _ = await scene.Client.CreateAsync(draft + "/lines", new { account_id = scene.Account, period = 2, amount = 100 });
        await scene.PostExpenseAsync(new DateOnly(2026, 1, 15), 40m);

        using var earlyForecast = await scene.Client.PostAsJsonAsync(draft + "/reforecast", new { name = "F", from_period = 2 });
        using var earlyRevise = await scene.Client.PostAsJsonAsync(draft + "/revise", new { reason = "Why" });
        using var scenario = await scene.Client.PostAsJsonAsync(draft + "/scenario", new { name = "Worst", scenario_kind = "worst_case", adjustment_percent = -10 });
        await scene.ApproveAsync(draft);
        using var forecast = await scene.Client.PostAsJsonAsync(draft + "/reforecast", new { name = "F", from_period = 2 });
        using var noReason = await scene.Client.PostAsJsonAsync(draft + "/revise", new { });
        using var revised = await scene.Client.PostAsJsonAsync(draft + "/revise", new { reason = "Costs" });
        using var twice = await scene.Client.PostAsJsonAsync(draft + "/revise", new { reason = "Again" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyForecast.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyRevise.StatusCode);
        Assert.Equal("180.00", Text(await Data(scenario), "total_amount"));
        Assert.Equal(HttpStatusCode.Created, forecast.StatusCode);
        Assert.Equal("200.00", Text(await Data(forecast), "total_amount"));
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(1, (await Data(revised)).GetProperty("revision_number").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
    }

    [Fact]
    public async Task RollForward_MovesTheWindowOfAnApprovedRollingForecast()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetRoll");
        var future = await scene.VersionAsync("Rolling", 2090, type: "rolling_forecast");
        _ = await scene.Client.CreateAsync(future + "/lines", new { account_id = scene.Account, period = 1, amount = 100 });

        using var notApproved = await scene.Client.PostAsync(new Uri(future + "/roll-forward", UriKind.Relative), content: null);
        await scene.ApproveAsync(future);
        using var rolled = await scene.Client.PostAsync(new Uri(future + "/roll-forward", UriKind.Relative), content: null);
        using var taken = await scene.Client.PostAsync(new Uri(future + "/roll-forward", UriKind.Relative), content: null);
        using var invalid = await scene.Client.PostAsJsonAsync(future + "/roll-forward", new { shift_months = 13 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notApproved.StatusCode);
        var data = await Data(rolled);
        Assert.Equal("2090-02-01", Text(data, "year_start"));
        Assert.Equal(1, data.GetProperty("reforecast_from_period").GetInt32());
        Assert.Equal(12, data.GetProperty("lines_count").GetInt32());
        Assert.Equal("100.00", Text(data, "total_amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("shift_months");
    }

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;

    private static async Task<JsonElement> Data(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private sealed class Scene : IAsyncDisposable
    {
        private readonly ApiFactory _factory;
        private readonly Guid _tenant;

        private Scene(ApiFactory factory, Guid tenant, HttpClient client, HttpClient reader, Guid account, Guid costCenter)
        {
            _factory = factory;
            _tenant = tenant;
            Client = client;
            Reader = reader;
            Account = account;
            CostCenter = costCenter;
        }

        public HttpClient Client { get; }

        public HttpClient Reader { get; }

        public Guid Account { get; }

        public Guid CostCenter { get; }

        public static async Task<Scene> OpenAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedPurchasesWorldAsync(label);
            var (account, center) = await factory.InGlobalScopeAsync(async context =>
            {
                var expense = new LedgerAccount("6500", "Office supplies", LedgerAccountTypes.Expense, NormalBalances.Debit);
                expense.AssignTenant(world.Tenant);
                var costCenter = new CostCenter("CC1", "Sales");
                costCenter.AssignTenant(world.Tenant);
                _ = context.Add(expense);
                _ = context.Add(costCenter);
                _ = await context.SaveChangesAsync();
                return (expense.Id, costCenter.Id);
            });
            return new Scene(
                factory,
                world.Tenant,
                await factory.CreateBearerClientAsync(world.OwnerEmail),
                await factory.CreateBearerClientAsync(world.ReaderEmail),
                account,
                center);
        }

        public async Task<string> VersionAsync(string name, int year, string type = "budget", string granularity = "monthly") =>
            $"{Versions}/{(await Client.CreateAsync(Versions, new { name, fiscal_year = year, version_type = type, currency = "EUR", granularity })).Id()}";

        public async Task ApproveAsync(string version)
        {
            using var submitted = await Client.PostAsJsonAsync(version + "/submit", new { });
            using var approved = await Client.PostAsJsonAsync(version + "/approve", new { });
            Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        }

        public async Task PostExpenseAsync(DateOnly date, decimal amount)
        {
            var year = await Client.CreateFiscalYearAsync(date.Year);
            var period = await Client.CreateFiscalPeriodAsync(year.Id(), date.Year, date.Month);
            var periodId = Guid.Parse(period.Id(), CultureInfo.InvariantCulture);
            _ = await _factory.InGlobalScopeAsync(async context =>
            {
                var journal = new JournalEntry(periodId, "BUD-1", date, date, "Expense", "statutory", "general");
                journal.AssignTenant(_tenant);
                journal.Post(DateTime.UtcNow, null);
                var line = new JournalLine(journal.Id, date, 1, Account, "Expense", amount, 0m, "EUR", 1m, null, null);
                line.AssignTenant(_tenant);
                context.AddRange(journal, line);
                return await context.SaveChangesAsync();
            });
        }

        public ValueTask DisposeAsync()
        {
            Client.Dispose();
            Reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
