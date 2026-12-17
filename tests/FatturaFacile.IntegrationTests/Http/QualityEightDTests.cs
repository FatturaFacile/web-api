// <copyright file="QualityEightDTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>8D investigations of the quality module and the inspection hooks of receiving, picking and production, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityEightDTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const HttpStatusCode Invalid = HttpStatusCode.UnprocessableEntity;

    /// <summary>A critical NCR is investigated through the eight disciplines and closed by the verification.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EightD_WalksTheDisciplines_AndClosesTheCriticalNcr()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("EightD");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var owner = (await factory.InGlobalScopeAsync(ctx => ctx.Users.IgnoreQueryFilters().SingleAsync(u => u.Email == world.OwnerEmail))).Id;
        var ncr = (await client.QualityAsync(HttpMethod.Post, "ncrs", HttpStatusCode.Created, new { title = "Broken", source_type = "internal_production", severity = "critical", quantity = 1 })).Id();
        var second = (await client.QualityAsync(HttpMethod.Post, "ncrs", HttpStatusCode.Created, new { title = "Bent", source_type = "internal_production", severity = "minor", quantity = 1 })).Id();

        await client.QualityAsync(HttpMethod.Post, "eight-d", Invalid, new { title = "No NCR" });
        var opened = await client.QualityAsync(HttpMethod.Post, "eight-d", HttpStatusCode.Created, new { title = "Breakage", ncr_ids = new[] { ncr }, lead_owner_id = owner, team_member_ids = new[] { owner } });
        var id = opened.Id();
        Assert.Equal("d1", opened.GetProperty("current_discipline").GetString());
        Assert.Equal(1, opened.GetProperty("team_member_ids").GetArrayLength());
        var linked = await client.QualityAsync(HttpMethod.Post, $"eight-d/{id}/ncrs", HttpStatusCode.OK, new { ncr_id = second });
        Assert.Equal(2, linked.GetProperty("ncrs").GetArrayLength());

        await client.QualityAsync(HttpMethod.Post, $"eight-d/{id}/verify", Invalid, new { outcome = "effective" });
        await AdvanceAsync("d2");
        await client.QualityAsync(HttpMethod.Put, $"eight-d/{id}", HttpStatusCode.OK, new { problem_description = new { what = "Cracks", how_many = "4" } });
        await AdvanceAsync("d3");
        await client.QualityAsync(HttpMethod.Post, $"eight-d/{id}/advance", Invalid);
        var containment = await AddAsync("containment", "Sort the stock");
        await client.QualityAsync(HttpMethod.Put, $"eight-d/{id}/actions/{containment}", HttpStatusCode.OK, new { status = "completed" });
        await AdvanceAsync("d4");
        await client.QualityAsync(HttpMethod.Put, $"eight-d/{id}", HttpStatusCode.OK, new { five_whys = new[] { new { why = "Why?", answer = "Too hot" } }, ishikawa = new { machine = new[] { "Oven" } }, root_cause_summary = "Oven drift" });
        await AdvanceAsync("d5");
        var corrective = await AddAsync("corrective", "Calibrate the oven");
        await AdvanceAsync("d6");
        await client.QualityAsync(HttpMethod.Put, $"eight-d/{id}/actions/{corrective}", HttpStatusCode.OK, new { status = "completed" });
        await client.QualityAsync(HttpMethod.Post, $"eight-d/{id}/advance", Invalid);
        await client.QualityAsync(HttpMethod.Put, $"eight-d/{id}", HttpStatusCode.OK, new { validation_notes = "Measured" });
        await AdvanceAsync("d7");
        var preventive = await AddAsync("preventive", "Monthly check");
        var dropped = await AddAsync("preventive", "Never mind");
        var removed = await client.QualityAsync(HttpMethod.Delete, $"eight-d/{id}/actions/{dropped}", HttpStatusCode.OK);
        Assert.Equal(3, removed.GetProperty("actions").GetArrayLength());
        await client.QualityAsync(HttpMethod.Put, $"eight-d/{id}/actions/{preventive}", HttpStatusCode.OK, new { status = "completed", evidence_notes = "Scheduled" });
        await client.QualityAsync(HttpMethod.Post, $"eight-d/{id}/advance", Invalid);
        await client.QualityAsync(HttpMethod.Put, $"eight-d/{id}", HttpStatusCode.OK, new { effectiveness_check_date = "2030-01-01", systemic_notes = "FMEA updated" });
        await AdvanceAsync("d8");

        var listed = await client.QualityAsync(HttpMethod.Get, $"eight-d?status=in_progress&discipline=d8&lead_owner_id={owner}&ncr_id={ncr}", HttpStatusCode.OK);
        Assert.Equal(1, listed.GetArrayLength());
        var detail = await client.QualityAsync(HttpMethod.Get, $"ncrs/{ncr}", HttpStatusCode.OK);
        Assert.Equal("d8", detail.GetProperty("eight_d")[0].GetProperty("current_discipline").GetString());

        var closed = await client.QualityAsync(HttpMethod.Post, $"eight-d/{id}/verify", HttpStatusCode.OK, new { outcome = "effective", notes = "No recurrence" });
        Assert.Equal("closed", closed.GetProperty("status").GetString());
        Assert.Equal("effective", closed.GetProperty("verification_outcome").GetString());
        Assert.NotEqual(JsonValueKind.Null, closed.GetProperty("signed_off_by").ValueKind);
        Assert.Equal("closed", (await client.QualityAsync(HttpMethod.Get, $"ncrs/{ncr}", HttpStatusCode.OK)).GetProperty("status").GetString());
        Assert.Equal(1, (await client.QualityAsync(HttpMethod.Get, "eight-d?status=closed", HttpStatusCode.OK)).GetArrayLength());
        var copq = await client.QualityAsync(HttpMethod.Get, "copq-analytics", HttpStatusCode.OK);
        Assert.Equal(0, copq.GetProperty("kpis").GetProperty("active_8d").GetInt32());
        await client.QualityAsync(HttpMethod.Get, $"eight-d/{Guid.NewGuid()}", HttpStatusCode.NotFound);

        async Task AdvanceAsync(string expected)
        {
            var moved = await client.QualityAsync(HttpMethod.Post, $"eight-d/{id}/advance", HttpStatusCode.OK);
            Assert.Equal(expected, moved.GetProperty("current_discipline").GetString());
        }

        async Task<string> AddAsync(string kind, string description)
        {
            var saved = await client.QualityAsync(HttpMethod.Post, $"eight-d/{id}/actions", HttpStatusCode.OK, new { kind, description });
            return saved.GetProperty("actions").EnumerateArray().Single(x => string.Equals(x.GetProperty("description").GetString(), description, StringComparison.Ordinal)).Id();
        }
    }

    /// <summary>A mandatory inbound plan sends the goods to quality control and opens the inspection when they are received.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task GoodsReceipt_OpensTheMandatoryInboundInspection()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("HookIn");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddQualityProductAsync(world.Tenant);
        await factory.LinkItemToProductAsync(world.LotItem, product);
        await PlanAsync(client, product, "inbound_goods_receipt");

        var (_, receipt) = await factory.ReceiveLotAsync(client, world, "HOOK-1");

        var listed = await client.QualityAsync(HttpMethod.Get, "inspections", HttpStatusCode.OK);
        var inspection = Assert.Single(listed.EnumerateArray().ToList());
        Assert.Equal(receipt.ToString(), inspection.GetProperty("source_id").GetString());
        Assert.Equal("HOOK-1", inspection.GetProperty("lot_code").GetString());
    }

    /// <summary>A production confirmation and the completion of the order open their inspections.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Production_OpensInProcessAndFinalInspections()
    {
        const string Manufacturing = "/api/v1/manufacturing";
        var world = await factory.SeedInventoryWorldAsync("HookMfg");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = DateTime.UtcNow.Year;
        var fiscalYear = await client.CreateFiscalYearAsync(year);
        _ = await client.CreateFiscalPeriodAsync(fiscalYear.Id(), year, DateTime.UtcNow.Month);
        var product = await factory.AddQualityProductAsync(world.Tenant);
        await PlanAsync(client, product, "in_process_routing_operation");
        await PlanAsync(client, product, "final_production_output");
        var raw = (await SendAsync("items", new { item_code = "RM", name = "Raw", item_type = "raw_material", uom = "PCE", standard_cost = 8, stock_item_id = stock.ItemA })).Id();
        var good = (await SendAsync("items", new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE", stock_item_id = stock.ItemA })).Id();
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.Set<ManufacturingItem>().IgnoreQueryFilters().SingleAsync(i => i.Id == Guid.Parse(good));
            item.ProductId = product;
            return await ctx.SaveChangesAsync();
        });
        var center = (await SendAsync("work-centers", new { work_center_code = "WC", name = "Center", hourly_cost_rate = 20, hourly_overhead_rate = 10, capacity_hours_per_day = 8 })).Id();
        var bom = await SendAsync("boms", new { mfg_item_id = good, name = "Bill", effective_from = "2020-01-01", components = new[] { new { component_item_id = raw, quantity_per = 2 } } });
        _ = await SendAsync($"boms/{bom.Id()}/activate", new { });
        _ = await SendAsync("routings", new { mfg_item_id = good, name = "Route", operations = new[] { new { operation_code = "CUT", name = "Cut", work_center_id = center, setup_time_minutes = 30, run_time_minutes_per_unit = 6 } } });
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var order = (await SendAsync("production-orders", new { mfg_item_id = good, target_quantity = 2, planned_start_date = today, planned_end_date = today })).Id();
        var released = await SendAsync($"production-orders/{order}/release", new { });
        _ = await SendAsync($"production-orders/{order}/start", new { });

        _ = await SendAsync($"production-orders/{order}/operations/{released.GetProperty("operations")[0].Id()}/confirmations", new { run_minutes = 12, good_quantity = 2, is_final = true });
        Assert.Equal(1, (await client.QualityAsync(HttpMethod.Get, "inspections", HttpStatusCode.OK)).GetArrayLength());

        async Task<JsonElement> SendAsync(string path, object body)
        {
            using var response = await client.PostAsJsonAsync($"{Manufacturing}/{path}", body);
            var json = await response.ReadJsonAsync();
            Assert.True(response.IsSuccessStatusCode, json.ToString());
            return json.GetProperty("data").Clone();
        }
    }

    /// <summary>A pick list waits for its pre-shipment inspection before it ships.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Shipment_IsRefusedUntilThePreShipmentInspectionIsConceded()
    {
        const string Waves = "/api/v1/inventory/pick-waves";
        const string Lists = "/api/v1/inventory/pick-lists";
        var world = await factory.SeedInventoryWorldAsync("HookShip");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Ship Customer SA");
        var product = await factory.AddQualityProductAsync(world.Tenant);
        await factory.LinkItemToProductAsync(stock.ItemA, product);
        var staging = await factory.AddTypedBinAsync(world.Tenant, stock.Bin, "staging");
        _ = await factory.AddTypedBinAsync(world.Tenant, stock.Bin, "shipping");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await PlanAsync(client, product, "pre_shipment");
        var (order, _) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (product, 2m));
        await factory.ConfirmOrderAsync(order);
        using var released = await client.PostAsJsonAsync(Waves, new { warehouse_id = stock.Warehouse, staging_bin_id = staging, sales_order_ids = new[] { order } });
        var list = (await client.PickWaveAsync(await released.DataAsync()))[0];

        using var refused = await client.PostAsJsonAsync($"{Lists}/{list}/ship", new { });
        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        var inspection = Assert.Single((await client.QualityAsync(HttpMethod.Get, "inspections", HttpStatusCode.OK)).EnumerateArray().ToList()).Id();
        var parameter = plan.GetProperty("parameters")[0].Id();
        await client.QualityAsync(HttpMethod.Post, $"inspections/{inspection}/measurements", HttpStatusCode.OK, new { complete = true, measurements = new[] { new { parameter_id = parameter, passed = false } } });
        await client.QualityAsync(HttpMethod.Post, $"inspections/{inspection}/concede", HttpStatusCode.OK, new { concession_notes = "Cosmetic only" });
        using var shipped = await client.PostAsJsonAsync($"{Lists}/{list}/ship", new { });
        Assert.Equal(HttpStatusCode.Created, shipped.StatusCode);
    }

    private static Task<JsonElement> PlanAsync(HttpClient client, Guid product, string stage) =>
        client.QualityAsync(HttpMethod.Post, "control-plans", HttpStatusCode.Created, new
        {
            code = "HK-" + stage,
            name = stage,
            product_id = product,
            trigger_stage = stage,
            sampling_method = "every_unit",
            is_mandatory = true,
            parameters = new[] { new { name = "Look", check_type = "pass_fail_visual" } },
        });
}
