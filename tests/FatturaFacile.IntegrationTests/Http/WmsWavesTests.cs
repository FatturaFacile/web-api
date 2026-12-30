// <copyright file="WmsWavesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The WMS waves: planning from a wave rule, release, completion and cancellation with their rules, listing and filtering, validation,
/// access, the isolation between companies and the dashboard counts.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsWavesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Waves = "/api/v1/wms/waves";
    private const string Rules = "/api/v1/wms/wave-rules";

    [Fact]
    public async Task Plan_BuildsAWaveFromTheMostUrgentTasksOfTheRule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WvPlan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var elsewhere = await factory.AddWarehouseAsync(world.Tenant, "Elsewhere");
        var rule = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Morning", min_tasks = 2, max_tasks = 3, reference_prefix = "SO-", min_priority = 20 });
        var first = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-1", 90));
        var second = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-2", 80));
        var third = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-3", 70));
        var cut = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-4", 60));
        var low = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-LOW", 10));
        var otherPrefix = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("XX-1", 99));
        var assigned = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-AS", 95, Status: WmsTaskStatuses.Assigned, AssignedTo: Guid.NewGuid()));
        var started = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-PR", 95, Status: WmsTaskStatuses.InProgress));
        var putaway = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-PA", 95, WmsTaskTypes.Putaway));
        var foreignWarehouse = await factory.AddTaskAsync(world.Tenant, elsewhere, new WmsFloorTask("SO-OW", 95));

        using var planned = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = rule });
        using var shortOfTasks = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = rule });
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("SO-5", 55));
        using var again = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = rule });

        Assert.Equal(HttpStatusCode.Created, planned.StatusCode);
        var wave = await planned.ReportDataAsync();
        var year = DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture);
        Assert.Equal(($"WV-{year}-0001", "planned", 3, rule.ToString(), floor.Warehouse.ToString()), (wave.GetProperty("number").GetString(), wave.GetProperty("status").GetString(), wave.GetProperty("task_count").GetInt32(), wave.GetProperty("wave_rule_id").GetString(), wave.GetProperty("warehouse_id").GetString()));
        Assert.Equal(JsonValueKind.Null, wave.GetProperty("released_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, wave.GetProperty("completed_at").ValueKind);
        Assert.Equal(floor.Warehouse.ToString(), wave.GetProperty("warehouse").GetProperty("id").GetString());
        var waveId = Guid.Parse(wave.GetProperty("id").GetString()!);
        Assert.Equal([waveId, waveId, waveId], [await factory.WaveOfTaskAsync(first), await factory.WaveOfTaskAsync(second), await factory.WaveOfTaskAsync(third)]);
        foreach (var untouched in new[] { low, otherPrefix, assigned, started, putaway, foreignWarehouse })
        {
            Assert.Null(await factory.WaveOfTaskAsync(untouched));
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortOfTasks.StatusCode);
        (await shortOfTasks.ReadJsonAsync()).AssertErrors("wave_rule_id");
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        var next = await again.ReportDataAsync();
        Assert.Equal(($"WV-{year}-0002", 2), (next.GetProperty("number").GetString(), next.GetProperty("task_count").GetInt32()));

        // The task over the limit of the first wave waits for the second one
        Assert.Equal(Guid.Parse(next.GetProperty("id").GetString()!), await factory.WaveOfTaskAsync(cut));
    }

    [Fact]
    public async Task Plan_KeepsTheTasksDueWithinTheHorizon_AndRefusesAnInactiveRule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WvHorizon");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var rule = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Soon", due_within_hours = 2 });
        var closed = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Closed", is_active = false });
        var soon = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("DUE-1", 50, DueAt: DateTime.UtcNow.AddHours(1)));
        var open = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("DUE-2", 40));
        var later = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("DUE-3", 30, DueAt: DateTime.UtcNow.AddHours(5)));

        using var planned = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = rule });
        using var inactive = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = closed });

        Assert.Equal(HttpStatusCode.Created, planned.StatusCode);
        Assert.Equal(2, (await planned.ReportDataAsync()).GetProperty("task_count").GetInt32());
        Assert.NotNull(await factory.WaveOfTaskAsync(soon));
        Assert.NotNull(await factory.WaveOfTaskAsync(open));
        Assert.Null(await factory.WaveOfTaskAsync(later));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        (await inactive.ReadJsonAsync()).AssertErrors("wave_rule_id");
    }

    [Fact]
    public async Task Plan_RefusesMissingInvalidAndForeignRules()
    {
        var world = await factory.SeedInvoicingWorldAsync("WvInvalid");
        var other = await factory.SeedInvoicingWorldAsync("WvInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var foreignRule = await CreateRuleAsync(foreignClient, new { warehouse_id = foreignWarehouse, name = "Theirs" });

        using var empty = await client.PostAsJsonAsync(Waves + "/plan", new { });
        using var typed = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = 5 });
        using var unknown = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = Guid.NewGuid() });
        using var foreign = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = foreignRule });

        foreach (var response in new[] { empty, typed, unknown, foreign })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            (await response.ReadJsonAsync()).AssertErrors("wave_rule_id");
        }
    }

    [Fact]
    public async Task Release_Complete_AndCancel_FollowTheLifeOfAWave()
    {
        var world = await factory.SeedInvoicingWorldAsync("WvLife");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var rule = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Life" });
        var firstTask = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("LIFE-1"));
        var secondTask = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("LIFE-2"));
        var wave = await PlanAsync(client, rule);

        using var completePlanned = await client.PostAsync($"{Waves}/{wave}/complete", null);
        using var release = await client.PostAsync($"{Waves}/{wave}/release", null);
        using var releaseAgain = await client.PostAsync($"{Waves}/{wave}/release", null);
        using var completeOpen = await client.PostAsync($"{Waves}/{wave}/complete", null);
        await factory.SetTaskStatusAsync(firstTask, WmsTaskStatuses.Completed);
        await factory.SetTaskStatusAsync(secondTask, WmsTaskStatuses.Skipped);
        using var complete = await client.PostAsync($"{Waves}/{wave}/complete", null);
        using var completeAgain = await client.PostAsync($"{Waves}/{wave}/complete", null);
        using var cancelCompleted = await client.PostAsync($"{Waves}/{wave}/cancel", null);
        using var releaseCompleted = await client.PostAsync($"{Waves}/{wave}/release", null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, completePlanned.StatusCode);
        (await completePlanned.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.OK, release.StatusCode);
        var released = await release.ReportDataAsync();
        Assert.Equal("released", released.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, released.GetProperty("released_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, releaseAgain.StatusCode);
        (await releaseAgain.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, completeOpen.StatusCode);
        (await completeOpen.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
        var done = await complete.ReportDataAsync();
        Assert.Equal("completed", done.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, done.GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, completeAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelCompleted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, releaseCompleted.StatusCode);
    }

    [Fact]
    public async Task Cancel_FreesTheTasks_UnlessWorkAlreadyStarted()
    {
        var world = await factory.SeedInvoicingWorldAsync("WvCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var rule = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Cancel" });
        var plannedTask = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("CAN-1"));
        var plannedWave = await PlanAsync(client, rule);
        var releasedTask = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("CAN-2"));
        var releasedWave = await PlanAsync(client, rule);
        using var release = await client.PostAsync($"{Waves}/{releasedWave}/release", null);
        var startedTask = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("CAN-3"));
        var startedWave = await PlanAsync(client, rule);
        await factory.SetTaskStatusAsync(startedTask, WmsTaskStatuses.InProgress);

        using var cancelPlanned = await client.PostAsync($"{Waves}/{plannedWave}/cancel", null);
        using var cancelReleased = await client.PostAsync($"{Waves}/{releasedWave}/cancel", null);
        using var cancelStarted = await client.PostAsync($"{Waves}/{startedWave}/cancel", null);
        using var cancelAgain = await client.PostAsync($"{Waves}/{plannedWave}/cancel", null);
        using var releaseCancelled = await client.PostAsync($"{Waves}/{plannedWave}/release", null);

        Assert.Equal(HttpStatusCode.OK, release.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelPlanned.StatusCode);
        Assert.Equal("cancelled", (await cancelPlanned.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, cancelReleased.StatusCode);
        Assert.Null(await factory.WaveOfTaskAsync(plannedTask));
        Assert.Null(await factory.WaveOfTaskAsync(releasedTask));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelStarted.StatusCode);
        (await cancelStarted.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(startedWave, await factory.WaveOfTaskAsync(startedTask));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, releaseCancelled.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersAndShowsTheWaves_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WvIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var otherFloor = await factory.AddWarehouseAsync(world.Tenant, "Other");
        var rule = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Index" });
        var otherRule = await CreateRuleAsync(client, new { warehouse_id = otherFloor, name = "Other index" });
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("IDX-1"));
        var first = await PlanAsync(client, rule);
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("IDX-2"));
        var second = await PlanAsync(client, rule);
        _ = await factory.AddTaskAsync(world.Tenant, otherFloor, new WmsFloorTask("IDX-3"));
        var third = await PlanAsync(client, otherRule);
        using var release = await client.PostAsync($"{Waves}/{second}/release", null);
        Assert.Equal(HttpStatusCode.OK, release.StatusCode);

        var all = await IdsAsync(client, string.Empty);
        var byWarehouse = await IdsAsync(client, $"?warehouse_id={otherFloor}");
        var byStatus = await IdsAsync(client, "?status=released");
        var none = await IdsAsync(client, "?status=cancelled");
        var sorted = await IdsAsync(client, "?sort_by=number&sort_dir=asc");
        using var shown = await client.GetAtAsync($"{Waves}/{first}");
        using var missing = await client.GetAtAsync($"{Waves}/{Guid.NewGuid()}");
        using var badWarehouse = await client.GetAtAsync($"{Waves}?warehouse_id=nope");
        using var badStatus = await client.GetAtAsync($"{Waves}?status=done");

        Assert.Equal(3, all.Length);
        Assert.Equal(third, all[0]);
        Assert.Equal([third], byWarehouse);
        Assert.Equal([second], byStatus);
        Assert.Empty(none);
        Assert.Equal([first, second, third], sorted);
        Assert.Equal(("planned", "FLOOR"), ((await shown.ReportDataAsync()).GetProperty("status").GetString(), (await IndexWarehouseCodeAsync(client, first))[..5]));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badWarehouse.StatusCode);
        (await badWarehouse.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        (await badStatus.ReadJsonAsync()).AssertErrors("status");
    }

    [Fact]
    public async Task Waves_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WvAccess");
        var other = await factory.SeedInvoicingWorldAsync("WvAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WvDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var rule = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Access" });
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("ACC-1"));
        var wave = await PlanAsync(client, rule);

        using var crossShow = await foreign.GetAtAsync($"{Waves}/{wave}");
        using var crossRelease = await foreign.PostAsync($"{Waves}/{wave}/release", null);
        using var crossComplete = await foreign.PostAsync($"{Waves}/{wave}/complete", null);
        using var crossCancel = await foreign.PostAsync($"{Waves}/{wave}/cancel", null);
        using var crossList = await foreign.GetAtAsync(Waves);
        using var deniedList = await denied.GetAtAsync(Waves);
        using var readerList = await reader.GetAtAsync(Waves);
        using var readerShow = await reader.GetAtAsync($"{Waves}/{wave}");
        using var readerPlan = await reader.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = rule });
        using var readerRelease = await reader.PostAsync($"{Waves}/{wave}/release", null);
        using var anonymousList = await anonymous.GetAtAsync(Waves);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossRelease.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossComplete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossCancel.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPlan.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRelease.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    [Fact]
    public async Task TheDashboard_CountsTheOpenWavesAndTheOpenTasks()
    {
        var world = await factory.SeedInvoicingWorldAsync("WvDashboard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var rule = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Dashboard" });
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("DB-1"));
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("DB-2", Status: WmsTaskStatuses.InProgress));
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("DB-3", Type: WmsTaskTypes.Putaway, Status: WmsTaskStatuses.Assigned, AssignedTo: Guid.NewGuid()));
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("DB-4", Status: WmsTaskStatuses.Completed));
        _ = await PlanAsync(client, rule);
        _ = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("DB-5"));
        var cancelled = await PlanAsync(client, rule);
        using var cancel = await client.PostAsync($"{Waves}/{cancelled}/cancel", null);

        using var dashboard = await client.GetAtAsync($"/api/v1/wms/dashboard?warehouse_id={floor.Warehouse}");
        using var overview = await client.GetAtAsync($"/api/v1/wms/enterprise/overview?warehouse_id={floor.Warehouse}");
        using var company = await client.GetAtAsync("/api/v1/wms/dashboard");

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        var data = await dashboard.ReportDataAsync();
        var byStatus = data.GetProperty("open_tasks").GetProperty("by_status");
        Assert.Equal((1, 2, 1, 1, 4), (data.GetProperty("open_waves").GetInt32(), byStatus.GetProperty("open").GetInt32(), byStatus.GetProperty("assigned").GetInt32(), byStatus.GetProperty("in_progress").GetInt32(), data.GetProperty("open_tasks").GetProperty("total").GetInt32()));
        Assert.Equal((3, 1), (data.GetProperty("open_tasks").GetProperty("by_type").GetProperty("pick").GetInt32(), data.GetProperty("open_tasks").GetProperty("by_type").GetProperty("putaway").GetInt32()));
        var summary = await overview.ReportDataAsync();
        Assert.Equal((3, 1), (summary.GetProperty("open_tasks").GetProperty("pick").GetInt32(), summary.GetProperty("open_tasks").GetProperty("putaway").GetInt32()));
        Assert.Equal(1, (await company.ReportDataAsync()).GetProperty("open_waves").GetInt32());
    }

    private static async Task<Guid> CreateRuleAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Rules, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<Guid> PlanAsync(HttpClient client, Guid rule)
    {
        using var response = await client.PostAsJsonAsync(Waves + "/plan", new { wave_rule_id = rule });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<Guid[]> IdsAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Waves + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(d => Guid.Parse(d.GetProperty("id").GetString()!))];
    }

    private static async Task<string> IndexWarehouseCodeAsync(HttpClient client, Guid wave)
    {
        using var response = await client.GetAtAsync($"{Waves}/{wave}");
        return (await response.ReportDataAsync()).GetProperty("warehouse").GetProperty("code").GetString()!;
    }
}
