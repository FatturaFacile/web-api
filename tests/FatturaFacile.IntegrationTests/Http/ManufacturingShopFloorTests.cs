// <copyright file="ManufacturingShopFloorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The MES operator board and the shop floor job cards.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingShopFloorTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/manufacturing";
    private const string Orders = Root + "/production-orders";
    private const string Mes = Root + "/mes";
    private const string Cards = Root + "/shop-floor/executions";

    private static string Today => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Fact]
    public async Task OperatorBoard_RunsAPhaseFromTakeOverToClose()
    {
        var floor = await Floor.CreateAsync(factory, "MesBoard");
        var client = floor.Client;
        var board = $"{Mes}/board?work_center_id={floor.Center}";

        var before = await Read(client, board);
        await FailsGet(client, $"{Mes}/board");
        await FailsGet(client, $"{Mes}/board?work_center_id={Guid.NewGuid()}&operator_id={Guid.NewGuid()}");
        await Fails(client, $"{Mes}/phases/take-over", new { });
        await Fails(client, $"{Mes}/phases/take-over", new { idempotency_key = "take-000", production_order_operation_id = Guid.NewGuid(), operator_id = Guid.NewGuid(), machine_id = Guid.NewGuid() });

        var take = new { idempotency_key = "take-0001", production_order_operation_id = floor.Operation, operator_id = floor.Operator };
        var taken = await Post(client, $"{Mes}/phases/take-over", HttpStatusCode.OK, take);
        var replayed = await Post(client, $"{Mes}/phases/take-over", HttpStatusCode.OK, take);
        var phase = $"{Mes}/phases/{taken.Id()}";
        await Fails(client, $"{phase}/start-setup", new { idempotency_key = "take-0001" });
        await Fails(client, $"{phase}/start-setup", new { idempotency_key = "setup-001", expected_version = 9 });
        await Fails(client, $"{phase}/resume", new { idempotency_key = "resume-000" });
        await Fails(client, Cards, new { production_order_operation_id = floor.Operation });

        _ = await Post(client, $"{phase}/start-setup", HttpStatusCode.OK, new { idempotency_key = "setup-001", expected_version = 1 });
        await Fails(client, $"{phase}/start-production", new { idempotency_key = "run-00000", occurred_at = "2000-01-01T00:00:00Z" });
        await Fails(client, $"{phase}/start-production", new { idempotency_key = "run-00000", machine_mode = "asleep" });
        _ = await Post(client, $"{phase}/start-production", HttpStatusCode.OK, new { idempotency_key = "run-00001" });
        await Fails(client, $"{phase}/start-production", new { idempotency_key = "run-00002", machine_mode = "attended" });
        await Fails(client, $"{phase}/suspend", new { idempotency_key = "stop-0000" });
        _ = await Post(client, $"{phase}/suspend", HttpStatusCode.OK, new { idempotency_key = "stop-0001", reason = "tool_change" });
        _ = await Post(client, $"{phase}/resume", HttpStatusCode.OK, new { idempotency_key = "resume-001" });

        await Fails(client, $"{phase}/material-consumptions", new { idempotency_key = "use-00000", mfg_item_id = floor.Component, quantity = 2 });
        await Fails(client, $"{phase}/material-consumptions", new { idempotency_key = "use-00000", mfg_item_id = floor.Component, quantity = 2, lot_code = "?" });
        await Fails(client, $"{phase}/material-consumptions", new { idempotency_key = "use-00000", mfg_item_id = floor.Component, quantity = 2, lot_code = "NOPE" });
        await Fails(client, $"{phase}/material-consumptions", new { idempotency_key = "use-00000", mfg_item_id = floor.Component, quantity = 99, lot_code = floor.Lot });
        await Fails(client, $"{phase}/material-consumptions", new { idempotency_key = "use-00000", mfg_item_id = floor.Product, quantity = 1, lot_code = floor.Lot });
        var consumed = await Post(client, $"{phase}/material-consumptions", HttpStatusCode.OK, new { idempotency_key = "use-00001", mfg_item_id = floor.Component, quantity = 2, lot_code = floor.Lot });

        await Fails(client, $"{phase}/declarations", new { idempotency_key = "made-0000", good_quantity = "0" });
        await Fails(client, $"{phase}/declarations", new { idempotency_key = "made-0000", good_quantity = "1", scrap_quantity = "1" });
        var declared = await Post(client, $"{phase}/declarations", HttpStatusCode.OK, new { idempotency_key = "made-0001", good_quantity = "3", scrap_quantity = "1", defect_reason = "tool_wear" });
        var trace = await Read(client, $"{phase}/traceability");
        var closed = await Post(client, $"{phase}/close", HttpStatusCode.OK, new { idempotency_key = "close-001" });
        var after = await Read(client, board);
        var order = await Read(client, $"{Orders}/{floor.Order}");
        using var missing = await client.GetAtAsync($"{Mes}/phases/{Guid.NewGuid()}/traceability");

        Assert.Equal(1, before.GetProperty("available").GetArrayLength());
        Assert.Equal(taken.Id(), replayed.Id());
        Assert.Equal("closed", closed.GetProperty("status").GetString());
        Assert.Equal("2.0000", consumed.GetProperty("components")[0].GetProperty("consumed_quantity").GetString());
        Assert.Equal("3.0000", declared.GetProperty("declared").GetProperty("good_quantity").GetString());
        Assert.Equal(1, trace.GetProperty("scraps").GetArrayLength());
        Assert.Equal(1, trace.GetProperty("materials").GetArrayLength());
        Assert.Equal(0, after.GetProperty("phases").GetArrayLength());
        Assert.Equal(3m, order.GetProperty("operations")[0].GetProperty("completed_quantity").GetDecimal());

        // Four pieces need eight components: two were registered on the board, six are backflushed.
        Assert.Equal(8m, order.GetProperty("lines")[0].GetProperty("issued_quantity").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task JobCards_RecordDowntimeAndConfirmTheOperation()
    {
        var floor = await Floor.CreateAsync(factory, "MesCards");
        var client = floor.Client;

        await Fails(client, Cards, new { });
        await Fails(client, Cards, new { production_order_operation_id = Guid.NewGuid(), operator_id = Guid.NewGuid(), machine_id = Guid.NewGuid() });
        var card = (await Post(client, Cards, HttpStatusCode.Created, new { production_order_operation_id = floor.Operation, operator_id = floor.Operator })).Id();
        await Fails(client, $"{Mes}/phases/take-over", new { idempotency_key = "take-0002", production_order_operation_id = floor.Operation, operator_id = floor.Operator });
        await Fails(client, $"{Cards}/{card}/downtime", new { downtime_minutes = 0 });
        _ = await Post(client, $"{Cards}/{card}/downtime", HttpStatusCode.OK, new { downtime_minutes = 5, reason = "Jam" });
        var stopped = await Post(client, $"{Cards}/{card}/downtime", HttpStatusCode.OK, new { downtime_minutes = 2.5, reason = "Tool" });
        await Fails(client, $"{Cards}/{card}/complete", new { });
        var done = await Post(client, $"{Cards}/{card}/complete", HttpStatusCode.OK, new { good_units = 4, scrap_units = 1, scrap_reason = "Burr", is_final = true });
        await Fails(client, $"{Cards}/{card}/complete", new { good_units = 1 });
        await Fails(client, $"{Cards}/{card}/downtime", new { downtime_minutes = 1, reason = "Late" });
        await Fails(client, Cards, new { production_order_operation_id = floor.Operation });
        var list = await Read(client, $"{Cards}?status=completed&production_order_id={floor.Order}");
        using var missing = await client.PostAsJsonAsync($"{Cards}/{Guid.NewGuid()}/downtime", new { downtime_minutes = 1, reason = "x" });

        Assert.Equal(7.5m, stopped.GetProperty("downtime_minutes").GetDecimal());
        Assert.Equal("completed", done.GetProperty("status").GetString());
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static async Task<JsonElement> Post(HttpClient client, string url, HttpStatusCode expected, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, $"{url}: {json}");
        return json.GetProperty("data").Clone();
    }

    private static async Task Fails(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        Assert.True(response.StatusCode == HttpStatusCode.UnprocessableEntity, $"{url}: {response.StatusCode}");
    }

    private static async Task FailsGet(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        Assert.True(response.StatusCode == HttpStatusCode.UnprocessableEntity, $"{url}: {response.StatusCode}");
    }

    private static async Task<JsonElement> Read(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{url}: {json}");
        return json.GetProperty("data").Clone();
    }

    private sealed record Floor(HttpClient Client, string Component, string Product, string Center, string Order, string Operation, Guid Operator, string Lot)
    {
        public static async Task<Floor> CreateAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedInventoryWorldAsync(label);
            var stock = await factory.SeedStockAsync(world.Tenant);
            var (operatorId, lot) = await factory.InGlobalScopeAsync(async ctx =>
            {
                var member = await ctx.Set<TenantMembership>().FirstAsync(m => m.TenantId == world.Tenant);
                var found = await ctx.StockLots.IgnoreQueryFilters().FirstAsync(l => l.Id == stock.Lot);
                return (member.UserId, found.LotNumber);
            });
            var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
            var year = DateTime.UtcNow.Year;
            var fiscalYear = await client.CreateFiscalYearAsync(year);
            _ = await client.CreateFiscalPeriodAsync(fiscalYear.Id(), year, DateTime.UtcNow.Month);

            var raw = (await Post(client, $"{Root}/items", HttpStatusCode.Created, new { item_code = "RM", name = "Raw", item_type = "raw_material", uom = "PCE", standard_cost = 8, stock_item_id = stock.ItemA })).Id();
            var product = (await Post(client, $"{Root}/items", HttpStatusCode.Created, new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE", stock_item_id = stock.ItemA })).Id();
            var center = (await Post(client, $"{Root}/work-centers", HttpStatusCode.Created, new { work_center_code = "WC", name = "Center", capacity_hours_per_day = 8 })).Id();
            var component = new { component_item_id = raw, quantity_per = 2, issue_method = "backflush", operation_sequence = 10 };
            var bom = await Post(client, $"{Root}/boms", HttpStatusCode.Created, new { mfg_item_id = product, name = "Bill", effective_from = "2020-01-01", components = new[] { component } });
            _ = await Post(client, $"{Root}/boms/{bom.Id()}/activate", HttpStatusCode.OK, new { });
            var step = new { sequence = 10, operation_code = "CUT", name = "Cut", work_center_id = center, operation_type = "internal_machining", run_time_minutes_per_unit = 6 };
            _ = await Post(client, $"{Root}/routings", HttpStatusCode.Created, new { mfg_item_id = product, name = "Route", operations = new[] { step } });
            var order = (await Post(client, Orders, HttpStatusCode.Created, new { mfg_item_id = product, target_quantity = 10, planned_start_date = Today, planned_end_date = Today })).Id();
            var released = await Post(client, $"{Orders}/{order}/release", HttpStatusCode.OK, new { });
            return new Floor(client, raw, product, center, order, released.GetProperty("operations")[0].Id(), operatorId, lot);
        }
    }
}
