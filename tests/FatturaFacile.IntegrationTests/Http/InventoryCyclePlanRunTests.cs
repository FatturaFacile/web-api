// <copyright file="InventoryCyclePlanRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCyclePlanRunTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/cycle-count-plans";

    [Fact]
    public async Task Generate_CreatesOnePlanPerClass_ThenUpdatesThemKeepingTheirSchedule()
    {
        var world = await factory.SeedInventoryWorldAsync("Gen");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.PostAsJsonAsync(Root + "/generate", new { warehouse_id = stock.Warehouse, freezes_stock = true });
        using var second = await owner.PostAsJsonAsync(Root + "/generate", new { warehouse_id = stock.Warehouse });
        using var list = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var plans = (await first.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(["A", "B", "C"], plans.Select(p => p.GetProperty("abc_class").GetString()));
        Assert.Equal(["monthly", "quarterly", "semi_annual"], plans.Select(p => p.GetProperty("cadence").GetString()));
        Assert.All(plans, p => Assert.True(p.GetProperty("freezes_stock").GetBoolean()));
        Assert.All(plans, p => Assert.Equal(TodayText(), p.GetProperty("next_run_on").GetString()));
        Assert.Equal("ABC class A cycle count", plans[0].GetProperty("name").GetString());
        var again = (await second.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(plans.Select(p => p.GetProperty("id").GetString()), again.Select(p => p.GetProperty("id").GetString()));
        Assert.All(again, p => Assert.False(p.GetProperty("freezes_stock").GetBoolean()));
        Assert.Equal(3, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Generate_AfterAPolicyChange_ReschedulesFromTheLastRun()
    {
        var world = await factory.SeedInventoryWorldAsync("Gen");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await ClassifyAsync(stock.ItemA, "A");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var generated = await owner.PostAsJsonAsync(Root + "/generate", new { warehouse_id = stock.Warehouse });
        var planA = (await generated.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString();
        using var run = await owner.PostAsJsonAsync($"{Root}/{planA}/run", new { });
        using var policy = await owner.PutAsJsonAsync(InventoryTestSupport.Root + "/count-policy", new { interval_days_a = 14 });

        using var regenerated = await owner.PostAsJsonAsync(Root + "/generate", new { warehouse_id = stock.Warehouse });

        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        Assert.True(policy.IsSuccessStatusCode, await policy.Content.ReadAsStringAsync());
        var plan = (await regenerated.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(14, plan.GetProperty("interval_days").GetInt32());
        Assert.Equal(After(14), plan.GetProperty("next_run_on").GetString());
    }

    [Fact]
    public async Task Generate_ValidatesTheBody_AndIsManagerOnly()
    {
        var world = await factory.SeedInventoryWorldAsync("Gen");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var actors = await InventoryCountActors.SeedAsync(factory, world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var counter = await factory.CreateBearerClientAsync(actors.CounterEmail);

        using var empty = await owner.PostAsJsonAsync(Root + "/generate", new { });
        using var unknown = await owner.PostAsJsonAsync(Root + "/generate", new { warehouse_id = Guid.NewGuid() });
        using var badZone = await owner.PostAsJsonAsync(Root + "/generate", new { warehouse_id = stock.Warehouse, warehouse_zone_id = Guid.NewGuid() });
        using var badFlag = await owner.PostAsJsonAsync(Root + "/generate", new { warehouse_id = stock.Warehouse, freezes_stock = "maybe" });
        using var nullFlag = await owner.PostAsJsonAsync(Root + "/generate", new { warehouse_id = stock.Warehouse, freezes_stock = (bool?)null });
        using var forbidden = await counter.PostAsJsonAsync(Root + "/generate", new { warehouse_id = stock.Warehouse });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badZone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullFlag.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsSent_AndDeleteRemovesThePlan()
    {
        var world = await factory.SeedInventoryWorldAsync("Upd");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var actors = await InventoryCountActors.SeedAsync(factory, world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var counter = await factory.CreateBearerClientAsync(actors.CounterEmail);
        using var created = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Plan", interval_days = 30, abc_class = "A", freezes_stock = true });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var changed = await owner.PutAsJsonAsync($"{Root}/{id}", new { name = "Renamed", interval_days = 90, is_active = false, abc_class = (string?)null, next_run_on = "2027-02-01", warehouse_id = stock.Warehouse, warehouse_zone_id = (Guid?)null, freezes_stock = false });
        using var untouched = await owner.PutAsJsonAsync($"{Root}/{id}", new { });
        using var byCounter = await counter.PutAsJsonAsync($"{Root}/{id}", new { name = "Mine" });
        using var deletedByCounter = await counter.DeleteAsync($"{Root}/{id}");
        using var deleted = await owner.DeleteAsync($"{Root}/{id}");
        using var gone = await owner.DeleteAsync($"{Root}/{id}");
        using var missing = await owner.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { name = "x" });
        using var list = await owner.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var plan = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Renamed", plan.GetProperty("name").GetString());
        Assert.Equal("quarterly", plan.GetProperty("cadence").GetString());
        Assert.False(plan.GetProperty("is_active").GetBoolean());
        Assert.False(plan.GetProperty("freezes_stock").GetBoolean());
        Assert.Equal(JsonValueKind.Null, plan.GetProperty("abc_class").ValueKind);
        Assert.Equal("2027-02-01", plan.GetProperty("next_run_on").GetString());
        Assert.Equal("Renamed", (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, byCounter.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deletedByCounter.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Update_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Upd");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Plan", interval_days = 30 });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var nullName = await owner.PutAsJsonAsync($"{Root}/{id}", new { name = (string?)null });
        using var nullWarehouse = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = (Guid?)null });
        using var nullInterval = await owner.PutAsJsonAsync($"{Root}/{id}", new { interval_days = (int?)null });
        using var nullFreeze = await owner.PutAsJsonAsync($"{Root}/{id}", new { freezes_stock = (bool?)null });
        using var nullActive = await owner.PutAsJsonAsync($"{Root}/{id}", new { is_active = (bool?)null });
        using var badInterval = await owner.PutAsJsonAsync($"{Root}/{id}", new { interval_days = 3661 });
        using var badClass = await owner.PutAsJsonAsync($"{Root}/{id}", new { abc_class = "Z" });
        using var longName = await owner.PutAsJsonAsync($"{Root}/{id}", new { name = new string('n', 151) });
        using var badWarehouse = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_id = Guid.NewGuid() });
        using var badZone = await owner.PutAsJsonAsync($"{Root}/{id}", new { warehouse_zone_id = Guid.NewGuid() });

        foreach (var response in new[] { nullName, nullWarehouse, nullInterval, nullFreeze, nullActive, badInterval, badClass, longName, badWarehouse, badZone })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }

    [Fact]
    public async Task Run_OpensACountOfTheItemsInScope_AndSchedulesTheNextRun()
    {
        var world = await factory.SeedInventoryWorldAsync("Run");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await ClassifyAsync(stock.ItemA, "A");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "A items", interval_days = 7, abc_class = "A", freezes_stock = true });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var run = await owner.PostAsJsonAsync($"{Root}/{id}/run", new { });
        using var again = await owner.PostAsJsonAsync($"{Root}/{id}/run", new { });
        using var list = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");

        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        var session = (await run.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("cycle_count_abc", session.GetProperty("count_type").GetString());
        Assert.True(session.GetProperty("freezes_stock").GetBoolean());
        Assert.Equal(id, session.GetProperty("cycle_count_plan_id").GetString());
        Assert.Equal(1, session.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var plan = (await list.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(After(7), plan.GetProperty("next_run_on").GetString());
        Assert.NotEqual(JsonValueKind.Null, plan.GetProperty("last_run_at").ValueKind);
    }

    [Fact]
    public async Task Run_RefusesAnInactivePlan_AnEmptyScope_AndAnUnknownPlan()
    {
        var world = await factory.SeedInventoryWorldAsync("Run");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var inactive = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Off", interval_days = 7, is_active = false });
        using var unclassified = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Class B", interval_days = 7, abc_class = "B" });

        using var runInactive = await owner.PostAsJsonAsync($"{Root}/{(await inactive.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()}/run", new { });
        using var runEmpty = await owner.PostAsJsonAsync($"{Root}/{(await unclassified.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()}/run", new { });
        using var runUnknown = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/run", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, runInactive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, runEmpty.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, runUnknown.StatusCode);
    }

    [Fact]
    public async Task RunDue_RunsTheDuePlans_AndSkipsTheOthers()
    {
        var world = await factory.SeedInventoryWorldAsync("Due");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var due = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Due", interval_days = 7 });
        using var later = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Later", interval_days = 7, next_run_on = After(30) });
        using var off = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Off", interval_days = 7, is_active = false });
        using var empty = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Empty", interval_days = 7, abc_class = "C" });

        using var first = await owner.PostAsJsonAsync(Root + "/run-due", new { });
        using var second = await owner.PostAsJsonAsync(Root + "/run-due", new { });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(1, (await first.ReadJsonAsync()).GetProperty("data").GetProperty("opened").GetInt32());
        Assert.Equal(0, (await second.ReadJsonAsync()).GetProperty("data").GetProperty("opened").GetInt32());
        Assert.Equal(HttpStatusCode.Created, later.StatusCode);
        Assert.Equal(HttpStatusCode.Created, off.StatusCode);
        Assert.Equal(HttpStatusCode.Created, due.StatusCode);
        Assert.Equal(HttpStatusCode.Created, empty.StatusCode);
    }

    private static string TodayText() => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string After(int days) => DateTime.UtcNow.AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task ClassifyAsync(Guid item, string abcClass) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.StockItems.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == item);
            row!.Classify(abcClass, DateTime.UtcNow);
            return await ctx.SaveChangesAsync();
        });
}
