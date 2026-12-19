// <copyright file="AssetOperationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The components, custody, assignments, allocations, meter readings, maintenance summary and depreciation runs of the assets.</summary>
/// <param name="factory">The API host.</param>
public sealed class AssetOperationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/eam";

    private const string Assets = Root + "/assets";

    private const string Depreciation = Root + "/depreciation";

    [Fact]
    public async Task Components_AreAddedListedAndRetired()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamOpsComponents");

        using var added = await scene.Client.PostAsJsonAsync($"{Assets}/{scene.Asset}/components", new { name = "Motor", cost_allocation = 300m });
        using var wrong = await scene.Client.PostAsJsonAsync($"{Assets}/{scene.Asset}/components", new { condition = "magic", cost_allocation = -1 });
        var component = (await added.ReadJsonAsync()).GetProperty("data").Id();
        using var listed = await scene.Client.GetAtAsync($"{Assets}/{scene.Asset}/components");
        using var retired = await scene.Client.PostAsJsonAsync($"{Assets}/{scene.Asset}/components/{component}/retire", new { status = "failed" });
        using var again = await scene.Client.PostAsJsonAsync($"{Assets}/{scene.Asset}/components/{component}/retire", new { });
        using var missing = await scene.Client.GetAtAsync($"{Assets}/{Guid.NewGuid()}/components");
        using var forbidden = await scene.Reader.PostAsJsonAsync($"{Assets}/{scene.Asset}/components", new { name = "Nope" });

        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("name", "condition", "cost_allocation");
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, retired.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task CustodyAssignmentAndAllocation_AreRecorded()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamOpsCustody");
        var asset = $"{Assets}/{scene.Asset}";

        using var custodian = await scene.Client.PostAsJsonAsync(asset + "/custodians", new { custodian_user_id = scene.Owner, department = "Workshop" });
        using var noCustodian = await scene.Client.PostAsJsonAsync(asset + "/custodians", new { });
        using var assignment = await scene.Client.PostAsJsonAsync(asset + "/assignments", new { assignee_type = "employee", assignee_name = "Anna" });
        using var noAssignee = await scene.Client.PostAsJsonAsync(asset + "/assignments", new { });
        var project = await scene.Client.CreateProjectAsync(scene.World, "EAM-OPS-P1");
        using var unknownProject = await scene.Client.PostAsJsonAsync(asset + "/project-allocations", new { project_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownProject.StatusCode);
        using var unknownAssignment = await scene.Client.PostAsJsonAsync(asset + "/assignments", new { assignee_type = "project", assignee_name = "Ghost", project_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownAssignment.StatusCode);
        using var allocation = await scene.Client.PostAsJsonAsync(asset + "/project-allocations", new { project_id = project, daily_rate = 80m, utilized_days = 2m });
        using var reversed = await scene.Client.PostAsJsonAsync(asset + "/project-allocations", new { project_id = project, allocated_from = "2026-05-02", allocated_to = "2026-05-01" });
        using var forbidden = await scene.Reader.PostAsJsonAsync(asset + "/assignments", new { assignee_name = "Nope" });

        Assert.Equal(HttpStatusCode.Created, custodian.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCustodian.StatusCode);
        (await noCustodian.ReadJsonAsync()).AssertErrors("custodian_user_id");
        Assert.Equal(HttpStatusCode.Created, assignment.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAssignee.StatusCode);
        Assert.Equal(HttpStatusCode.Created, allocation.StatusCode);
        Assert.Equal("160.00", (await allocation.ReadJsonAsync()).GetProperty("data").GetProperty("attributed_cost").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        (await reversed.ReadJsonAsync()).AssertErrors("allocated_to");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task MeterReadings_AndMaintenanceSummary_AreServed()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamOpsMeters");
        var asset = $"{Assets}/{scene.Asset}";

        using var recorded = await scene.Client.PostAsJsonAsync(asset + "/meter-readings", new { meter_code = "hours", reading_value = 100m });
        using var lower = await scene.Client.PostAsJsonAsync(asset + "/meter-readings", new { meter_code = "hours", reading_value = 50m });
        using var wrong = await scene.Client.PostAsJsonAsync(asset + "/meter-readings", new { meter_code = "Bad Code", reading_value = -1 });
        using var listed = await scene.Client.GetAtAsync(asset + "/meter-readings?meter_code=hours");
        using var summary = await scene.Reader.GetAtAsync(asset + "/maintenance-summary");
        using var missing = await scene.Client.GetAtAsync($"{Assets}/{Guid.NewGuid()}/maintenance-summary");

        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lower.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("meter_code", "reading_value");
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
        Assert.Equal(0, (await summary.ReadJsonAsync()).GetProperty("data").GetProperty("work_orders_total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task DepreciationRuns_AreSimulatedExecutedPostedAndListed()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamOpsRuns");

        using var simulated = await scene.Client.PostAsJsonAsync(Depreciation + "/simulate", new { period_code = "2026-03" });
        using var wrong = await scene.Client.PostAsJsonAsync(Depreciation + "/runs", new { period_type = "weekly" });
        using var executed = await scene.Client.PostAsJsonAsync(Depreciation + "/runs", new { period_code = "2026-03", auto_post_to_gl = false });
        var run = (await executed.ReadJsonAsync()).GetProperty("data").Id();
        using var repeated = await scene.Client.PostAsJsonAsync(Depreciation + "/runs", new { period_code = "2026-03" });
        using var shown = await scene.Client.GetAtAsync($"{Depreciation}/runs/{run}");
        using var posted = await scene.Client.PostAsJsonAsync($"{Depreciation}/runs/{run}/post-to-gl", new { });
        using var twice = await scene.Client.PostAsJsonAsync($"{Depreciation}/runs/{run}/post-to-gl", new { });
        using var listed = await scene.Client.GetAtAsync(Depreciation + "/runs?ledger_type=statutory");
        using var missing = await scene.Client.GetAtAsync($"{Depreciation}/runs/{Guid.NewGuid()}");
        using var forbidden = await scene.Reader.PostAsJsonAsync(Depreciation + "/runs", new { period_code = "2026-04" });

        Assert.Equal(HttpStatusCode.OK, simulated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("period_code", "period_type");
        Assert.Equal(HttpStatusCode.Created, executed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, repeated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, posted.StatusCode);
        Assert.Equal("posted", (await posted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task YearEndBatch_RunsBothLedgers()
    {
        await using var scene = await Scene.OpenAsync(factory, "EamOpsYearEnd");

        using var wrong = await scene.Client.PostAsJsonAsync(Depreciation + "/year-end-batch", new { });
        using var done = await scene.Client.PostAsJsonAsync(Depreciation + "/year-end-batch", new { year = 2026 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("year");
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        var batch = (await done.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("statutory", "tax"), (Text(batch.GetProperty("statutory_run"), "ledger_type"), Text(batch.GetProperty("tax_run"), "ledger_type")));
    }

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;

    /// <summary>A tenant with an open ledger and one capitalized asset.</summary>
    private sealed class Scene : IAsyncDisposable
    {
        private Scene(PurchasesWorld world, HttpClient client, HttpClient reader, Guid owner, string asset)
        {
            World = world;
            Client = client;
            Reader = reader;
            Owner = owner;
            Asset = asset;
        }

        public PurchasesWorld World { get; }

        public HttpClient Client { get; }

        public HttpClient Reader { get; }

        public Guid Owner { get; }

        public string Asset { get; }

        public static async Task<Scene> OpenAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedPurchasesWorldAsync(label);
            _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2024, DateTime.UtcNow.Year + 2);
            var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-" + label, Net = 1000m, Lines = 1 });
            var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
            var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
            var category = await client.CreateAsync(Root + "/categories", new { code = "OPS", name = "Operations", useful_life_years = 5, statutory_rate_percent = 20m });
            using var acquired = await client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "passive_invoice_line", source_id = invoice.LineIds[0], category_id = category.Id(), capitalize = true, capitalization_date = "2026-03-01", in_service_date = "2026-03-01" });
            var body = (await acquired.ReadJsonAsync()).GetProperty("data");
            return new Scene(world, client, reader, world.Owner, body.Id());
        }

        public ValueTask DisposeAsync()
        {
            Client.Dispose();
            Reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
