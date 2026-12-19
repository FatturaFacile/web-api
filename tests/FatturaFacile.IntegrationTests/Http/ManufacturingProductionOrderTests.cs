// <copyright file="ManufacturingProductionOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Production orders: planning, execution on stock and ledger, label, transactions and costs.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingProductionOrderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/manufacturing";
    private const string Orders = Root + "/production-orders";

    private static string Today => Date(0);

    [Fact]
    public async Task Order_IsReleased_Executed_Received_AndClosed()
    {
        var shop = await Shop.CreateAsync(factory, "MfgOrders");
        var client = shop.Client;
        var created = await Create(client, Orders, shop.OrderBody(10));
        var id = created.Id();
        using var early = await client.PostAsJsonAsync($"{Orders}/{id}/issues", new { lines = new[] { new { line_id = Guid.NewGuid(), quantity = 1 } } });
        using var moved = await client.PostAsJsonAsync($"{Orders}/{id}/reschedule", new { planned_start_date = Today, planned_end_date = Today });
        var released = await Post(client, $"{Orders}/{id}/release", HttpStatusCode.OK);
        var line = released.GetProperty("lines")[0];
        var operation = released.GetProperty("operations")[0].Id();
        var started = await Post(client, $"{Orders}/{id}/start", HttpStatusCode.OK);
        var capacity = await Read(client, $"{Root}/work-centers/{shop.Center}/capacity?from={Today}&to={Date(14)}");

        using var over = await client.PostAsJsonAsync($"{Orders}/{id}/issues", new { lines = new[] { new { line_id = line.Id(), quantity = 100 } } });
        using var foreign = await client.PostAsJsonAsync($"{Orders}/{id}/issues", new { lines = new[] { new { line_id = Guid.NewGuid(), quantity = 1 } } });
        using var issued = await client.PostAsJsonAsync($"{Orders}/{id}/issues", new { lines = new[] { new { line_id = line.Id(), quantity = 5 } } });
        var confirmations = $"{Orders}/{id}/operations/{operation}/confirmations";
        var key = Guid.NewGuid();
        var body = new { setup_minutes = 30, run_minutes = 60, good_quantity = 10, is_final = true, operation_posting_uuid = key };
        using var confirmed = await client.PostAsJsonAsync(confirmations, body);
        using var replayed = await client.PostAsJsonAsync(confirmations, body);
        using var again = await client.PostAsJsonAsync(confirmations, new { good_quantity = 1 });
        using var missingOperation = await client.PostAsJsonAsync($"{Orders}/{id}/operations/{Guid.NewGuid()}/confirmations", new { good_quantity = 1 });
        using var tooMany = await client.PostAsJsonAsync($"{Orders}/{id}/receipts", new { quantity = 11 });
        using var noLot = await client.PostAsJsonAsync($"{Orders}/{id}/receipts", new { quantity = 10 });
        using var received = await client.PostAsJsonAsync($"{Orders}/{id}/receipts", new { quantity = 10, generate_lot = true });
        var svg = await Read(client, $"{Orders}/{id}/output-label");
        var png = await Read(client, $"{Orders}/{id}/output-label?format=png");
        using var badFormat = await client.GetAtAsync($"{Orders}/{id}/output-label?format=pdf");
        using var cancelled = await client.PostAsJsonAsync($"{Orders}/{id}/cancel", new { reason = "No" });
        var completed = await Post(client, $"{Orders}/{id}/complete", HttpStatusCode.OK);
        var closed = await Post(client, $"{Orders}/{id}/close", HttpStatusCode.OK);
        var transactions = await Read(client, $"{Orders}/{id}/transactions");
        var costs = await Read(client, $"{Orders}/{id}/cost-rollup");
        var list = await Read(client, $"{Orders}?status=closed&mfg_item_id={shop.Product}&search=FG");
        var shown = await Read(client, $"{Orders}/{id}");

        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.All(
            new[] { early, over, foreign, again, tooMany, noLot, badFormat, cancelled },
            response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(HttpStatusCode.NotFound, missingOperation.StatusCode);
        Assert.Equal("in_progress", started.GetProperty("status").GetString());
        Assert.Equal(20m, line.GetProperty("reserved_quantity").GetDecimal());
        Assert.Equal(1.5m, capacity.EnumerateArray().Sum(d => d.GetProperty("load_hours").GetDecimal()));
        Assert.Equal(HttpStatusCode.Created, issued.StatusCode);
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.OK), (confirmed.StatusCode, replayed.StatusCode));
        Assert.Equal(HttpStatusCode.Created, received.StatusCode);
        Assert.StartsWith("]C10104006381333931", svg.GetProperty("data").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("<svg", svg.GetProperty("content").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("iVBOR", png.GetProperty("content").GetString(), StringComparison.Ordinal);
        Assert.Equal("completed", completed.GetProperty("status").GetString());
        Assert.Equal(0m, closed.GetProperty("wip_balance").GetDecimal());
        Assert.Equal(2, transactions.GetProperty("material_movements").GetArrayLength());
        Assert.Equal(1, transactions.GetProperty("confirmations").GetArrayLength());
        Assert.True(costs.GetProperty("is_closed").GetBoolean());
        Assert.Equal(10m, costs.GetProperty("elements").GetProperty("material").GetProperty("actual").GetDecimal());
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal(10m, shown.GetProperty("completed_quantity").GetDecimal());
    }

    [Fact]
    public async Task Order_CanBeProducedForAProjectOfTheCompany()
    {
        var shop = await Shop.CreateAsync(factory, "MfgOrderProject");
        var project = await shop.Client.CreateProjectAsync(shop.World, "MFG-P1");

        var created = await Create(shop.Client, Orders, new { mfg_item_id = shop.Product, target_quantity = 3, planned_start_date = Today, planned_end_date = Today, project_id = project });
        using var unknown = await shop.Client.PostAsJsonAsync(Orders, new { mfg_item_id = shop.Product, target_quantity = 3, planned_start_date = Today, planned_end_date = Today, project_id = Guid.NewGuid() });
        var shown = await Read(shop.Client, $"{Orders}/{created.Id()}");

        Assert.Equal(project.ToString(), created.GetProperty("project_id").GetString());
        Assert.Equal(project.ToString(), shown.GetProperty("project_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("project_id");
    }

    [Fact]
    public async Task Order_IsValidated_AndCancelledWhileUnmoved()
    {
        var shop = await Shop.CreateAsync(factory, "MfgOrderRules");
        var client = shop.Client;
        using var invalid = await client.PostAsJsonAsync(Orders, new { mfg_item_id = Guid.NewGuid(), target_quantity = 0, planned_start_date = "2026-02-02", planned_end_date = "2026-02-01", bom_id = Guid.NewGuid(), routing_id = Guid.NewGuid(), project_id = Guid.NewGuid(), sales_order_id = Guid.NewGuid(), warehouse_id = Guid.NewGuid() });
        using var bought = await client.PostAsJsonAsync(Orders, new { mfg_item_id = shop.Raw, target_quantity = 1, planned_start_date = Today, planned_end_date = Today });
        var id = (await Create(client, Orders, shop.OrderBody(1000))).Id();
        using var overloaded = await client.PostAsJsonAsync($"{Orders}/{id}/reschedule", new { planned_start_date = Today, planned_end_date = Today });
        using var forced = await client.PostAsJsonAsync($"{Orders}/{id}/reschedule", new { planned_start_date = Today, planned_end_date = Today, allow_overload = true });
        using var tooEarly = await client.PostAsJsonAsync($"{Orders}/{id}/close", new { });
        using var noReason = await client.PostAsJsonAsync($"{Orders}/{id}/cancel", new { });
        var released = await Post(client, $"{Orders}/{id}/release", HttpStatusCode.OK);
        var cancelled = await Post(client, $"{Orders}/{id}/cancel", HttpStatusCode.OK, new { reason = "Customer" });
        using var twice = await client.PostAsJsonAsync($"{Orders}/{id}/release", new { });
        using var noLabel = await client.GetAtAsync($"{Orders}/{id}/output-label");
        using var missing = await client.GetAtAsync($"{Orders}/{Guid.NewGuid()}");

        Assert.All(
            new[] { invalid, bought, overloaded, tooEarly, noReason, twice, noLabel },
            response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(HttpStatusCode.OK, forced.StatusCode);
        Assert.Equal(500m, released.GetProperty("lines")[0].GetProperty("reserved_quantity").GetDecimal());
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal(0m, cancelled.GetProperty("lines")[0].GetProperty("reserved_quantity").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Execution_RefusesWhatStockAndRoutingDoNotAllow()
    {
        var shop = await Shop.CreateAsync(factory, "MfgOrderErrors");
        var client = shop.Client;
        var unlinked = (await Create(client, Root + "/items", new { item_code = "NS", name = "No stock", item_type = "raw_material", uom = "PCE" })).Id();
        var other = (await Create(client, Root + "/items", new { item_code = "FG2", name = "Other", item_type = "finished_good", uom = "PCE" })).Id();
        using var noBom = await client.PostAsJsonAsync(Orders, new { mfg_item_id = other, target_quantity = 1, planned_start_date = Today, planned_end_date = Today });
        var bom = await Create(client, Root + "/boms", new { mfg_item_id = other, name = "Other", effective_from = "2020-01-01", components = new[] { new { component_item_id = unlinked, quantity_per = 1 } } });
        using var draft = await client.PostAsJsonAsync(Orders, new { mfg_item_id = other, bom_id = bom.Id(), target_quantity = 1, planned_start_date = Today, planned_end_date = Today });
        _ = await Post(client, $"{Root}/boms/{bom.Id()}/activate", HttpStatusCode.OK);
        var foreignRouting = (await Read(client, $"{Root}/routings")).EnumerateArray().First().Id();
        using var wrongRouting = await client.PostAsJsonAsync(Orders, new { mfg_item_id = other, routing_id = foreignRouting, target_quantity = 1, planned_start_date = Today, planned_end_date = Today });
        var blocked = (await Create(client, Orders, new { mfg_item_id = other, target_quantity = 1, planned_start_date = Today, planned_end_date = Today })).Id();
        using var noStockItem = await client.PostAsJsonAsync($"{Orders}/{blocked}/release", new { });

        var id = (await Create(client, Orders, shop.OrderBody(2))).Id();
        var released = await Post(client, $"{Orders}/{id}/release", HttpStatusCode.OK);
        var line = released.GetProperty("lines")[0].Id();
        var confirmations = $"{Orders}/{id}/operations/{released.GetProperty("operations")[0].Id()}/confirmations";
        using var shortStock = await client.PostAsJsonAsync($"{Orders}/{id}/issues", new { allow_over_issue = true, lines = new[] { new { line_id = line, quantity = 10000 } } });
        using var noLines = await client.PostAsJsonAsync($"{Orders}/{id}/issues", new { });
        using var empty = await client.PostAsJsonAsync(confirmations, new { });
        using var negative = await client.PostAsJsonAsync(confirmations, new { run_minutes = -1, scrap_quantity = 1 });
        using var closedPeriod = await client.PostAsJsonAsync(confirmations, new { run_minutes = 1, posting_date = "1999-01-01" });
        using var fewSerials = await client.PostAsJsonAsync($"{Orders}/{id}/receipts", new { quantity = 2, lot_number = "OUT-1", serial_numbers = new[] { "S1" } });
        using var serials = await client.PostAsJsonAsync($"{Orders}/{id}/receipts", new { quantity = 1, lot_number = "OUT-1", serial_numbers = new[] { "S1" } });
        using var duplicate = await client.PostAsJsonAsync($"{Orders}/{id}/receipts", new { quantity = 1, lot_number = "OUT-1", serial_numbers = new[] { "S1" } });

        Assert.All(
            new[] { noBom, draft, wrongRouting, noStockItem, shortStock, noLines, empty, negative, closedPeriod, fewSerials, duplicate },
            response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(HttpStatusCode.Created, serials.StatusCode);
    }

    private static string Date(int days) => DateTime.UtcNow.AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<JsonElement> Create(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> Post(HttpClient client, string url, HttpStatusCode expected, object? body = null)
    {
        using var response = await client.PostAsJsonAsync(url, body ?? new { });
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> Read(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private sealed record Shop(PurchasesWorld World, HttpClient Client, string Raw, string Product, string Center)
    {
        public static async Task<Shop> CreateAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedPurchasesWorldAsync(label);
            var stock = await factory.SeedStockAsync(world.Tenant);
            var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
            var year = DateTime.UtcNow.Year;
            var fiscalYear = await client.CreateFiscalYearAsync(year);
            _ = await client.CreateFiscalPeriodAsync(fiscalYear.Id(), year, DateTime.UtcNow.Month);

            // Both manufacturing items move the lot-tracked stock item that has stock and an EAN-13.
            var raw = (await Create(client, $"{Root}/items", new { item_code = "RM", name = "Raw", item_type = "raw_material", uom = "PCE", standard_cost = 8, stock_item_id = stock.ItemA })).Id();
            var product = (await Create(client, $"{Root}/items", new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE", stock_item_id = stock.ItemA })).Id();
            var center = (await Create(client, $"{Root}/work-centers", new { work_center_code = "WC", name = "Center", hourly_cost_rate = 20, hourly_overhead_rate = 10, capacity_hours_per_day = 8 })).Id();
            var bom = await Create(client, $"{Root}/boms", new { mfg_item_id = product, name = "Bill", effective_from = "2020-01-01", components = new[] { new { component_item_id = raw, quantity_per = 2 } } });
            _ = await Post(client, $"{Root}/boms/{bom.Id()}/activate", HttpStatusCode.OK);
            _ = await Create(client, $"{Root}/routings", new { mfg_item_id = product, name = "Route", operations = new[] { new { operation_code = "CUT", name = "Cut", work_center_id = center, setup_time_minutes = 30, run_time_minutes_per_unit = 6 } } });
            return new Shop(world, client, raw, product, center);
        }

        public object OrderBody(decimal quantity) => new { mfg_item_id = Product, target_quantity = quantity, planned_start_date = Today, planned_end_date = Today };
    }
}
