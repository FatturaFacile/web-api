// <copyright file="ProjectProfitabilityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Profitability and earned value of projects over HTTP: snapshots, ledger, manual estimates, S-curve and overhead.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectProfitabilityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";

    /// <summary>The snapshot spreads the budget over the work packages and reads the cost from the ledger.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Compute_SpreadsTheBudget_AndKeepsOneSnapshotPerDay()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjFinSnapshot");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "F-1");
        var scene = await SceneAsync(client, project);
        var evm = $"{Projects}/{project}/evm";

        using var denied = await member.PostAtAsync($"{evm}/compute");
        using var missing = await client.PostAtAsync($"{Projects}/{Guid.NewGuid()}/evm/compute");
        using var future = await client.PostAsJsonAsync($"{evm}/compute", new { as_of = "2999-01-01" });
        using var malformed = await client.PostAsJsonAsync($"{evm}/compute", new { as_of = "someday" });
        using var computed = await client.PostAsJsonAsync($"{evm}/compute", new { as_of = "2026-01-10" });
        using var again = await client.PostAsJsonAsync($"{evm}/compute", new { as_of = "2026-01-10" });
        using var listed = await client.GetAtAsync($"{evm}/snapshots");
        using var unknownList = await client.GetAtAsync($"{Projects}/{Guid.NewGuid()}/evm/snapshots");

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        var snapshot = await DataAsync(computed);
        Assert.Equal("500.0000", Text(snapshot, "budget_at_completion_bac"));
        Assert.Equal("218.7500", Text(snapshot, "earned_value_ev"));
        Assert.Equal("135.2740", Text(snapshot, "planned_value_pv"));
        Assert.Equal("190.0000", Text(snapshot, "actual_cost_ac"));
        Assert.Equal("1.1513", Text(snapshot, "cost_performance_index_cpi"));
        Assert.Equal("green", Text(snapshot, "cpi_light"));
        Assert.Equal("38.00", Text(snapshot, "budget_absorption_percent"));
        Assert.Equal("manual", Text(snapshot, "snapshot_trigger"));
        Assert.Equal(JsonValueKind.Object, snapshot.GetProperty("reconciliation").ValueKind);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        var rows = await DataAsync(listed);
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);

        using var breakdown = await client.GetAtAsync($"{evm}/wbs-breakdown");
        var tree = await DataAsync(breakdown);
        Assert.Equal("2026-01-10", Text(tree, "snapshot_date"));
        Assert.True(tree.GetProperty("project").GetProperty("has_snapshot").GetBoolean());
        var root = tree.GetProperty("nodes")[0];
        Assert.Equal(scene.Parent, Text(root, "wbs_node_id"));
        Assert.Equal("500.00", Text(root, "bac"));
        Assert.Equal(2, root.GetProperty("children").GetArrayLength());
        var first = root.GetProperty("children")[0];
        Assert.Equal("125.00", Text(first, "bac"));
        Assert.Equal("100.00", Text(first, "actual"));
        Assert.Equal("1.2500", Text(first, "cpi"));
        using var unknownTree = await client.GetAtAsync($"{Projects}/{Guid.NewGuid()}/evm/wbs-breakdown");
        Assert.Equal(HttpStatusCode.NotFound, unknownTree.StatusCode);

        using var ledger = await client.GetAtAsync($"{evm}/ledger");
        var lines = await DataAsync(ledger);
        Assert.Equal(3, lines.GetArrayLength());
        Assert.Equal(2, lines.EnumerateArray().Count(l => Is(l, "source_type", "WarehouseMaterialIssue")));
        using var unknownLedger = await client.GetAtAsync($"{Projects}/{Guid.NewGuid()}/evm/ledger");
        Assert.Equal(HttpStatusCode.NotFound, unknownLedger.StatusCode);

        using var waterfall = await client.GetAtAsync($"{evm}/waterfall");
        var bridge = await DataAsync(waterfall);
        Assert.Equal("190.00", Text(bridge, "total_cost"));
        Assert.Equal("-190.00", Text(bridge, "gross_margin_amount"));
        Assert.Equal(JsonValueKind.Null, bridge.GetProperty("gross_margin_percent").ValueKind);
        Assert.Equal("revenue", Text(bridge.GetProperty("steps")[0], "key"));
        Assert.Equal("gross_margin", Text(bridge.GetProperty("steps")[bridge.GetProperty("steps").GetArrayLength() - 1], "key"));
        Assert.Equal("500.00", Text(bridge.GetProperty("variance_bridge"), "budget_at_completion"));
        using var unknownBridge = await client.GetAtAsync($"{Projects}/{Guid.NewGuid()}/evm/waterfall");
        Assert.Equal(HttpStatusCode.NotFound, unknownBridge.StatusCode);
    }

    /// <summary>A project that was never computed has empty dashboards.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dashboards_OfAnUncomputedProject_AreEmpty()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjFinEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await ProjectAsync(client, world, "F-2");

        using var breakdown = await client.GetAtAsync($"{Projects}/{project}/evm/wbs-breakdown");
        using var waterfall = await client.GetAtAsync($"{Projects}/{project}/evm/waterfall");
        using var scurve = await client.GetAtAsync($"{Projects}/evm/scurve?project_ids[]={project}");
        using var snapshots = await client.GetAtAsync($"{Projects}/{project}/evm/snapshots");

        var tree = await DataAsync(breakdown);
        Assert.False(tree.GetProperty("project").GetProperty("has_snapshot").GetBoolean());
        Assert.Equal(JsonValueKind.Null, tree.GetProperty("snapshot_date").ValueKind);
        Assert.Equal("0.00", Text(await DataAsync(waterfall), "recognized_revenue"));
        var curve = await DataAsync(scurve);
        Assert.Equal(0, curve.GetProperty("points").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, curve.GetProperty("currency").ValueKind);
        Assert.Equal(0, (await DataAsync(snapshots)).GetArrayLength());
    }

    /// <summary>A manual estimate replaces the formula and is cleared with a null.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ManualEtc_ReplacesTheFormula_AndIsCleared()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjFinEtc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "F-3");
        var scene = await SceneAsync(client, project);
        var path = $"{Projects}/{project}/evm/etc";

        using var denied = await member.PutAsJsonAsync(path, new { estimate_to_complete = 10 });
        using var missing = await client.PutAsJsonAsync($"{Projects}/{Guid.NewGuid()}/evm/etc", new { estimate_to_complete = 10 });
        using var absent = await client.PutAsJsonAsync(path, new { reason = "x" });
        using var negative = await client.PutAsJsonAsync(path, new { estimate_to_complete = -1 });
        using var textual = await client.PutAsJsonAsync(path, new { estimate_to_complete = "lots" });
        using var stranger = await client.PutAsJsonAsync(path, new { estimate_to_complete = 5, wbs_node_id = Guid.NewGuid() });
        using var set = await client.PutAsJsonAsync(path, new { estimate_to_complete = 1000, reason = "Vendor quote" });
        using var node = await client.PutAsJsonAsync(path, new { estimate_to_complete = 20, wbs_node_id = scene.First });
        using var cleared = await client.PutAsJsonAsync(path, new { estimate_to_complete = (decimal?)null });
        using var nodeCleared = await client.PutAsJsonAsync(path, new { estimate_to_complete = (decimal?)null, wbs_node_id = scene.First });
        using var tree = await client.GetAtAsync($"{Projects}/{project}/evm/wbs-breakdown");

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, absent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, textual.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        var forced = await DataAsync(set);
        Assert.Equal("1000.0000", Text(forced, "manual_etc_override"));
        Assert.Equal("1000.0000", Text(forced, "estimate_to_complete_etc"));
        Assert.Equal("1190.0000", Text(forced, "estimate_at_completion_eac"));
        Assert.Equal("manual_etc", Text(forced, "snapshot_trigger"));
        Assert.Equal(HttpStatusCode.OK, node.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await DataAsync(cleared)).GetProperty("manual_etc_override").ValueKind);
        Assert.Equal(HttpStatusCode.OK, nodeCleared.StatusCode);
        Assert.True((await DataAsync(tree)).GetProperty("project").GetProperty("has_snapshot").GetBoolean());
    }

    /// <summary>A node that overspends opens an alert once, and an open purchase order is a commitment of the ledger.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Overspend_OpensOneAlert_AndOrdersAreCommitted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjFinAlert");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await ProjectAsync(client, world, "F-4");
        _ = await client.CreateAsync($"{Projects}/{project}/budget", new { total_revenue_budget = 1000, labour_budget = 400, expense_budget = 100, lines = new[] { new { cost_category = "labour", description = "Dev", planned_quantity = 4, planned_unit_cost = 100 } } });
        using var approved = await client.PostAtAsync($"{Projects}/{project}/budget/approve");
        _ = await client.CreateAsync($"{Projects}/{project}/tasks", new { task_number = "T-1", title = "Work", name = "Work", planned_start_date = "2026-01-01", planned_end_date = "2026-12-31", estimated_hours = 10 });
        using var spent = await client.PostAsJsonAsync($"{Projects}/{project}/costs", new { cost_category = "material", cost_source_type = "manual", cost_source_id = Guid.NewGuid(), quantity = 1, unit_cost = 450, incurred_date = "2026-01-10" });
        await SeedOrderAsync(world, project, "PO-FIN-1", PurchaseOrderStatus.Approved, received: 3m);
        await SeedOrderAsync(world, project, "PO-FIN-2", PurchaseOrderStatus.Draft, received: 0m);

        using var first = await client.PostAsJsonAsync($"{Projects}/{project}/evm/compute", new { as_of = "2026-06-30" });
        using var second = await client.PostAsJsonAsync($"{Projects}/{project}/evm/compute", new { as_of = "2026-06-30" });
        using var ledger = await client.GetAtAsync($"{Projects}/{project}/evm/ledger?per_page=50");
        var alerts = await factory.InGlobalScopeAsync(db => db.Set<PrjEvmAlertState>().IgnoreQueryFilters().Where(a => a.ProjectId == project && a.IsOpen && a.NodeKey == "project").Select(a => a.Metric).OrderBy(m => m).ToListAsync());

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.Created, spent.StatusCode);
        var snapshot = await DataAsync(first);
        Assert.Equal("450.0000", Text(snapshot, "actual_cost_ac"));
        Assert.Equal("14.0000", Text(snapshot, "committed_cost"));
        Assert.Equal("90.00", Text(snapshot, "budget_absorption_percent"));
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(["absorption", "cpi", "spi"], alerts);
        var lines = await DataAsync(ledger);
        Assert.Equal(["PurchaseCommitment", "PurchaseCommitment", "WarehouseMaterialIssue"], lines.EnumerateArray().Select(l => Text(l, "source_type")).Order(StringComparer.Ordinal));
        var committed = lines.EnumerateArray().Single(l => Is(l, "source_document_reference", "PO-FIN-1"));
        Assert.Equal("14.0000", Text(committed, "committed_amount"));
        var draft = lines.EnumerateArray().Single(l => Is(l, "source_document_reference", "PO-FIN-2"));
        Assert.Equal("0.0000", Text(draft, "committed_amount"));
    }

    /// <summary>The open purchase orders of a project are its commitments in the profitability report, the forecast and the closure warnings.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OpenOrders_AreTheCommitmentsOfTheReportsAndWarnAtClosure()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjFinCommit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await ProjectAsync(client, world, "F-COM");
        await SeedOrderAsync(world, project, "PO-COM-1", PurchaseOrderStatus.Approved, received: 3m);
        await SeedOrderAsync(world, project, "PO-COM-2", PurchaseOrderStatus.Draft, received: 0m);

        using var profitability = await client.GetAtAsync($"{Projects}/{project}/profitability");
        using var forecast = await client.GetAtAsync($"{Projects}/{project}/forecast");
        using var checks = await client.GetAtAsync($"{Projects}/{project}/closure-checks");

        Assert.Equal(14m, (await DataAsync(profitability)).GetProperty("cost").GetProperty("committed").GetDecimal());
        Assert.Equal(14m, (await DataAsync(forecast)).GetProperty("outflows").GetProperty("open_commitments").GetDecimal());
        Assert.Contains("open_commitments", (await DataAsync(checks)).GetProperty("warnings").EnumerateArray().Select(b => Text(b, "code")));
    }

    /// <summary>The portfolio S-curve adds up the latest snapshot of each project at the end of every period.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Scurve_AddsUpTheSnapshotsOfThePortfolio()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjFinCurve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await ProjectAsync(client, world, "F-5");
        _ = await SceneAsync(client, project);
        using var january = await client.PostAsJsonAsync($"{Projects}/{project}/evm/compute", new { as_of = "2026-01-10" });
        using var february = await client.PostAsJsonAsync($"{Projects}/{project}/evm/compute", new { as_of = "2026-02-20" });
        var path = $"{Projects}/evm/scurve";

        using var monthly = await client.GetAtAsync($"{path}?project_ids[]={project}");
        using var weekly = await client.GetAtAsync($"{path}?project_ids={project}&granularity=week&from=2026-01-05&to=2026-01-25");
        using var daily = await client.GetAtAsync($"{path}?granularity=day&from=2026-01-10&to=2026-01-12");
        using var badGranularity = await client.GetAtAsync($"{path}?granularity=year");
        using var badProject = await client.GetAtAsync($"{path}?project_ids[]=nobody");
        using var strangerProject = await client.GetAtAsync($"{path}?project_ids[]={Guid.NewGuid()}");
        using var backwards = await client.GetAtAsync($"{path}?from=2026-02-01&to=2026-01-01");
        using var badDate = await client.GetAtAsync($"{path}?from=soon");

        Assert.Equal(HttpStatusCode.OK, january.StatusCode);
        Assert.Equal(HttpStatusCode.OK, february.StatusCode);
        var curve = await DataAsync(monthly);
        Assert.Equal("month", Text(curve, "granularity"));
        Assert.Equal("500.00", Text(curve, "budget_at_completion"));
        var points = curve.GetProperty("points");
        Assert.Equal(["2026-01-31", "2026-02-20"], points.EnumerateArray().Select(p => Text(p, "date")));
        Assert.Equal("190.00", Text(points[0], "ac"));
        Assert.Equal(2, curve.GetProperty("forecast").GetArrayLength());
        Assert.Equal("2026-12-31", Text(curve.GetProperty("forecast")[1], "date"));
        var weeks = (await DataAsync(weekly)).GetProperty("points");
        Assert.Equal(["2026-01-11", "2026-01-18", "2026-01-25"], weeks.EnumerateArray().Select(p => Text(p, "date")));
        Assert.Equal(["2026-01-10", "2026-01-11", "2026-01-12"], (await DataAsync(daily)).GetProperty("points").EnumerateArray().Select(p => Text(p, "date")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badGranularity.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badProject.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strangerProject.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
    }

    /// <summary>An overhead pool is split among the projects by the driver, to the last cent, and a run is replaced when repeated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Overhead_IsSplitByTheDriver_AndReplacedOnRepeat()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjFinOverhead");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var small = await ProjectAsync(client, world, "O-1");
        var large = await ProjectAsync(client, world, "O-2");
        foreach (var (project, cost) in new[] { (small, 100m), (large, 200m) })
        {
            using var booked = await client.PostAsJsonAsync($"{Projects}/{project}/costs", new { cost_category = "supplier", cost_source_type = "manual", cost_source_id = Guid.NewGuid(), quantity = 1, unit_cost = cost, incurred_date = "2026-01-10" });
            Assert.Equal(HttpStatusCode.Created, booked.StatusCode);
        }

        var center = (await client.CreateAsync("/api/v1/controlling/cost-centers", new { code = "OH", name = "General costs", center_type = "commercial" })).Id();
        var path = $"{Projects}/evm/overhead-allocations";
        var ids = new[] { small, large };
        var body = new { run_key = "2026-Q1", cost_center_id = center, pool_amount = 100, period_start = "2026-01-01", period_end = "2026-03-31", driver = "direct_cost", project_ids = ids };

        using var denied = await member.PostAsJsonAsync(path, body);
        using var invalid = await client.PostAsJsonAsync(path, new { run_key = "bad key!", cost_center_id = Guid.NewGuid(), pool_amount = 0, period_start = "2026-02-01", period_end = "2026-01-01", driver = "magic", project_ids = new[] { "nobody", Guid.NewGuid().ToString() } });
        using var noWeights = await client.PostAsJsonAsync(path, new { run_key = "W", cost_center_id = center, pool_amount = 10, period_start = "2026-01-01", period_end = "2026-01-31", driver = "custom_weights" });
        using var emptyDraft = await client.PostAsJsonAsync(path, new { run_key = "D", cost_center_id = center, pool_amount = 10, period_start = "2026-01-01", period_end = "2026-01-31", driver = "direct_cost" });
        using var noHours = await client.PostAsJsonAsync(path, new { run_key = "H", cost_center_id = center, pool_amount = 10, period_start = "2026-01-01", period_end = "2026-01-31", driver = "labor_hours", project_ids = ids });
        using var allocated = await client.PostAsJsonAsync(path, body);
        using var ledger = await client.GetAtAsync($"{Projects}/{small}/evm/ledger");
        using var heavier = await client.PostAsJsonAsync(path, new { run_key = "2026-Q1", cost_center_id = center, pool_amount = 99.99, period_start = "2026-01-01", period_end = "2026-03-31", driver = "custom_weights", weights = new Dictionary<string, decimal> { [small.ToString()] = 1, [large.ToString()] = 1, [Guid.NewGuid().ToString()] = 7 }, project_ids = ids });
        using var onlyOne = await client.PostAsJsonAsync(path, new { run_key = "2026-Q1", cost_center_id = center, pool_amount = 50, period_start = "2026-01-01", period_end = "2026-03-31", driver = "custom_weights", weights = new Dictionary<string, decimal> { [large.ToString()] = 3 }, project_ids = ids });
        using var smallLedger = await client.GetAtAsync($"{Projects}/{small}/evm/ledger");
        using var largeSnapshots = await client.GetAtAsync($"{Projects}/{large}/evm/snapshots");

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWeights.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyDraft.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noHours.StatusCode);
        var run = await DataAsync(allocated);
        Assert.Equal("100.0000", Text(run, "pool_amount"));
        Assert.Equal("100.0000", Text(run, "allocated_amount"));
        var shares = run.GetProperty("allocations");
        Assert.Equal(["33.3333", "66.6667"], shares.EnumerateArray().Select(a => Text(a, "amount")));
        Assert.Equal(["33.33", "66.67"], shares.EnumerateArray().Select(a => Text(a, "share_percent")));
        var own = (await DataAsync(ledger)).EnumerateArray().Single(l => Is(l, "source_type", "OverheadAllocation"));
        Assert.Equal("2026-Q1", Text(own, "source_document_reference"));
        Assert.Equal("33.3333", Text(own, "base_currency_actual_amount"));
        Assert.Equal(center, Text(own, "cost_center_id"));
        var split = (await DataAsync(heavier)).GetProperty("allocations");
        Assert.Equal(["49.9950", "49.9950"], split.EnumerateArray().Select(a => Text(a, "amount")));
        Assert.Equal(HttpStatusCode.OK, onlyOne.StatusCode);
        Assert.DoesNotContain((await DataAsync(smallLedger)).EnumerateArray(), l => Is(l, "source_type", "OverheadAllocation"));
        Assert.True((await DataAsync(largeSnapshots)).GetArrayLength() >= 1);
    }

    private static bool Is(JsonElement element, string name, string expected) => string.Equals(Text(element, name), expected, StringComparison.Ordinal);

    private static string Text(JsonElement element, string name) => element.GetProperty(name).GetString() ?? string.Empty;

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, response.StatusCode.ToString());
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<Guid> ProjectAsync(HttpClient client, PurchasesWorld world, string number) => Guid.Parse((await client.CreateAsync(Projects, new
    {
        contact_id = world.Supplier,
        project_number = number,
        name = "Project " + number,
        project_type = "consulting",
        billing_method = "time_and_materials",
        contract_value = 1000,
        planned_start_date = "2026-01-01",
        planned_end_date = "2026-12-31",
        project_manager_user_id = world.Owner,
    })).Id());

    private static async Task<Scene> SceneAsync(HttpClient client, Guid project)
    {
        _ = await client.CreateAsync($"{Projects}/{project}/budget", new { total_revenue_budget = 1000, labour_budget = 400, expense_budget = 100, lines = new[] { new { cost_category = "labour", description = "Dev", planned_quantity = 4, planned_unit_cost = 100 } } });
        using var approved = await client.PostAtAsync($"{Projects}/{project}/budget/approve");
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        var tasks = $"{Projects}/{project}/tasks";
        var parent = (await client.CreateAsync(tasks, new { task_number = "1", title = "Phase", name = "Phase", planned_start_date = "2026-01-01", planned_end_date = "2026-12-31" })).Id();
        var first = (await client.CreateAsync(tasks, new { task_number = "1.1", title = "Short", name = "Short", parent_task_id = parent, planned_start_date = "2026-01-01", planned_end_date = "2026-01-10", estimated_hours = 10, sort_order = 1 })).Id();
        var second = (await client.CreateAsync(tasks, new { task_number = "1.2", title = "Long", name = "Long", parent_task_id = parent, planned_start_date = "2026-01-01", planned_end_date = "2026-12-31", estimated_hours = 30, sort_order = 2 })).Id();
        using var done = await client.PutAsJsonAsync($"{Projects}/tasks/{first}", new { progress_percentage = 100 });
        using var half = await client.PutAsJsonAsync($"{Projects}/tasks/{second}", new { progress_percentage = 25 });
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        Assert.Equal(HttpStatusCode.OK, half.StatusCode);
        foreach (var (task, cost) in new[] { (first, 100), (second, 50) })
        {
            using var booked = await client.PostAsJsonAsync($"{Projects}/{project}/costs", new { cost_category = "material", cost_source_type = "manual", cost_source_id = Guid.NewGuid(), quantity = 1, unit_cost = cost, incurred_date = "2026-01-10", task_id = task });
            Assert.Equal(HttpStatusCode.Created, booked.StatusCode);
        }

        using var loose = await client.PostAsJsonAsync($"{Projects}/{project}/costs", new { cost_category = "supplier", cost_source_type = "manual", cost_source_id = Guid.NewGuid(), quantity = 1, unit_cost = 40, incurred_date = "2026-01-10" });
        Assert.Equal(HttpStatusCode.Created, loose.StatusCode);
        return new Scene(parent, first, second);
    }

    private async Task SeedOrderAsync(PurchasesWorld world, Guid project, string number, string status, decimal received)
    {
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            var order = new PurchaseOrder(world.Supplier, number, new DateOnly(2026, 1, 5), "EUR");
            order.AssignTenant(world.Tenant);
            order.SetDimensions(null, null, null, project);
            if (string.Equals(status, PurchaseOrderStatus.Approved, StringComparison.Ordinal))
            {
                order.AwaitApproval();
                order.Approve(DateTime.UtcNow, world.Owner);
            }

            _ = db.Set<PurchaseOrder>().Add(order);
            var line = new PurchaseOrderItem(order.Id, "Part", 10m, 2m, 0m);
            line.AssignTenant(world.Tenant);
            if (received > 0m)
            {
                line.Receive(received);
            }

            _ = db.Set<PurchaseOrderItem>().Add(line);
            return await db.SaveChangesAsync();
        });
    }

    private sealed record Scene(string Parent, string First, string Second);
}
