// <copyright file="BudgetingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The budget versions, their approval and their lines.</summary>
/// <param name="factory">The API host.</param>
public sealed class BudgetingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/budgeting";
    private const string Versions = Root + "/versions";

    [Fact]
    public async Task Versions_AreCreatedListedChangedCopiedAndDeleted()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetVersions");

        var first = await scene.Client.CreateAsync(Versions, Version("Budget A"));
        var second = await scene.Client.CreateAsync(Versions, Version("Budget B"));
        using var invalid = await scene.Client.PostAsJsonAsync(Versions, new { });
        using var badFields = await scene.Client.PostAsJsonAsync(Versions, new { name = "x", fiscal_year = 1999, version_type = "scenario", currency = "EURO", granularity = "weekly", seasonal_weights = new[] { -1 } });
        using var zeroWeights = await scene.Client.PostAsJsonAsync(Versions, new { name = "z", fiscal_year = 2026, version_type = "budget", currency = "EUR", seasonal_weights = new int[12] });
        using var taken = await scene.Client.PostAsJsonAsync(Versions, Version("Budget A"));
        using var forbidden = await scene.Reader.PostAsJsonAsync(Versions, Version("Nope"));
        using var listed = await scene.Reader.GetAtAsync(Versions + "?fiscal_year=2026&status=draft&version_type=budget");
        using var badFilter = await scene.Reader.GetAtAsync(Versions + "?fiscal_year=x&status=open&version_type=plan");
        using var renamed = await scene.Client.PutAsJsonAsync($"{Versions}/{first.Id()}", new { name = "Budget C", description = "Plan" });
        using var clash = await scene.Client.PutAsJsonAsync($"{Versions}/{first.Id()}", new { name = "Budget B" });
        _ = await scene.Client.CreateAsync($"{Versions}/{first.Id()}/lines", new { account_id = scene.Account, period = 1, amount = 100 });
        var copy = await scene.Client.CreateAsync($"{Versions}/{first.Id()}/copy", new { name = "Forecast" });
        using var copyTaken = await scene.Client.PostAsJsonAsync($"{Versions}/{first.Id()}/copy", new { name = "Forecast" });
        using var deleted = await scene.Client.DeleteAtAsync($"{Versions}/{second.Id()}");
        using var gone = await scene.Client.GetAtAsync($"{Versions}/{second.Id()}");

        Assert.Equal("draft", Text(first, "status"));
        Assert.Equal("2026-01-01", Text(first, "year_start"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "fiscal_year", "version_type", "currency");
        (await badFields.ReadJsonAsync()).AssertErrors("fiscal_year", "scenario_kind", "currency", "granularity", "seasonal_weights", "seasonal_weights.0");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zeroWeights.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        (await badFilter.ReadJsonAsync()).AssertErrors("fiscal_year", "status", "version_type");
        Assert.Equal("Budget C", Text((await renamed.ReadJsonAsync()).GetProperty("data"), "name"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        Assert.Equal("forecast", Text(copy, "version_type"));
        Assert.Equal(1, copy.GetProperty("lines_count").GetInt32());
        Assert.Equal("100.00", Text(copy, "total_amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, copyTaken.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Approval_MovesAVersionToLockedAndKeepsItImmutable()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetApproval");
        var id = (await scene.Client.CreateAsync(Versions, Version("Budget"))).Id();
        var version = $"{Versions}/{id}";

        using var empty = await scene.Member.PostAsJsonAsync(version + "/submit", new { });
        var line = await scene.Member.CreateAsync(version + "/lines", new { account_id = scene.Account, period = 1, amount = 100 });
        using var early = await scene.Client.PostAsJsonAsync(version + "/approve", new { });
        using var submitted = await scene.Member.PostAsync(new Uri(version + "/submit", UriKind.Relative), content: null);
        using var frozenLine = await scene.Client.PutAsJsonAsync($"{Root}/lines/{line.Id()}", new { amount = 5 });
        using var frozen = await scene.Client.PutAsJsonAsync(version, new { name = "Other" });
        using var memberApproves = await scene.Member.PostAsJsonAsync(version + "/approve", new { });
        using var noReason = await scene.Client.PostAsJsonAsync(version + "/reject", new { });
        using var rejected = await scene.Client.PostAsJsonAsync(version + "/reject", new { comment = "Too high" });
        using var resubmitted = await scene.Member.PostAsJsonAsync(version + "/submit", new { });
        using var approved = await scene.Client.PostAsJsonAsync(version + "/approve", new { comment = "Ok" });
        using var reopened = await scene.Client.PostAsJsonAsync(version + "/reject", new { comment = "Again" });

        var rival = (await scene.Client.CreateAsync(Versions, Version("Rival"))).Id();
        _ = await scene.Client.CreateAsync($"{Versions}/{rival}/lines", new { account_id = scene.Account, period = 1, amount = 1 });
        using var rivalSubmitted = await scene.Client.PostAsJsonAsync($"{Versions}/{rival}/submit", new { });
        using var rivalApproved = await scene.Client.PostAsJsonAsync($"{Versions}/{rival}/approve", new { });
        using var locked = await scene.Client.PostAsJsonAsync(version + "/lock", new { });
        using var kept = await scene.Client.DeleteAtAsync(version);
        using var shown = await scene.Reader.GetAtAsync(version);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozenLine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberApproves.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal("draft", Text((await rejected.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(HttpStatusCode.OK, resubmitted.StatusCode);
        Assert.Equal("approved", Text((await approved.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reopened.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rivalSubmitted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rivalApproved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kept.StatusCode);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("locked", Text(data, "status"));
        Assert.Equal(5, data.GetProperty("approvals").GetArrayLength());
    }

    [Fact]
    public async Task Lines_CanBeBudgetedPerProject_AndTheGridNamesTheProject()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetProjects");
        var id = (await scene.Client.CreateAsync(Versions, Version("Budget"))).Id();
        var lines = $"{Versions}/{id}/lines";
        var project = await scene.Client.CreateProjectAsync(scene.World, "BUD-P1");

        var line = await scene.Client.CreateAsync(lines, new { account_id = scene.Account, project_id = project, period = 1, amount = 10 });
        using var unknown = await scene.Client.PostAsJsonAsync(lines, new { account_id = scene.Account, project_id = Guid.NewGuid(), period = 1, amount = 1 });
        using var byProject = await scene.Reader.GetAtAsync(lines + $"?project_id={project}");
        using var grid = await scene.Reader.GetAtAsync($"{Versions}/{id}/grid");

        Assert.Equal(project.ToString(), Text(line, "project_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("project_id");
        Assert.Equal(1, (await byProject.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var row = (await grid.ReadJsonAsync()).GetProperty("data").GetProperty("rows")[0];
        Assert.Equal(("BUD-P1", "Project BUD-P1"), (Text(row, "project_code"), Text(row, "project_name")));
    }

    [Fact]
    public async Task Lines_AreSavedSpreadListedChangedAndDeleted()
    {
        await using var scene = await Scene.OpenAsync(factory, "BudgetLines");
        var id = (await scene.Client.CreateAsync(Versions, Version("Budget"))).Id();
        var lines = $"{Versions}/{id}/lines";
        var spread = $"{Versions}/{id}/spread";

        var first = await scene.Client.CreateAsync(lines, new { account_id = scene.Account, cost_center_id = scene.CostCenter, period = 1, amount = 10.005m, quantity = 2, unit_price = 5 });
        var again = await scene.Client.CreateAsync(lines, new { account_id = scene.Account, cost_center_id = scene.CostCenter, period = 1, amount = 20 });
        var other = await scene.Client.CreateAsync(lines, new { account_id = scene.Account, cost_center_id = scene.CostCenter, period = 2, amount = 30 });
        using var invalid = await scene.Client.PostAsJsonAsync(lines, new { period = 13, amount = -1 });
        using var noAccount = await scene.Client.PostAsJsonAsync(lines, new { account_id = Guid.NewGuid(), period = 1, amount = 1 });
        using var noCenter = await scene.Client.PostAsJsonAsync(lines, new { account_id = scene.Account, cost_center_id = Guid.NewGuid(), period = 1, amount = 1 });
        using var noVersion = await scene.Client.PostAsJsonAsync($"{Versions}/{Guid.NewGuid()}/lines", new { account_id = scene.Account, period = 1, amount = 1 });
        using var duplicate = await scene.Client.PutAsJsonAsync($"{Root}/lines/{other.Id()}", new { period = 1 });
        using var updated = await scene.Client.PutAsJsonAsync($"{Root}/lines/{other.Id()}", new { amount = 45.5m, notes = "Raised" });
        using var even = await scene.Client.PostAsJsonAsync(spread, new { account_id = scene.Account, total_amount = 100, method = "even", start_period = 1, end_period = 3 });
        using var percentage = await scene.Client.PostAsJsonAsync(spread, new { account_id = scene.Account, total_amount = 100, method = "percentage", start_period = 1, end_period = 2, percentages = new[] { 25, 75 } });
        using var badSum = await scene.Client.PostAsJsonAsync(spread, new { account_id = scene.Account, total_amount = 100, method = "percentage", start_period = 1, end_period = 2, percentages = new[] { 25, 25 } });
        using var noWeights = await scene.Client.PostAsJsonAsync(spread, new { account_id = scene.Account, total_amount = 100, method = "seasonal", start_period = 1, end_period = 2 });
        using var badRange = await scene.Client.PostAsJsonAsync(spread, new { account_id = scene.Account, total_amount = 100, method = "even", start_period = 3, end_period = 2 });
        using var listed = await scene.Reader.GetAtAsync(lines + $"?account_id={scene.Account}&period=1");
        using var byCenter = await scene.Reader.GetAtAsync(lines + $"?cost_center_id={scene.CostCenter}&project_id={Guid.NewGuid()}");
        using var badFilter = await scene.Reader.GetAtAsync(lines + "?account_id=x&period=0");
        using var forbidden = await scene.Reader.DeleteAtAsync($"{Root}/lines/{first.Id()}");
        using var deleted = await scene.Client.DeleteAtAsync($"{Root}/lines/{first.Id()}");
        using var gone = await scene.Client.DeleteAtAsync($"{Root}/lines/{first.Id()}");

        Assert.Equal("10.01", Text(first, "amount"));
        Assert.Equal("2.000", Text(first, "quantity"));
        Assert.Equal("5.0000", Text(first, "unit_price"));
        Assert.Equal(first.Id(), again.Id());
        Assert.Equal("20.00", Text(again, "amount"));
        (await invalid.ReadJsonAsync()).AssertErrors("account_id", "period", "amount");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAccount.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCenter.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noVersion.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("45.50", Text((await updated.ReadJsonAsync()).GetProperty("data"), "amount"));
        var shares = (await even.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(["33.33", "33.33", "33.34"], shares.EnumerateArray().Select(l => Text(l, "amount")));
        Assert.Equal(HttpStatusCode.Created, percentage.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSum.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWeights.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRange.StatusCode);
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await byCenter.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        (await badFilter.ReadJsonAsync()).AssertErrors("account_id", "period");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    private static object Version(string name) => new { name, fiscal_year = 2026, version_type = "budget", currency = "EUR" };

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;

    private sealed class Scene : IAsyncDisposable
    {
        private Scene(PurchasesWorld world, HttpClient client, HttpClient member, HttpClient reader, Guid account, Guid costCenter)
        {
            World = world;
            Client = client;
            Member = member;
            Reader = reader;
            Account = account;
            CostCenter = costCenter;
        }

        public PurchasesWorld World { get; }

        public HttpClient Client { get; }

        public HttpClient Member { get; }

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
            var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "budget-member", TenantRoles.Member);
            return new Scene(
                world,
                await factory.CreateBearerClientAsync(world.OwnerEmail),
                await factory.CreateBearerClientAsync(memberEmail),
                await factory.CreateBearerClientAsync(world.ReaderEmail),
                account,
                center);
        }

        public ValueTask DisposeAsync()
        {
            Client.Dispose();
            Member.Dispose();
            Reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
