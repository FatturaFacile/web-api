// <copyright file="CmmsReorderReportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.Cmms;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The reorder requests, reports and daily evaluations of the CMMS module.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CmmsReorderReportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/cmms";
    private const string Reorders = Root + "/reorder-requests";

    /// <summary>Requests are raised by hand, by the stock check and by a consumption, then approved or rejected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reorders_AreRaisedAndDecided()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsReorder");
        var product = await factory.AddProductAsync(world.Tenant, "CMMS-BELT", "Belt");
        var warehouse = await factory.AddStockAsync(world.Tenant, product, 3m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var asset = await client.CreateAsync($"{Root}/assets", new { asset_level = "machine", code = "RR-1", name = "Conveyor" });
        var part = await client.CreateAsync($"{Root}/spare-parts", new { asset_id = asset.Id(), product_id = product, warehouse_id = warehouse, reorder_point = 2 });

        var nothing = await client.SendForDataAsync($"{Reorders}/evaluate", new { }, HttpStatusCode.OK);
        var order = await client.SendForDataAsync($"{Root}/work-orders/breakdown", new { asset_id = asset.Id(), title = "Torn belt" }, HttpStatusCode.Created);
        var item = $"{Root}/work-orders/{order.Id()}";
        var planned = await client.SendForDataAsync($"{item}/parts", new { product_id = product, warehouse_id = warehouse, quantity = 2 }, HttpStatusCode.Created);
        _ = await client.SendForDataAsync($"{item}/parts/{planned.GetProperty("parts")[0].Id()}/consume", new { }, HttpStatusCode.OK);
        var raised = Assert.Single((await reader.ReadDataAsync($"{Reorders}?status=pending&product_id={product}")).EnumerateArray());

        Assert.Equal(0, nothing.GetProperty("count").GetInt32());
        Assert.Equal("work_order", raised.GetProperty("trigger").GetString());
        Assert.Equal(order.Id(), raised.GetProperty("work_order_id").GetString());
        Assert.Equal(1m, raised.GetProperty("quantity").GetDecimal());

        using var denied = await reader.PostAsJsonAsync($"{Reorders}/{raised.Id()}/approve", new { });
        using var invalid = await client.PostAsJsonAsync(Reorders, new { quantity = -1 });
        using var unknownPart = await client.PostAsJsonAsync(Reorders, new { spare_part_id = Guid.NewGuid(), quantity = 1 });
        using var duplicate = await client.PostAsJsonAsync(Reorders, new { spare_part_id = part.Id(), quantity = 1 });
        var approved = await client.SendForDataAsync($"{Reorders}/{raised.Id()}/approve", new { }, HttpStatusCode.OK);
        using var twice = await client.PostAsJsonAsync($"{Reorders}/{raised.Id()}/reject", new { });
        using var missing = await client.PostAsJsonAsync($"{Reorders}/{Guid.NewGuid()}/approve", new { });

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownPart.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("converted", approved.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, approved.GetProperty("purchase_requisition_id").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var manual = await client.SendForDataAsync(Reorders, new { spare_part_id = part.Id(), quantity = 4, notes = "Urgent" }, HttpStatusCode.Created);
        var rejected = await client.SendForDataAsync($"{Reorders}/{manual.Id()}/reject", new { reason = "Not needed" }, HttpStatusCode.OK);
        var checkedAgain = await client.SendForDataAsync($"{Reorders}/evaluate", new { }, HttpStatusCode.OK);
        var kept = await client.SendForDataAsync($"{Reorders}/{checkedAgain.GetProperty("created")[0].Id()}/approve", new { convert = false }, HttpStatusCode.OK);

        Assert.Equal("rejected", rejected.GetProperty("status").GetString());
        Assert.Equal("Urgent\nNot needed", rejected.GetProperty("notes").GetString());
        Assert.Equal("threshold", checkedAgain.GetProperty("created")[0].GetProperty("trigger").GetString());
        Assert.Equal("approved", kept.GetProperty("status").GetString());
    }

    /// <summary>The reports follow the failures of the assets and the daily run raises the due orders.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reports_AndDailyRun_FollowTheWork()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsReport");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var line = await client.CreateAsync($"{Root}/assets", new { asset_level = "production_line", code = "L-1", name = "Line" });
        var machine = await client.CreateAsync($"{Root}/assets", new { asset_level = "machine", code = "M-1", name = "Mill", parent_id = line.Id() });
        _ = await client.SendForDataAsync($"{Root}/work-orders/breakdown", new { asset_id = machine.Id(), title = "Jam", failure_mode = "Jam" }, HttpStatusCode.Created);
        _ = await client.CreateAsync($"{Root}/plans", new { asset_id = machine.Id(), code = "PM-D", name = "Grease", trigger_type = "time", time_interval = 1, time_unit = "months", advance_notice_days = 60 });

        var run = await factory.Services.GetRequiredService<CmmsScheduleRunner>().RunAsync(CancellationToken.None);
        var dashboard = await client.ReadDataAsync($"{Root}/reports/dashboard?asset_id={line.Id()}");
        var reliability = await client.ReadDataAsync($"{Root}/reports/reliability?asset_level=production_line");
        var byAsset = await client.ReadDataAsync($"{Root}/reports/pareto");
        var byCause = await client.ReadDataAsync($"{Root}/reports/pareto?by=cause&asset_id={line.Id()}");
        var costs = await client.ReadDataAsync($"{Root}/reports/costs");
        var summary = await client.ReadDataAsync($"{Root}/assets/{line.Id()}/summary");
        using var badPeriod = await client.GetAsync(new Uri($"{Root}/reports/costs?from=x", UriKind.Relative));
        using var badAsset = await client.GetAsync(new Uri($"{Root}/reports/dashboard?asset_id={Guid.NewGuid()}", UriKind.Relative));
        using var unknown = await client.GetAsync(new Uri($"{Root}/assets/{Guid.NewGuid()}/summary", UriKind.Relative));

        Assert.Contains(run.Values, x => x.WorkOrders == 1);
        Assert.Equal(1, dashboard.GetProperty("failures_count").GetInt32());
        Assert.Equal(2, dashboard.GetProperty("open_work_orders").GetInt32());
        Assert.Equal(50m, dashboard.GetProperty("preventive_ratio").GetDecimal());
        var row = Assert.Single(reliability.EnumerateArray());
        Assert.Equal(0, row.GetProperty("direct_failures").GetInt32());
        Assert.Equal(1, row.GetProperty("failures_count").GetInt32());
        Assert.Equal(machine.Id(), Assert.Single(byAsset.EnumerateArray()).Id());
        Assert.Equal("Jam", Assert.Single(byCause.EnumerateArray()).GetProperty("label").GetString());
        Assert.Equal(1, costs.GetProperty("by_month").GetArrayLength());
        Assert.Equal(1, summary.GetProperty("children_count").GetInt32());
        Assert.Equal(2, summary.GetProperty("open_work_orders").GetInt32());
        Assert.Equal(1, summary.GetProperty("breadcrumb").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badAsset.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>The daily run is at 04:30 UTC, today or tomorrow.</summary>
    [Fact]
    public void DelayUntilNextRun_PointsAtTheNextHalfPastFour()
    {
        var midnight = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        Assert.Equal(TimeSpan.FromMinutes(270), CmmsScheduleHostedService.DelayUntilNextRun(midnight));
        Assert.Equal(TimeSpan.FromHours(24), CmmsScheduleHostedService.DelayUntilNextRun(midnight.AddMinutes(270)));
    }
}
