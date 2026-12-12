// <copyright file="WmsDashboardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The WMS dashboard: stock alerts, inbound and outbound queues, dock doors, period, validation, access and company isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsDashboardTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Dashboard = "/api/v1/wms/dashboard";

    [Fact]
    public async Task Summary_ReportsTheStockAlerts_TheQueuesAndTheDoors()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdbFull");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedWmsOverviewAsync(world.Tenant);
        _ = await CreateDoorAsync(client, seeded.Warehouse, "D-1", isActive: true);
        _ = await CreateDoorAsync(client, seeded.Warehouse, "D-2", isActive: false);

        using var response = await client.GetAtAsync(Dashboard);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        var alerts = data.GetProperty("stock_alerts");
        var totals = alerts.GetProperty("totals");
        Assert.Equal((3, 2, 1, 1, 2), (totals.GetProperty("low_stock").GetInt32(), totals.GetProperty("critical").GetInt32(), totals.GetProperty("expiring_lots").GetInt32(), totals.GetProperty("expired_lots").GetInt32(), totals.GetProperty("quarantined").GetInt32()));
        var low = alerts.GetProperty("low_stock").EnumerateArray().ToList();
        Assert.Equal(["critical", "critical", "low"], low.Select(r => r.GetProperty("level").GetString()));
        Assert.Equal(["0.0000", "40.0000", "12.0000"], low.Select(r => r.GetProperty("available").GetString()));
        Assert.Equal(("SKU-B", "Overview", "20.0000", "1.0000"), (low[2].GetProperty("sku").GetString(), low[2].GetProperty("warehouse_name").GetString(), low[2].GetProperty("reorder_point").GetString(), low[2].GetProperty("min_stock_level").GetString()));
        var expiring = alerts.GetProperty("expiring_lots").EnumerateArray().ToList();
        Assert.Equal(["LOT-OLD", "LOT-SOON"], expiring.Select(r => r.GetProperty("lot_number").GetString()));
        Assert.Equal([-3, 5], expiring.Select(r => r.GetProperty("days_left").GetInt32()));
        Assert.Equal(["3.0000", "40.0000"], expiring.Select(r => r.GetProperty("quantity").GetString()));
        var quarantined = alerts.GetProperty("quarantined").EnumerateArray().ToList();
        Assert.Equal(["4.0000", "7.0000"], quarantined.Select(q => q.GetProperty("quantity").GetString()!).Order(StringComparer.Ordinal));
        Assert.Contains(quarantined, q => q.GetProperty("reason").ValueKind == JsonValueKind.String && string.Equals(q.GetProperty("lot_number").GetString(), "LOT-HELD", StringComparison.Ordinal) && q.GetProperty("since").ValueKind == JsonValueKind.String);
        Assert.Contains(quarantined, q => q.GetProperty("lot_id").ValueKind == JsonValueKind.Null && string.Equals(q.GetProperty("bins")[0].GetString(), "B2", StringComparison.Ordinal));

        var inbound = data.GetProperty("inbound_queue");
        Assert.Equal((0, 0, 1, 2, 0), (inbound.GetProperty("totals").GetProperty("asns").GetInt32(), inbound.GetProperty("totals").GetProperty("asns_overdue").GetInt32(), inbound.GetProperty("totals").GetProperty("receipts").GetInt32(), inbound.GetProperty("totals").GetProperty("in_transit").GetInt32(), inbound.GetProperty("totals").GetProperty("units_in_transit").GetInt32()));
        Assert.Empty(inbound.GetProperty("asns").EnumerateArray());
        var receipt = inbound.GetProperty("receipts")[0];
        Assert.Equal(("draft", 1), (receipt.GetProperty("status").GetString(), receipt.GetProperty("package_count").GetInt32()));
        var transfers = inbound.GetProperty("in_transit").EnumerateArray().ToList();
        Assert.Equal(["Destination", "Overview"], transfers.Select(t => t.GetProperty("source_warehouse").GetString()));

        var outbound = data.GetProperty("outbound_queue");
        Assert.Equal((1, 0, 0, 0), (outbound.GetProperty("totals").GetProperty("awaiting_wave").GetInt32(), outbound.GetProperty("totals").GetProperty("awaiting_pick").GetInt32(), outbound.GetProperty("totals").GetProperty("awaiting_pack").GetInt32(), outbound.GetProperty("totals").GetProperty("awaiting_ship").GetInt32()));

        var bays = data.GetProperty("dock_bays");
        Assert.Equal((1, 0, 1, 2), (bays.GetProperty("totals").GetProperty("free").GetInt32(), bays.GetProperty("totals").GetProperty("occupied").GetInt32(), bays.GetProperty("totals").GetProperty("blocked").GetInt32(), bays.GetProperty("totals").GetProperty("total").GetInt32()));
        Assert.Equal(["D-1", "D-2"], bays.GetProperty("doors").EnumerateArray().Select(d => d.GetProperty("code").GetString()));
        Assert.Equal(["free", "blocked"], bays.GetProperty("doors").EnumerateArray().Select(d => d.GetProperty("status").GetString()));
        Assert.Equal(JsonValueKind.Null, bays.GetProperty("doors")[0].GetProperty("current").ValueKind);

        var utilization = data.GetProperty("dock_utilization");
        Assert.Equal(("0.00", 1), (utilization.GetProperty("overall_percent").GetString(), utilization.GetProperty("doors").GetArrayLength()));
        Assert.Equal((14, 14), (data.GetProperty("period").GetProperty("days").GetInt32(), data.GetProperty("throughput").GetProperty("per_day").GetArrayLength()));
        Assert.Equal((0, 0, 0, 0), (data.GetProperty("open_tasks").GetProperty("total").GetInt32(), data.GetProperty("pending_recommendations").GetInt32(), data.GetProperty("open_waves").GetInt32(), data.GetProperty("open_cross_docks").GetInt32()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("pick_short_rate_percent").ValueKind);
    }

    [Fact]
    public async Task Summary_KeepsOneWarehouse_AndTheRequestedPeriod()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdbFilter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedWmsOverviewAsync(world.Tenant);
        _ = await CreateDoorAsync(client, seeded.Warehouse, "F-1", isActive: true);
        _ = await CreateDoorAsync(client, seeded.Destination, "F-2", isActive: true);

        using var destination = await client.GetAtAsync($"{Dashboard}?warehouse_id={seeded.Destination}&days=3&operating_hours=8");
        using var main = await client.GetAtAsync($"{Dashboard}?warehouse_id={seeded.Warehouse}");

        var other = await destination.ReportDataAsync();
        Assert.Equal((3, 3), (other.GetProperty("period").GetProperty("days").GetInt32(), other.GetProperty("throughput").GetProperty("per_day").GetArrayLength()));
        Assert.Equal(1, other.GetProperty("stock_alerts").GetProperty("totals").GetProperty("low_stock").GetInt32());
        Assert.Equal(1, other.GetProperty("inbound_queue").GetProperty("totals").GetProperty("in_transit").GetInt32());
        Assert.Equal(["F-2"], other.GetProperty("dock_bays").GetProperty("doors").EnumerateArray().Select(d => d.GetProperty("code").GetString()));
        var first = await main.ReportDataAsync();
        Assert.Equal(2, first.GetProperty("stock_alerts").GetProperty("totals").GetProperty("low_stock").GetInt32());
        Assert.Equal(["F-1"], first.GetProperty("dock_bays").GetProperty("doors").EnumerateArray().Select(d => d.GetProperty("code").GetString()));
    }

    [Fact]
    public async Task Summary_ReportsTheDockBaysOfTheAppointments_AndTheirUtilization()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdbDock");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Docks");
        var busy = await CreateDoorAsync(client, warehouse, "K-1", isActive: true);
        var closed = await CreateDoorAsync(client, warehouse, "K-2", isActive: false);
        var idle = await CreateDoorAsync(client, warehouse, "K-3", isActive: true);
        var yesterday = DateTime.UtcNow.Date.AddDays(-1);
        var finished = await BookAsync(client, busy, yesterday.AddHours(8), yesterday.AddHours(10), "Yesterday Freight");
        using var finishedCheckIn = await client.PostAsync($"/api/v1/wms/dock-appointments/{finished}/check-in", null);
        using var finishedComplete = await client.PostAsync($"/api/v1/wms/dock-appointments/{finished}/complete", null);
        var arrived = await BookAsync(client, busy, DateTime.UtcNow.AddMinutes(-20), DateTime.UtcNow.AddMinutes(40), "Truck Now", "REF-NOW");
        using var arrivedCheckIn = await client.PostAsync($"/api/v1/wms/dock-appointments/{arrived}/check-in", null);
        var tomorrow = DateTime.UtcNow.Date.AddDays(1);
        _ = await BookAsync(client, busy, tomorrow.AddHours(9), tomorrow.AddHours(10), "Tomorrow Freight");
        _ = await BookAsync(client, idle, tomorrow.AddHours(11), tomorrow.AddHours(12), "Idle Freight");
        var cancelled = await BookAsync(client, idle, tomorrow.AddHours(13), tomorrow.AddHours(14), "Cancelled Freight");
        using var cancel = await client.PostAsync($"/api/v1/wms/dock-appointments/{cancelled}/cancel", null);

        using var response = await client.GetAtAsync($"{Dashboard}?days=3&operating_hours=8&warehouse_id={warehouse}");

        Assert.All(new[] { finishedCheckIn, finishedComplete, arrivedCheckIn, cancel }, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        var data = await response.ReportDataAsync();
        var bays = data.GetProperty("dock_bays");
        var totals = bays.GetProperty("totals");
        Assert.Equal((1, 1, 1, 3), (totals.GetProperty("free").GetInt32(), totals.GetProperty("occupied").GetInt32(), totals.GetProperty("blocked").GetInt32(), totals.GetProperty("total").GetInt32()));
        var doors = bays.GetProperty("doors").EnumerateArray().ToDictionary(d => d.GetProperty("code").GetString()!);
        Assert.Equal("occupied", doors["K-1"].GetProperty("status").GetString());
        Assert.Equal(("Truck Now", "REF-NOW", "inbound"), (doors["K-1"].GetProperty("current").GetProperty("carrier_name").GetString(), doors["K-1"].GetProperty("current").GetProperty("reference").GetString(), doors["K-1"].GetProperty("current").GetProperty("direction").GetString()));
        Assert.Equal(JsonValueKind.String, doors["K-1"].GetProperty("current").GetProperty("since").ValueKind);
        Assert.Equal(("Tomorrow Freight", JsonValueKind.String), (doors["K-1"].GetProperty("next").GetProperty("carrier_name").GetString(), doors["K-1"].GetProperty("next").GetProperty("starts_at").ValueKind));
        Assert.Equal("blocked", doors["K-2"].GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, doors["K-2"].GetProperty("next").ValueKind);
        Assert.Equal("free", doors["K-3"].GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, doors["K-3"].GetProperty("current").ValueKind);
        Assert.Equal("Idle Freight", doors["K-3"].GetProperty("next").GetProperty("carrier_name").GetString());

        var utilization = data.GetProperty("dock_utilization");
        var rows = utilization.GetProperty("doors").EnumerateArray().ToDictionary(d => d.GetProperty("code").GetString()!);
        Assert.Equal(["K-1", "K-3"], rows.Keys.Order(StringComparer.Ordinal));
        Assert.True(decimal.Parse(rows["K-1"].GetProperty("booked_hours").GetString()!, System.Globalization.CultureInfo.InvariantCulture) >= 2m);
        Assert.Equal(("0.00", "0.00"), (rows["K-3"].GetProperty("booked_hours").GetString(), rows["K-3"].GetProperty("utilization_percent").GetString()));
        Assert.True(decimal.Parse(utilization.GetProperty("overall_percent").GetString()!, System.Globalization.CultureInfo.InvariantCulture) > 0m);
    }

    [Fact]
    public async Task Summary_OfAnEmptyCompany_IsAllZero()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdbEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Dashboard);

        var data = await response.ReportDataAsync();
        Assert.Equal((0, 0, 0), (data.GetProperty("stock_alerts").GetProperty("totals").GetProperty("low_stock").GetInt32(), data.GetProperty("inbound_queue").GetProperty("totals").GetProperty("receipts").GetInt32(), data.GetProperty("dock_bays").GetProperty("totals").GetProperty("total").GetInt32()));
        Assert.Empty(data.GetProperty("stock_alerts").GetProperty("low_stock").EnumerateArray());
        Assert.Equal("0.00", data.GetProperty("dock_utilization").GetProperty("overall_percent").GetString());
    }

    [Fact]
    public async Task Summary_RefusesBadParameters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdbInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var low = await client.GetAtAsync($"{Dashboard}?days=0&operating_hours=0");
        using var high = await client.GetAtAsync($"{Dashboard}?days=91&operating_hours=25&warehouse_id=nope");
        using var text = await client.GetAtAsync($"{Dashboard}?days=many&operating_hours=few");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, low.StatusCode);
        (await low.ReadJsonAsync()).AssertErrors("days", "operating_hours");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, high.StatusCode);
        (await high.ReadJsonAsync()).AssertErrors("days", "operating_hours", "warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        (await text.ReadJsonAsync()).AssertErrors("days", "operating_hours");
    }

    [Fact]
    public async Task Summary_IsIsolatedBetweenCompanies_AndNeedsAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdbAccess");
        var other = await factory.SeedInvoicingWorldAsync("WdbAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WdbDenied", TenantRoles.Member, "deny:wms");
        _ = await factory.SeedWmsOverviewAsync(world.Tenant);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var foreignSummary = await foreign.GetAtAsync(Dashboard);
        using var deniedSummary = await denied.GetAtAsync(Dashboard);
        using var readerSummary = await reader.GetAtAsync(Dashboard);
        using var anonymousSummary = await anonymous.GetAtAsync(Dashboard);

        var data = await foreignSummary.ReportDataAsync();
        Assert.Equal((0, 0), (data.GetProperty("stock_alerts").GetProperty("totals").GetProperty("low_stock").GetInt32(), data.GetProperty("outbound_queue").GetProperty("totals").GetProperty("awaiting_wave").GetInt32()));
        Assert.Equal(HttpStatusCode.Forbidden, deniedSummary.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerSummary.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousSummary.StatusCode);
    }

    private static async Task<Guid> BookAsync(HttpClient client, Guid door, DateTime start, DateTime end, string carrier, string? reference = null)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/wms/dock-appointments", new { dock_door_id = door, carrier_name = carrier, reference, direction = "inbound", starts_at = start, ends_at = end });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<Guid> CreateDoorAsync(HttpClient client, Guid warehouse, string code, bool isActive)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/wms/dock-doors", new { warehouse_id = warehouse, code, is_active = isActive });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }
}
