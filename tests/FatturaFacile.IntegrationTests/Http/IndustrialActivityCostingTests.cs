// <copyright file="IndustrialActivityCostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The activity pools, activity based costing, driver sync, cost reports and inventory valuation.</summary>
/// <param name="factory">The API host.</param>
public sealed class IndustrialActivityCostingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/industrial-accounting";
    private const string Pools = Root + "/abc/pools";
    private const string Compute = Root + "/abc/calculations/compute";
    private const string Sync = Root + "/driver-matrix/sync";
    private const string Wip = Root + "/wip-valuations";

    [Fact]
    public async Task Pools_AreSavedSyncedAndDeleted()
    {
        await using var scene = await Scene.OpenAsync(factory, "IndustrialPools");
        var driver = (await scene.Client.CreateAsync(Root + "/drivers", new { code = "PICK", name = "Picks", unit_of_measure = "pick", source_module = "WMS_MOD051" })).Id();

        var pool = await scene.Client.CreateAsync(Pools, new { code = "A", name = "Picking", activity_type = "PalletPicking", driver_id = driver, total_activity_cost = 100, total_driver_volume = 4 });
        using var invalid = await scene.Client.PostAsJsonAsync(Pools, new { total_activity_cost = -1 });
        using var taken = await scene.Client.PostAsJsonAsync(Pools, new { code = "A", name = "Again", activity_type = "Custom" });
        using var noCenter = await scene.Client.PostAsJsonAsync(Pools, new { code = "B", name = "B", activity_type = "Custom", cost_center_id = Guid.NewGuid() });
        using var noDriver = await scene.Client.PostAsJsonAsync(Pools, new { code = "B", name = "B", activity_type = "Custom", driver_id = Guid.NewGuid() });
        using var forbidden = await scene.Reader.PostAsJsonAsync(Pools, new { code = "B", name = "B", activity_type = "Custom" });
        using var updated = await scene.Client.PutAsJsonAsync($"{Pools}/{pool.Id()}", new { total_driver_volume = 8 });
        using var missing = await scene.Client.PutAsJsonAsync($"{Pools}/{Guid.NewGuid()}", new { name = "None" });
        using var nothing = await scene.Client.PostAsJsonAsync(Sync, new { period_year = 2026, period_month = 3 });
        using var badSync = await scene.Client.PostAsJsonAsync(Sync, new { });
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var movement = new StockMovement(null, StockMovement.Out, 1m);
            movement.AssignTenant(scene.World.Tenant);
            movement.Execute(null, null, null, new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc));
            _ = context.Add(movement);
            return await context.SaveChangesAsync();
        });
        using var synced = await scene.Client.PostAsJsonAsync(Sync, new { period_year = 2026, period_month = 3 });
        using var listed = await scene.Reader.GetAtAsync(Pools);
        using var deleted = await scene.Client.DeleteAtAsync($"{Pools}/{pool.Id()}");
        using var gone = await scene.Client.DeleteAtAsync($"{Pools}/{pool.Id()}");

        Assert.Equal(25m, pool.GetProperty("calculated_rate_per_driver_unit").GetDecimal());
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "activity_type", "total_activity_cost");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCenter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDriver.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(12.5m, (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("calculated_rate_per_driver_unit").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0, (await nothing.ReadJsonAsync()).GetProperty("data").GetProperty("synced_pools").GetInt32());
        (await badSync.ReadJsonAsync()).AssertErrors("period_year", "period_month");
        Assert.Equal(1, (await synced.ReadJsonAsync()).GetProperty("data").GetProperty("synced_pools").GetInt32());
        var row = Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(1m, row.GetProperty("total_driver_volume").GetDecimal());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Costing_IsComputedReportedAndShownInTheFlows()
    {
        await using var scene = await Scene.OpenAsync(factory, "IndustrialAbc");
        using var noRun = await scene.Reader.GetAtAsync(Root + "/cost-flows");
        using var badRun = await scene.Reader.GetAtAsync(Root + "/variances?run_id=x");
        var production = (await scene.Client.CreateAsync(Root + "/cost-centers", new { code = "PROD", name = "Assembly", category = "ProductionDirect", allocation_order = 2, fixed_cost_pool = 1000, standard_hourly_rate = 10, capacity_normal_hours = 100 })).Id();
        var service = (await scene.Client.CreateAsync(Root + "/cost-centers", new { code = "SERV", name = "Service", category = "AuxiliaryService", allocation_order = 1, fixed_cost_pool = 200 })).Id();
        using var cells = await scene.Client.PutAsJsonAsync(Root + "/driver-matrix", new { period_year = 2026, period_month = 1, cells = new[] { new { source_cost_center_id = service, target_cost_center_id = production, allocation_percentage = 100 } } });
        using var simulated = await scene.Client.PostAsJsonAsync(Root + "/allocation-runs/simulate", new { period_year = 2026, period_month = 1, accounting_standard = "CH_BAB_FER", allocation_method = "STEP_DOWN", hours = new[] { new { cost_center_id = production, actual_hours = 80 } } });
        var run = (await simulated.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
        _ = await scene.Client.CreateAsync(Pools, new { code = "A", name = "Setup", activity_type = "MachineSetup", cost_center_id = production, total_activity_cost = 1000, total_driver_volume = 100 });
        var item = new { quantity = 10, selling_price = 100, direct_material = 200, direct_labor = 100, direct_machine = 50, product_family = "F1", consumption = new[] { new { pool_code = "A", driver_volume = 10 } } };

        using var preview = await scene.Client.PostAsJsonAsync(Compute, new { accounting_standard = "CH_BAB_FER", persist = false, items = new[] { item } });
        using var stored = await scene.Client.PostAsJsonAsync(Compute, new { accounting_standard = "CH_BAB_FER", run_id = run, items = new[] { item } });
        using var unknownRun = await scene.Client.PostAsJsonAsync(Compute, new { accounting_standard = "CH_BAB_FER", run_id = Guid.NewGuid(), items = new[] { item } });
        using var invalid = await scene.Client.PostAsJsonAsync(Compute, new { items = new[] { new { quantity = 0, consumption = new[] { new { driver_volume = -1 } } } } });
        using var empty = await scene.Client.PostAsJsonAsync(Compute, new { });
        using var listed = await scene.Reader.GetAtAsync(Root + "/abc/calculations?product_family=F1&eroding=false");
        using var eroding = await scene.Reader.GetAtAsync(Root + "/abc/calculations?eroding=true");
        using var family = await scene.Reader.GetAtAsync(Root + "/abc/contribution-margin?group_by=family&from=2000-01-01&to=2100-01-01");
        using var customer = await scene.Reader.GetAtAsync(Root + "/abc/contribution-margin?group_by=customer");
        using var badDate = await scene.Reader.GetAtAsync(Root + "/abc/contribution-margin?from=yesterday");
        using var flows = await scene.Reader.GetAtAsync($"{Root}/cost-flows?run_id={run}");
        using var variances = await scene.Reader.GetAtAsync(Root + "/variances?period_year=2026&period_month=1");

        Assert.Equal(HttpStatusCode.NotFound, noRun.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, badRun.StatusCode);
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var computed = (await stored.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(550m, computed.GetProperty("calculation").GetProperty("contribution_margin3").GetDecimal());
        Assert.Equal(100m, computed.GetProperty("detail").GetProperty("abc_overhead").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownRun.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("accounting_standard", "items.0.quantity", "items.0.consumption.0.pool_code", "items.0.consumption.0.driver_volume");
        (await empty.ReadJsonAsync()).AssertErrors("accounting_standard", "items");
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await eroding.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var group = Assert.Single((await family.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal("F1", group.GetProperty("group").GetString());
        Assert.Equal(HttpStatusCode.OK, customer.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        var graph = (await flows.ReadJsonAsync()).GetProperty("data");
        Assert.Contains(graph.GetProperty("nodes").EnumerateArray(), n => string.Equals(n.GetProperty("kind").GetString(), "margin", StringComparison.Ordinal));
        // Payables to both centres, service to production, production to the pool, the pool to the product, its margin
        Assert.Equal(6, graph.GetProperty("links").GetArrayLength());
        var report = (await variances.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, report.GetProperty("centers").GetArrayLength());
        Assert.Equal(run, report.GetProperty("run_id").GetGuid());
    }

    [Fact]
    public async Task Valuations_AreGeneratedReplacedAndExported()
    {
        await using var scene = await Scene.OpenAsync(factory, "IndustrialWip");
        var body = new { period_year = 2026, period_month = 12, accounting_standard = "IT_OIC13", lines = new[] { new { item_type = "FINISHED_GOOD", quantity = 2, direct_cost_unit = 5, product_label = "=Widget" } } };
        const string Period = "?fiscal_year=2026&period_month=12&accounting_standard=IT_OIC13";

        using var none = await scene.Client.GetAtAsync(Wip + "/export" + Period);
        using var first = await scene.Client.PostAsJsonAsync(Wip + "/generate", body);
        using var invalid = await scene.Client.PostAsJsonAsync(Wip + "/generate", new { lines = new[] { new { quantity = -1 } } });
        using var empty = await scene.Client.PostAsJsonAsync(Wip + "/generate", new { });
        using var csv = await scene.Client.GetAtAsync(Wip + "/export" + Period);
        using var json = await scene.Client.GetAtAsync(Wip + "/export" + Period + "&format=json");
        using var xlsx = await scene.Client.GetAtAsync(Wip + "/export" + Period + "&format=xlsx");
        using var pdf = await scene.Client.GetAtAsync(Wip + "/export" + Period + "&format=pdf");
        using var badExport = await scene.Client.GetAtAsync(Wip + "/export?format=doc");
        using var second = await scene.Client.PostAsJsonAsync(Wip + "/generate", body);
        using var listed = await scene.Reader.GetAtAsync(Wip + Period);

        Assert.Equal(HttpStatusCode.NotFound, none.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(10m, (await first.ReadJsonAsync()).GetProperty("meta").GetProperty("total_valuation").GetDecimal());
        (await invalid.ReadJsonAsync()).AssertErrors("period_year", "period_month", "accounting_standard", "lines.0.item_type", "lines.0.quantity");
        (await empty.ReadJsonAsync()).AssertErrors("period_year", "period_month", "accounting_standard", "lines");
        Assert.Equal("text/csv", csv.Content.Headers.ContentType!.MediaType);
        Assert.Contains("\"'=Widget\"", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("application/json", json.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType!.MediaType);
        (await badExport.ReadJsonAsync()).AssertErrors("fiscal_year", "period_month", "accounting_standard", "format");
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var row = Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("exported_at").ValueKind);
    }

    private sealed class Scene : IAsyncDisposable
    {
        private Scene(PurchasesWorld world, HttpClient client, HttpClient reader)
        {
            World = world;
            Client = client;
            Reader = reader;
        }

        public PurchasesWorld World { get; }

        public HttpClient Client { get; }

        public HttpClient Reader { get; }

        public static async Task<Scene> OpenAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedPurchasesWorldAsync(label);
            return new Scene(world, await factory.CreateBearerClientAsync(world.OwnerEmail), await factory.CreateBearerClientAsync(world.ReaderEmail));
        }

        public ValueTask DisposeAsync()
        {
            Client.Dispose();
            Reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
