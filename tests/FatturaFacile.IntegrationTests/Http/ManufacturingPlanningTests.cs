// <copyright file="ManufacturingPlanningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The MRP runs, planned orders, forecasts, cockpit, machine stream and genealogy of manufacturing.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingPlanningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/manufacturing";
    private const string Mrp = Root + "/mrp";
    private const string Orders = Root + "/production-orders";

    [Fact]
    public async Task Forecasts_DriveARun_WhoseOrdersAreRescheduledConvertedAndLinked()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgMrp");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var raw = (await Create(client, $"{Root}/items", new { item_code = "RM", name = "Raw", item_type = "raw_material", uom = "PCE", min_lot_size = 5, max_lot_size = 15, lot_size_multiple = 5 })).Id();
        var product = (await Create(client, $"{Root}/items", new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE" })).Id();
        var bom = await Create(client, $"{Root}/boms", new { mfg_item_id = product, name = "Bill", effective_from = "2020-01-01", components = new[] { new { component_item_id = raw, quantity_per = 2 } } });
        _ = await Send(client, $"{Root}/boms/{bom.Id()}/activate", HttpStatusCode.OK);

        using var badForecast = await client.PostAsJsonAsync($"{Mrp}/forecasts", new { mfg_item_id = Guid.NewGuid(), quantity = 0 });
        var forecast = await Create(client, $"{Mrp}/forecasts", new { mfg_item_id = product, forecast_date = Date(10), quantity = 10, notes = "trade fair" });
        var dropped = await Create(client, $"{Mrp}/forecasts", new { mfg_item_id = product, forecast_date = Date(20), quantity = 4 });
        using var deleted = await client.DeleteAsync(new Uri($"{Mrp}/forecasts/{dropped.Id()}", UriKind.Relative));
        using var deletedAgain = await client.DeleteAsync(new Uri($"{Mrp}/forecasts/{dropped.Id()}", UriKind.Relative));
        var listed = await Read(client, $"{Mrp}/forecasts?mfg_item_id={product}");

        using var badRun = await client.PostAsJsonAsync($"{Mrp}/runs", new { horizon_start_date = Date(0), horizon_end_date = Date(900), run_type = "other", item_ids = new[] { "nope" } });
        var first = await Create(client, $"{Mrp}/runs", new { horizon_start_date = Date(0), horizon_end_date = Date(60) });
        var run = await Create(client, $"{Mrp}/runs", new { horizon_start_date = Date(0), horizon_end_date = Date(60) });
        var shown = await Read(client, $"{Mrp}/runs/{run.Id()}");
        using var missingRun = await client.GetAsync(new Uri($"{Mrp}/runs/{Guid.NewGuid()}", UriKind.Relative));
        var runs = await Read(client, $"{Mrp}/runs");
        var superseded = await Read(client, $"{Mrp}/planned-orders?mrp_run_id={first.Id()}&status=superseded");
        var make = (await Read(client, $"{Mrp}/planned-orders?mrp_run_id={run.Id()}&order_type=make"))[0];
        var suggestions = await Read(client, $"{Mrp}/purchase-suggestions");
        var shortages = await Read(client, $"{Mrp}/shortages?mrp_run_id={run.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badForecast.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(forecast.Id(), Assert.Single(listed.EnumerateArray()).Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRun.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingRun.StatusCode);
        Assert.Equal(2, runs.GetArrayLength());
        Assert.Equal(2, run.GetProperty("total_items_processed").GetInt32());
        Assert.Equal(2, run.GetProperty("total_shortages").GetInt32());
        Assert.Equal(3, shown.GetProperty("planned_orders").GetArrayLength());
        Assert.Equal(3, superseded.GetArrayLength());
        Assert.Equal(10m, make.GetProperty("quantity").GetDecimal());
        Assert.Equal("FG", make.GetProperty("item_code").GetString());
        Assert.Equal([15m, 5m], suggestions.EnumerateArray().Select(s => s.GetProperty("quantity").GetDecimal()).OrderDescending());
        Assert.Equal(2, shortages.GetArrayLength());

        var suggestion = suggestions[0].Id();
        var moved = await Send(client, $"{Mrp}/planned-orders/{make.Id()}/reschedule", HttpStatusCode.OK, new { start_date = Date(3), due_date = Date(12) });
        using var badMove = await client.PostAsJsonAsync($"{Mrp}/planned-orders/{make.Id()}/reschedule", new { start_date = Date(3), due_date = Date(1) });
        using var buyConvert = await client.PostAsync(new Uri($"{Mrp}/planned-orders/{suggestion}/convert", UriKind.Relative), content: null);
        using var makeLink = await client.PostAsJsonAsync($"{Mrp}/planned-orders/{make.Id()}/procurement-link", new { procurement_document_type = "purchase_order", procurement_document_id = Guid.NewGuid() });
        using var badLink = await client.PostAsJsonAsync($"{Mrp}/planned-orders/{suggestion}/procurement-link", new { procurement_document_type = "invoice" });
        var order = await Send(client, $"{Mrp}/planned-orders/{make.Id()}/convert", HttpStatusCode.Created);
        var linked = await Send(client, $"{Mrp}/planned-orders/{suggestion}/procurement-link", HttpStatusCode.OK, new { procurement_document_type = "purchase_order", procurement_document_id = Guid.NewGuid() });
        using var twice = await client.PostAsync(new Uri($"{Mrp}/planned-orders/{make.Id()}/convert", UriKind.Relative), content: null);
        using var lateMove = await client.PostAsJsonAsync($"{Mrp}/planned-orders/{make.Id()}/reschedule", new { start_date = Date(3), due_date = Date(12) });
        using var unknown = await client.PostAsync(new Uri($"{Mrp}/planned-orders/{Guid.NewGuid()}/convert", UriKind.Relative), content: null);

        Assert.Equal(Date(12), moved.GetProperty("due_date").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMove.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, buyConvert.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, makeLink.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLink.StatusCode);
        Assert.Equal(10m, order.GetProperty("target_quantity").GetDecimal());
        Assert.Equal("converted", linked.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lateMove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Cockpit_MachineStream_AndGenealogy_ReportTheShopFloor()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgCockpit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var center = (await Create(client, $"{Root}/work-centers", new { work_center_code = "WC", name = "Center", capacity_hours_per_day = 8 })).Id();
        _ = await Create(client, $"{Root}/machines", new { machine_code = "M1", name = "Press", work_center_id = center, status = "maintenance" });
        var raw = (await Create(client, $"{Root}/items", new { item_code = "RM", name = "Raw", item_type = "raw_material", uom = "PCE", safety_stock = 3 })).Id();
        var product = (await Create(client, $"{Root}/items", new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE" })).Id();
        var bom = await Create(client, $"{Root}/boms", new { mfg_item_id = product, name = "Bill", effective_from = "2020-01-01", components = new[] { new { component_item_id = raw, quantity_per = 1 } } });
        _ = await Send(client, $"{Root}/boms/{bom.Id()}/activate", HttpStatusCode.OK);
        var order = await Create(client, Orders, new { mfg_item_id = product, target_quantity = 2, planned_start_date = Date(1), planned_end_date = Date(2) });

        var empty = await Read(client, $"{Root}/cockpit?window_days=abc");
        _ = await Create(client, $"{Mrp}/runs", new { horizon_start_date = Date(0), horizon_end_date = Date(30), item_ids = new[] { raw } });
        var cockpit = await Read(client, $"{Root}/cockpit?window_days=900");
        using var stream = await client.GetAsync(new Uri($"{Root}/machines/stream?seconds=2&interval=1", UriKind.Relative));
        var events = await stream.Content.ReadAsStringAsync();
        var genealogy = await Read(client, $"{Orders}/{order.Id()}/genealogy");
        using var missing = await client.GetAsync(new Uri($"{Orders}/{Guid.NewGuid()}/genealogy", UriKind.Relative));

        Assert.Equal(0, empty.GetProperty("mrp_exceptions").GetProperty("shortages").GetInt32());
        Assert.Equal(1, cockpit.GetProperty("mrp_exceptions").GetProperty("shortages").GetInt32());
        Assert.Equal(365, cockpit.GetProperty("kpis").GetProperty("window_days").GetInt32());
        Assert.Equal("text/event-stream", stream.Content.Headers.ContentType?.MediaType);
        Assert.Contains("event: machines", events, StringComparison.Ordinal);
        Assert.Contains(": heartbeat", events, StringComparison.Ordinal);
        Assert.Contains("MAINTENANCE", events, StringComparison.Ordinal);
        Assert.Equal(0, genealogy.GetProperty("output_lots").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static string Date(int days) => DateTime.UtcNow.AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Task<JsonElement> Create(HttpClient client, string url, object body) => Send(client, url, HttpStatusCode.Created, body);

    private static async Task<JsonElement> Send(HttpClient client, string url, HttpStatusCode expected, object? body = null)
    {
        using var response = body is null
            ? await client.PostAsync(new Uri(url, UriKind.Relative), content: null)
            : await client.PostAsJsonAsync(url, body);
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{url}: {response.StatusCode} {text}");
        using var document = JsonDocument.Parse(text);
        return document.RootElement.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> Read(HttpClient client, string url)
    {
        using var response = await client.GetAsync(new Uri(url, UriKind.Relative));
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{url}: {response.StatusCode} {text}");
        using var document = JsonDocument.Parse(text);
        return document.RootElement.GetProperty("data").Clone();
    }
}
