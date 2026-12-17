// <copyright file="ManufacturingShopControlTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Subcontracting, production quality and OEE of manufacturing.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingShopControlTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/manufacturing";
    private const string Orders = Root + "/production-orders";
    private const string Subcontracts = Root + "/subcontract-orders";
    private const string Quality = Root + "/quality";
    private const string Oee = Root + "/oee";

    private static string Today => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Fact]
    public async Task Subcontracting_SendsReceivesAndCancels_WithStockAndCosts()
    {
        var shop = await Shop.CreateAsync(factory, "MfgSubcontract");
        var client = shop.Client;
        var send = $"{Orders}/{shop.Order}/subcontract-orders";

        await Fails(client, send, new { });
        await Fails(client, send, shop.Dispatch(11, 2));
        await Fails(client, send, new { production_order_operation_id = Guid.NewGuid(), subcontractor_contact_id = shop.Vendor, subcontract_warehouse_id = shop.Away, quantity = 1 });
        await Fails(client, send, new { production_order_operation_id = shop.Operation, subcontractor_contact_id = Guid.NewGuid(), subcontract_warehouse_id = Guid.NewGuid(), source_warehouse_id = Guid.NewGuid(), quantity = 1 });
        var first = (await Post(client, send, HttpStatusCode.Created, shop.Dispatch(4, 8))).Id();
        await Fails(client, send, shop.Dispatch(7, 2));
        await Fails(client, $"{Orders}/{shop.Order}/complete", new { });
        await Fails(client, $"{Orders}/{shop.Order}/cancel", new { reason = "stop" });
        var listed = await Read(client, $"{Subcontracts}?status=sent&production_order_id={shop.Order}");
        var shown = await Read(client, $"{Subcontracts}/{first}");
        using var missing = await client.GetAsync(new Uri($"{Subcontracts}/{Guid.NewGuid()}", UriKind.Relative));

        var partial = await Post(client, $"{Subcontracts}/{first}/receive", HttpStatusCode.OK, new { good_quantity = 1, scrap_quantity = 1 });
        await Fails(client, $"{Subcontracts}/{first}/cancel", new { });
        await Fails(client, $"{Subcontracts}/{first}/receive", new { good_quantity = 5 });
        var done = await Post(client, $"{Subcontracts}/{first}/receive", HttpStatusCode.OK, new { good_quantity = 2 });
        await Fails(client, $"{Subcontracts}/{first}/receive", new { good_quantity = 1 });

        var second = (await Post(client, send, HttpStatusCode.Created, shop.Dispatch(2, 4))).Id();
        var cancelled = await Post(client, $"{Subcontracts}/{second}/cancel", HttpStatusCode.OK, new { });
        var order = await Read(client, $"{Orders}/{shop.Order}");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(first, Assert.Single(listed.EnumerateArray()).Id());
        Assert.Equal(8m, shown.GetProperty("lines")[0].GetProperty("quantity_sent").GetDecimal());
        Assert.Equal("partially_received", partial.GetProperty("status").GetString());
        Assert.Equal("received", done.GetProperty("status").GetString());
        Assert.Equal(9m, done.GetProperty("total_cost").GetDecimal());
        Assert.Equal(8m, done.GetProperty("lines")[0].GetProperty("quantity_consumed").GetDecimal());
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal(4m, cancelled.GetProperty("lines")[0].GetProperty("quantity_returned").GetDecimal());
        Assert.Equal(9m, order.GetProperty("actual_subcontract_cost").GetDecimal());
        Assert.Equal(16m, order.GetProperty("actual_material_cost").GetDecimal());
        Assert.Equal(3m, order.GetProperty("operations")[0].GetProperty("completed_quantity").GetDecimal());
    }

    [Fact]
    public async Task Quality_PlansInspectionsAndNonConformances_AreRecorded()
    {
        var shop = await Shop.CreateAsync(factory, "MfgShopQuality");
        var client = shop.Client;
        var width = new { characteristic_name = "Width", min_tolerance = 1, max_tolerance = 2, is_critical = true };
        var plan = await Post(client, $"{Quality}/plans", HttpStatusCode.Created, new { plan_code = "P1", name = "Plan", inspection_type = "final", mfg_item_id = shop.Product, characteristics = new[] { width } });
        await Fails(client, $"{Quality}/plans", new { plan_code = "P1", mfg_item_id = Guid.NewGuid(), characteristics = new[] { new { min_tolerance = 3, max_tolerance = 2 } } });
        var plans = await Read(client, $"{Quality}/plans");
        var characteristic = plan.GetProperty("characteristics")[0].Id();

        await Fails(client, $"{Quality}/inspections", new { inspection_point = "operation" });
        await Fails(client, $"{Quality}/inspections", new { quality_plan_id = plan.Id(), inspection_point = "operation", production_order_id = shop.Order, production_order_operation_id = Guid.NewGuid() });
        await Fails(client, $"{Quality}/inspections", new { quality_plan_id = plan.Id(), inspection_point = "receipt", production_order_id = shop.Order, material_movement_id = Guid.NewGuid() });
        await Fails(client, $"{Quality}/inspections", new { quality_plan_id = plan.Id(), inspection_point = "final", characteristic_results = new[] { new { characteristic_id = Guid.NewGuid(), measured_value = 1 } } });
        await Fails(client, $"{Quality}/inspections", new { quality_plan_id = plan.Id(), inspection_point = "final", quantity_inspected = 1, quantity_rejected = 2 });
        var passed = await Post(client, $"{Quality}/inspections", HttpStatusCode.Created, new { quality_plan_id = plan.Id(), inspection_point = "final", quantity_inspected = 5 });
        var failed = await Post(client, $"{Quality}/inspections", HttpStatusCode.Created, new { quality_plan_id = plan.Id(), inspection_point = "operation", production_order_id = shop.Order, production_order_operation_id = shop.Operation, quantity_inspected = 5, characteristic_results = new[] { new { characteristic_id = characteristic, measured_value = 3 } } });
        var listed = await Read(client, $"{Quality}/inspections?status=failed&inspection_point=operation&production_order_id={shop.Order}");

        var raised = await Post(client, $"{Quality}/non-conformances", HttpStatusCode.Created, new { severity = "minor", defect_type = "scratch", description = "Scratch", production_order_id = shop.Order });
        await Fails(client, $"{Quality}/non-conformances", new { production_order_id = Guid.NewGuid(), mfg_item_id = Guid.NewGuid() });
        var minor = await Read(client, $"{Quality}/non-conformances?severity=minor&status=open");
        var resolve = $"{Quality}/non-conformances/{raised.Id()}/resolve";
        await Fails(client, resolve, new { disposition = "ignore" });
        var closed = await Post(client, resolve, HttpStatusCode.OK, new { disposition = "rework", corrective_action = "Polish" });
        await Fails(client, resolve, new { disposition = "rework", corrective_action = "Polish" });
        using var missing = await client.PostAsJsonAsync($"{Quality}/non-conformances/{Guid.NewGuid()}/resolve", new { disposition = "scrap", corrective_action = "None" });

        Assert.Single(plans.EnumerateArray());
        Assert.Equal("passed", passed.GetProperty("status").GetString());
        Assert.Equal("failed", failed.GetProperty("status").GetString());
        Assert.Equal(5m, failed.GetProperty("quantity_rejected").GetDecimal());
        Assert.Equal("critical", failed.GetProperty("non_conformances")[0].GetProperty("severity").GetString());
        Assert.Equal(failed.Id(), Assert.Single(listed.EnumerateArray()).Id());
        Assert.Single(minor.EnumerateArray());
        Assert.Equal("closed", closed.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Oee_IsComputedFromTheLogs_AroundTheClockAndOnACalendar()
    {
        var shop = await Shop.CreateAsync(factory, "MfgOee");
        var client = shop.Client;
        var machine = (await Post(client, $"{Root}/machines", HttpStatusCode.Created, new { machine_code = "M1", name = "Press", work_center_id = shop.Center, ideal_cycle_time_seconds_per_unit = 60 })).Id();
        var log = new { work_center_id = shop.Center, machine_center_id = machine, period_start = Today + "T08:00:00Z", period_end = Today + "T12:00:00Z", unplanned_downtime_minutes = 30, good_units = 100, scrap_units = 5, loss_category = "minor_stops" };
        _ = await Post(client, $"{Oee}/logs", HttpStatusCode.Created, log);
        await Fails(client, $"{Oee}/logs", new { work_center_id = Guid.NewGuid(), machine_center_id = Guid.NewGuid(), period_start = Today, period_end = Today, source = "x" });
        var window = $"from_datetime={Today}T00:00:00Z&to_datetime={Today}T23:00:00Z";

        var summary = await Read(client, $"{Oee}/summary?work_center_id={shop.Center}&{window}");
        var hours = await Read(client, $"{Oee}/timeseries?machine_center_id={machine}&{window}&granularity=real_time");
        using var empty = await client.GetAsync(new Uri($"{Oee}/summary", UriKind.Relative));
        using var unknown = await client.GetAsync(new Uri($"{Oee}/summary?work_center_id={Guid.NewGuid()}&machine_center_id=x&{window}&granularity=yearly", UriKind.Relative));

        var shift = new { day_of_week = 1, shift_code = "A", start_time = "08:00", end_time = "16:00" };
        var calendar = (await Post(client, $"{Root}/working-calendars", HttpStatusCode.Created, new { code = "IT", name = "Italy", timezone = "Europe/Rome", country_code = "IT", shifts = new[] { shift } })).Id();
        using var assigned = await client.PutAsJsonAsync($"{Root}/work-centers/{shop.Center}", new { working_calendar_id = calendar });
        var range = $"work_center_id={shop.Center}&from_datetime=2026-01-01T00:00:00Z&to_datetime=2026-02-15T00:00:00Z";
        var shifts = await Read(client, $"{Oee}/timeseries?{range}&granularity=shift");
        var weeks = await Read(client, $"{Oee}/timeseries?{range}&granularity=weekly");
        var months = await Read(client, $"{Oee}/timeseries?{range}&granularity=monthly");
        var days = await Read(client, $"{Oee}/timeseries?{range}");

        Assert.Equal(97.83m, summary.GetProperty("summary").GetProperty("availability_percent").GetDecimal());
        Assert.Equal(30m, summary.GetProperty("six_big_losses").GetProperty("minor_stops").GetProperty("minutes").GetDecimal());
        Assert.False(summary.TryGetProperty("series", out _));
        Assert.Equal(23, hours.GetProperty("series").GetArrayLength());
        Assert.Equal("never", hours.GetProperty("machines")[0].GetProperty("telemetry_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, assigned.StatusCode);
        Assert.Equal(shifts.GetProperty("series").GetArrayLength() * 480, shifts.GetProperty("summary").GetProperty("scheduled_minutes").GetInt32());
        Assert.Equal(7, weeks.GetProperty("series").GetArrayLength());
        Assert.Equal(2, months.GetProperty("series").GetArrayLength());
        Assert.Equal("daily", days.GetProperty("granularity").GetString());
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

    private static async Task<JsonElement> Read(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{url}: {json}");
        return json.GetProperty("data").Clone();
    }

    private sealed record Shop(HttpClient Client, string Product, string Center, string Order, string Operation, string Line, Guid Vendor, Guid Away)
    {
        public static async Task<Shop> CreateAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedInventoryWorldAsync(label);
            var stock = await factory.SeedStockAsync(world.Tenant);
            var away = await factory.AddPlainWarehouseAsync(world.Tenant, "SUB-" + Guid.NewGuid().ToString("N")[..6]);
            var vendor = await factory.InGlobalScopeAsync(async ctx =>
            {
                var contact = new Contact(ContactTypes.Supplier, "IT");
                contact.SetLegalProfile(LegalTypes.Company, "Subcontractor", null, null);
                contact.AssignTenant(world.Tenant);
                _ = ctx.Add(contact);
                _ = await ctx.SaveChangesAsync();
                return contact.Id;
            });
            var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
            var year = DateTime.UtcNow.Year;
            var fiscalYear = await client.CreateFiscalYearAsync(year);
            _ = await client.CreateFiscalPeriodAsync(fiscalYear.Id(), year, DateTime.UtcNow.Month);

            // Both manufacturing items move the lot-tracked stock item that has stock.
            var raw = (await Post(client, $"{Root}/items", HttpStatusCode.Created, new { item_code = "RM", name = "Raw", item_type = "raw_material", uom = "PCE", standard_cost = 8, stock_item_id = stock.ItemA })).Id();
            var product = (await Post(client, $"{Root}/items", HttpStatusCode.Created, new { item_code = "FG", name = "Good", item_type = "finished_good", uom = "PCE", stock_item_id = stock.ItemA })).Id();
            var center = (await Post(client, $"{Root}/work-centers", HttpStatusCode.Created, new { work_center_code = "WC", name = "Center", capacity_hours_per_day = 8 })).Id();
            var bom = await Post(client, $"{Root}/boms", HttpStatusCode.Created, new { mfg_item_id = product, name = "Bill", effective_from = "2020-01-01", components = new[] { new { component_item_id = raw, quantity_per = 2 } } });
            _ = await Post(client, $"{Root}/boms/{bom.Id()}/activate", HttpStatusCode.OK, new { });
            var step = new { operation_code = "EXT", name = "Coat", work_center_id = center, operation_type = "external_subcontracting", subcontract_unit_cost = 3, subcontractor_contact_id = vendor, run_time_minutes_per_unit = 6 };
            _ = await Post(client, $"{Root}/routings", HttpStatusCode.Created, new { mfg_item_id = product, name = "Route", operations = new[] { step } });
            var order = (await Post(client, Orders, HttpStatusCode.Created, new { mfg_item_id = product, target_quantity = 10, planned_start_date = Today, planned_end_date = Today })).Id();
            var released = await Post(client, $"{Orders}/{order}/release", HttpStatusCode.OK, new { });
            return new Shop(client, product, center, order, released.GetProperty("operations")[0].Id(), released.GetProperty("lines")[0].Id(), vendor, away);
        }

        public object Dispatch(decimal quantity, decimal components) => new
        {
            production_order_operation_id = Operation,
            subcontractor_contact_id = Vendor,
            subcontract_warehouse_id = Away,
            quantity,
            components = new[] { new { line_id = Line, quantity = components } },
        };
    }
}
