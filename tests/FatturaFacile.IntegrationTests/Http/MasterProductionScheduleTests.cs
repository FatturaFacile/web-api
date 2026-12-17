// <copyright file="MasterProductionScheduleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Horizons, item schedules, demand import, matrix edits, capacity and release of the master production schedule.</summary>
/// <param name="factory">The API host.</param>
public sealed class MasterProductionScheduleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/mps";
    private const string Masters = "/api/v1/manufacturing";

    [Fact]
    public async Task Plan_ImportsEditsReleasesAndFeedsMrp()
    {
        var world = await factory.SeedInventoryWorldAsync("MpsFlow");
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = (await SendAsync(client, HttpMethod.Post, $"{Masters}/items", HttpStatusCode.Created, new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE" })).Id();
        var center = (await SendAsync(client, HttpMethod.Post, $"{Masters}/work-centers", HttpStatusCode.Created, new { work_center_code = "WC", name = "Center", capacity_hours_per_day = 1 })).Id();
        _ = await SendAsync(client, HttpMethod.Post, $"{Masters}/routings", HttpStatusCode.Created, new { mfg_item_id = item, name = "Route", operations = new[] { new { operation_code = "CUT", name = "Cut", work_center_id = center, setup_time_minutes = 30, run_time_minutes_per_unit = 60 } } });
        _ = await SendAsync(client, HttpMethod.Post, $"{Masters}/mrp/forecasts", HttpStatusCode.Created, new { mfg_item_id = item, forecast_date = Day(8), quantity = 40 });

        var body = new { code = "H1", name = "Plan", horizon_start = Day(0), anchor_date = Day(0), bucket_granularity = "Daily", frozen_time_fence_days = 2, slushy_time_fence_days = 3, liquid_time_fence_days = 9, net_demand_consumption_rule = "MaxOfForecastOrActual" };
        var horizon = (await SendAsync(client, HttpMethod.Post, $"{Root}/horizons", HttpStatusCode.Created, body)).Id();
        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons", HttpStatusCode.UnprocessableEntity, body);
        _ = await SendAsync(client, HttpMethod.Put, $"{Root}/horizons/{horizon}", HttpStatusCode.OK, body);
        var listed = await SendAsync(client, HttpMethod.Get, $"{Root}/horizons?active_only=1", HttpStatusCode.OK);
        Assert.Equal(1, listed.GetArrayLength());

        var line = new { mfg_item_id = item, lot_sizing_policy = "LotForLot", initial_on_hand_qty = 0 };
        var schedule = (await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/schedules", HttpStatusCode.Created, line)).Id();
        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/schedules", HttpStatusCode.UnprocessableEntity, line);
        _ = await SendAsync(client, HttpMethod.Put, $"{Root}/schedules/{schedule}", HttpStatusCode.UnprocessableEntity, new { mfg_item_id = item, lot_sizing_policy = "FixedOrderQty" });
        _ = await SendAsync(client, HttpMethod.Put, $"{Root}/schedules/{schedule}", HttpStatusCode.OK, line);
        _ = await SendAsync(client, HttpMethod.Get, $"{Root}/horizons/{horizon}/release-validation", HttpStatusCode.OK);
        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/release", HttpStatusCode.UnprocessableEntity, new { });

        var imported = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/import", HttpStatusCode.OK, new { source = "Auto" });
        Assert.Equal(1, imported.GetProperty("import").GetProperty("forecast_buckets").GetInt32());
        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/recalculate", HttpStatusCode.OK);
        var matrix = await SendAsync(client, HttpMethod.Get, $"{Root}/horizons/{horizon}/matrix?search=fg", HttpStatusCode.OK);
        Assert.Equal(14, matrix.GetProperty("columns").GetArrayLength());
        var cells = matrix.GetProperty("rows")[0].GetProperty("cells");
        var rccp = await SendAsync(client, HttpMethod.Get, $"{Root}/horizons/{horizon}/rccp", HttpStatusCode.OK);
        Assert.True(rccp.GetProperty("overloaded_buckets").GetInt32() > 0);

        var frozen = cells[0].Id();
        var slushy = cells[3].Id();
        var edit = new { field = "confirmed_mps_receipt_qty", value = 5, note = "rush" };
        _ = await SendAsync(client, HttpMethod.Patch, $"{Root}/buckets/{frozen}", HttpStatusCode.UnprocessableEntity, edit);
        _ = await SendAsync(client, HttpMethod.Patch, $"{Root}/buckets/{frozen}/override", HttpStatusCode.UnprocessableEntity, new { field = "confirmed_mps_receipt_qty", value = 5 });
        _ = await SendAsync(client, HttpMethod.Patch, $"{Root}/buckets/{frozen}/override", HttpStatusCode.OK, edit);
        var warned = await SendAsync(client, HttpMethod.Patch, $"{Root}/buckets/{slushy}", HttpStatusCode.OK, new { field = "forecast_demand_qty", value = 3 });
        Assert.Equal("slushy_zone_capacity_check", warned.GetProperty("warnings")[0].GetString());
        _ = await SendAsync(client, HttpMethod.Patch, $"{Root}/buckets/{slushy}", HttpStatusCode.OK, new { field = "is_manually_locked", locked = true });

        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/release", HttpStatusCode.UnprocessableEntity, new { });
        var released = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/release", HttpStatusCode.OK, new { acknowledge_warnings = true, schedule_ids = new[] { schedule } });
        Assert.Equal(43m, released.GetProperty("released_quantity").GetDecimal());
        _ = await SendAsync(client, HttpMethod.Patch, $"{Root}/buckets/{frozen}/override", HttpStatusCode.OK, edit);
        _ = await SendAsync(client, HttpMethod.Delete, $"{Root}/schedules/{schedule}", HttpStatusCode.UnprocessableEntity);

        var run = await SendAsync(client, HttpMethod.Post, "/api/v1/mrp/runs", HttpStatusCode.Created, new { planning_horizon_days = 30 });
        var proposals = await SendAsync(client, HttpMethod.Get, $"/api/v1/mrp/proposals?run_id={run.Id()}", HttpStatusCode.OK);
        Assert.Equal(43m, proposals.EnumerateArray().Sum(p => p.GetProperty("gross_requirement_qty").GetDecimal()));
    }

    [Fact]
    public async Task Requests_AreValidatedAndAuthorized()
    {
        var world = await factory.SeedInventoryWorldAsync("MpsRules");
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var item = (await SendAsync(client, HttpMethod.Post, $"{Masters}/items", HttpStatusCode.Created, new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE" })).Id();
        var missing = Guid.NewGuid();

        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons", HttpStatusCode.UnprocessableEntity, new { working_calendar_id = missing });
        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{missing}/recalculate", HttpStatusCode.NotFound);
        var body = new { code = "H2", name = "Plan", horizon_start = Day(0), anchor_date = Day(0), bucket_granularity = "Weekly", frozen_time_fence_days = 0, slushy_time_fence_days = 0, liquid_time_fence_days = 20, net_demand_consumption_rule = "ForecastPlusActual" };
        var horizon = (await SendAsync(client, HttpMethod.Post, $"{Root}/horizons", HttpStatusCode.Created, body)).Id();
        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/schedules", HttpStatusCode.UnprocessableEntity, new { mfg_item_id = missing, warehouse_id = missing });
        var schedule = (await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/schedules", HttpStatusCode.Created, new { mfg_item_id = item, lot_sizing_policy = "LotForLot" })).Id();
        _ = await SendAsync(client, HttpMethod.Post, $"{Root}/horizons/{horizon}/import", HttpStatusCode.UnprocessableEntity, new { source = "Other" });
        _ = await SendAsync(client, HttpMethod.Get, $"{Root}/horizons/{horizon}/release-validation?schedule_ids=x", HttpStatusCode.UnprocessableEntity);
        _ = await SendAsync(client, HttpMethod.Patch, $"{Root}/buckets/{missing}", HttpStatusCode.UnprocessableEntity, new { field = "other" });
        _ = await SendAsync(client, HttpMethod.Patch, $"{Root}/buckets/{missing}", HttpStatusCode.NotFound, new { field = "forecast_demand_qty", value = 1 });
        _ = await SendAsync(reader, HttpMethod.Post, $"{Root}/horizons/{horizon}/release", HttpStatusCode.Forbidden, new { });
        _ = await SendAsync(client, HttpMethod.Delete, $"{Root}/schedules/{schedule}", HttpStatusCode.OK);
    }

    private static string Day(int days) => DateTime.UtcNow.AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<JsonElement> SendAsync(HttpClient client, HttpMethod method, string url, HttpStatusCode expected, object? body = null)
    {
        using var request = new HttpRequestMessage(method, url);
        if (body is not null || method == HttpMethod.Post)
        {
            request.Content = System.Net.Http.Json.JsonContent.Create(body ?? new { });
        }

        using var response = await client.SendAsync(request);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, $"{method} {url}: {response.StatusCode} {json}");
        return json.TryGetProperty("data", out var data) ? data.Clone() : default;
    }
}
