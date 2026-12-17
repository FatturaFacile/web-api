// <copyright file="MrpPlanningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>MRP runs, proposals, pegging, Gantt, levelling, rescheduling and release.</summary>
/// <param name="factory">The API host.</param>
public sealed class MrpPlanningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/mrp";
    private const string Masters = "/api/v1/manufacturing";

    [Fact]
    public async Task Run_PlansSchedulesAndReleasesTheShortage()
    {
        var shop = await ShopAsync("MrpFlow");
        var client = shop.Client;
        using var noRun = await client.GetAtAsync($"{Root}/proposals");

        var run = await SendAsync(client, $"{Root}/runs", HttpStatusCode.Created, new { planning_horizon_days = 30, include_cross_border_customs_lead_time = true, apply_supplier_shutdown_calendars = true });
        var runId = run.Id();
        var runs = await ReadAsync(client, $"{Root}/runs?status=Completed");
        var summary = await ReadAsync(client, $"{Root}/runs/{runId}");
        var proposals = await ReadAsync(client, $"{Root}/proposals?run_id={runId}&sort_by=low_level_code");
        var filtered = await ReadAsync(client, $"{Root}/proposals?proposal_type=PlannedProductionOrder&status=Proposed&exception_code=BelowSafetyStock&item_id={shop.Product}&need_by_from={Day(-1)}&need_by_to={Day(30)}&work_center_id={shop.Center}");
        var production = proposals.EnumerateArray().Single(p => string.Equals(Text(p, "proposal_type"), "PlannedProductionOrder", StringComparison.Ordinal));
        var purchase = proposals.EnumerateArray().Single(p => string.Equals(Text(p, "proposal_type"), "PlannedPurchaseRequisition", StringComparison.Ordinal));
        var pegging = await ReadAsync(client, $"{Root}/proposals/{purchase.Id()}/pegging");
        var parentTree = await ReadAsync(client, $"{Root}/proposals/{production.Id()}/pegging");
        var window = $"from={Day(-10)}&to={Day(60)}";
        var gantt = await ReadAsync(client, $"{Root}/runs/{runId}/gantt?{window}&work_center_ids[]={shop.Center}");
        var block = gantt.GetProperty("work_centers")[0].GetProperty("blocks")[0].Id();

        var leveled = await SendAsync(client, $"{Root}/runs/{runId}/auto-level", HttpStatusCode.OK);
        var moved = await ReadAsync(client, $"{Root}/runs/{runId}/gantt?{window}");
        block = moved.GetProperty("work_centers")[0].GetProperty("blocks")[0].Id();
        var rescheduled = await SendAsync(client, $"{Root}/schedule-blocks/{block}/reschedule", HttpStatusCode.OK, new { start_date = Day(3), work_center_id = shop.Alternative });
        using var foreignCenter = await client.PostAsJsonAsync($"{Root}/schedule-blocks/{block}/reschedule", new { work_center_id = Guid.NewGuid() });

        _ = await SendAsync(client, $"{Root}/proposals/actions", HttpStatusCode.OK, new { proposal_ids = new[] { production.Id() }, action = "firm" });
        using var firmedAgain = await client.PostAsJsonAsync($"{Root}/proposals/actions", new { proposal_ids = new[] { production.Id() }, action = "firm" });
        var second = await SendAsync(client, $"{Root}/runs", HttpStatusCode.Created, new { planning_horizon_days = 30, run_mode = "NetChange", capacity_scheduling_mode = "FiniteCapacityConstraint", scheduling_direction = "ForwardFromToday" });
        var latest = await ReadAsync(client, $"{Root}/proposals");
        var ids = latest.EnumerateArray().Select(p => p.Id()).ToArray();
        var released = await SendAsync(client, $"{Root}/proposals/actions", HttpStatusCode.OK, new { proposal_ids = ids, action = "release" });
        using var dismissReleased = await client.PostAsJsonAsync($"{Root}/proposals/actions", new { proposal_ids = ids, action = "dismiss" });
        using var closedBlock = await client.PostAsJsonAsync($"{Root}/schedule-blocks/{block}/reschedule", new { end_date = Day(5) });

        Assert.Equal(HttpStatusCode.NotFound, noRun.StatusCode);
        Assert.Equal("Completed", Text(run, "status"));
        Assert.Equal(1, runs.GetArrayLength());
        Assert.Equal(2, summary.GetProperty("kpis").GetProperty("proposals_total").GetInt32());
        Assert.Equal(1, filtered.GetArrayLength());
        Assert.Equal(20m, purchase.GetProperty("suggested_order_qty").GetDecimal());
        Assert.Equal("mrp_proposal", Text(pegging.GetProperty("upstream")[0], "type"));
        Assert.Equal("safety_stock", Text(pegging.GetProperty("root_demands")[0], "type"));
        Assert.Equal(1, parentTree.GetProperty("downstream").GetArrayLength());
        Assert.Equal(1, leveled.GetProperty("leveled_proposals").GetInt32());
        Assert.True(rescheduled.GetProperty("block").GetProperty("is_manual").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignCenter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, firmedAgain.StatusCode);
        Assert.Equal(1, second.GetProperty("summary_metrics").GetProperty("firm_carried_over").GetInt32());
        Assert.Equal(1, released.GetProperty("purchase_requisition_ids").GetArrayLength());
        Assert.Equal(1, released.GetProperty("production_order_ids").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, dismissReleased.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closedBlock.StatusCode);
    }

    [Fact]
    public async Task Requests_AreValidated()
    {
        var shop = await ShopAsync("MrpRules");
        var client = shop.Client;
        var missing = Guid.NewGuid();

        using var badRun = await client.PostAsJsonAsync($"{Root}/runs", new { planning_horizon_days = 0, run_mode = "x", capacity_scheduling_mode = "x", scheduling_direction = "x" });
        using var badStatus = await client.GetAtAsync($"{Root}/runs?status=x");
        using var badFilters = await client.GetAtAsync($"{Root}/proposals?proposal_type=x&status=x&exception_code=x&run_id=x&need_by_from=x");
        using var badAction = await client.PostAsJsonAsync($"{Root}/proposals/actions", new { proposal_ids = Array.Empty<string>(), action = "x" });
        using var badMove = await client.PostAsJsonAsync($"{Root}/schedule-blocks/{missing}/reschedule", new { });
        using var badWindow = await client.GetAtAsync($"{Root}/runs/{missing}/gantt?from={Day(2)}&to={Day(1)}");
        using var noRun = await client.GetAtAsync($"{Root}/runs/{missing}");
        using var noGantt = await client.GetAtAsync($"{Root}/runs/{missing}/gantt?from={Day(0)}&to={Day(1)}");
        using var noLevel = await client.PostAsJsonAsync($"{Root}/runs/{missing}/auto-level", new { });
        using var noPegging = await client.GetAtAsync($"{Root}/proposals/{missing}/pegging");
        using var noBlock = await client.PostAsJsonAsync($"{Root}/schedule-blocks/{missing}/reschedule", new { start_date = Day(1) });
        using var noProposal = await client.PostAsJsonAsync($"{Root}/proposals/actions", new { proposal_ids = new[] { missing }, action = "firm" });

        Assert.All(
            new[] { badRun, badStatus, badFilters, badAction, badMove, badWindow },
            response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.All(
            new[] { noRun, noGantt, noLevel, noPegging, noBlock, noProposal },
            response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
    }

    private static string Day(int days) => DateTime.UtcNow.AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string? Text(JsonElement element, string name) => element.GetProperty(name).GetString();

    private static async Task<JsonElement> SendAsync(HttpClient client, string url, HttpStatusCode expected, object? body = null)
    {
        using var response = await client.PostAsJsonAsync(url, body ?? new { });
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> ReadAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private async Task<Shop> ShopAsync(string label)
    {
        var world = await factory.SeedInventoryWorldAsync(label);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const HttpStatusCode created = HttpStatusCode.Created;
        var raw = (await SendAsync(client, $"{Masters}/items", created, new { item_code = "RM", name = "Raw", item_type = "raw_material", uom = "PCE", standard_cost = 8, lead_time_days = 3 })).Id();
        var product = (await SendAsync(client, $"{Masters}/items", created, new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE", safety_stock = 10 })).Id();
        var alternative = (await SendAsync(client, $"{Masters}/work-centers", created, new { work_center_code = "WC2", name = "Spare", capacity_hours_per_day = 8 })).Id();
        var center = (await SendAsync(client, $"{Masters}/work-centers", created, new { work_center_code = "WC", name = "Center", capacity_hours_per_day = 8, alternate_work_center_ids = new[] { alternative } })).Id();
        var bom = await SendAsync(client, $"{Masters}/boms", created, new { mfg_item_id = product, name = "Bill", effective_from = "2020-01-01", components = new[] { new { component_item_id = raw, quantity_per = 2 } } });
        _ = await SendAsync(client, $"{Masters}/boms/{bom.Id()}/activate", HttpStatusCode.OK);
        _ = await SendAsync(client, $"{Masters}/routings", created, new { mfg_item_id = product, name = "Route", operations = new[] { new { operation_code = "CUT", name = "Cut", work_center_id = center, setup_time_minutes = 30, run_time_minutes_per_unit = 6 } } });
        return new Shop(client, product, center, alternative);
    }

    private sealed record Shop(HttpClient Client, string Product, string Center, string Alternative);
}
