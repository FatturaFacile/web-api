// <copyright file="WmsCommandCenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The WMS command center: the overview of a warehouse and the map of its structure, with validation, access and company isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsCommandCenterTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Overview = "/api/v1/wms/enterprise/overview";
    private const string Warehouses = "/api/v1/wms/warehouses";

    [Fact]
    public async Task Overview_ReportsTheSpaceTheCutoffsAndTheTrendOfThePrimaryWarehouse()
    {
        var world = await factory.SeedInvoicingWorldAsync("WccOverview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedWmsOverviewAsync(world.Tenant);
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "DHL");
        await CreateServiceAsync(client, carrier, "LATE", new { cutoff_time = "23:59" });
        await CreateServiceAsync(client, carrier, "GONE", new { cutoff_time = "00:00" });
        await CreateServiceAsync(client, carrier, "NONE", new { });
        await CreateServiceAsync(client, carrier, "OFF", new { cutoff_time = "10:00", is_active = false });

        using var response = await client.GetAtAsync(Overview);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal((seeded.Warehouse.ToString(), "OVERVIEW"), (data.GetProperty("warehouse").GetProperty("id").GetString(), data.GetProperty("warehouse").GetProperty("code").GetString()));
        var space = data.GetProperty("space");
        Assert.Equal((9, 4, 1, 28.6), (space.GetProperty("bins").GetInt32(), space.GetProperty("occupied_bins").GetInt32(), space.GetProperty("blocked_bins").GetInt32(), space.GetProperty("average_occupancy_pct").GetDouble()));
        var buckets = space.GetProperty("buckets");
        Assert.Equal((2, 1, 2, 4), (buckets.GetProperty("full").GetInt32(), buckets.GetProperty("blocked").GetInt32(), buckets.GetProperty("unknown").GetInt32(), buckets.GetProperty("empty").GetInt32()));
        Assert.Equal(0, data.GetProperty("load_units").GetProperty("stored").GetInt32());
        Assert.Equal(0, data.GetProperty("open_tasks").GetProperty("pick").GetInt32());
        Assert.Equal(0, data.GetProperty("shipments").GetProperty("dispatched").GetInt32());
        Assert.Equal(0, data.GetProperty("staged_units").GetInt32());
        var cutoffs = data.GetProperty("cutoffs").EnumerateArray().ToList();
        Assert.Equal(["GONE", "LATE"], cutoffs.Select(c => c.GetProperty("service_code").GetString()));
        Assert.Equal(["00:00", "23:59"], cutoffs.Select(c => c.GetProperty("cutoff_time").GetString()));
        Assert.Equal(JsonValueKind.Null, cutoffs[0].GetProperty("seconds_remaining").ValueKind);
        Assert.True(cutoffs[1].GetProperty("seconds_remaining").GetInt32() >= 0);
        Assert.Equal(("Carrier DHL", 0), (cutoffs[1].GetProperty("carrier_name").GetString(), cutoffs[1].GetProperty("open_shipments").GetInt32()));
        Assert.Equal(7, data.GetProperty("dispatch_trend").GetArrayLength());
    }

    [Fact]
    public async Task Overview_KeepsTheRequestedWarehouseAndPeriod_AndToleratesMissingOnes()
    {
        var world = await factory.SeedInvoicingWorldAsync("WccPick");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedWmsOverviewAsync(world.Tenant);
        var empty = await factory.SeedInvoicingWorldAsync("WccPickEmpty");
        using var emptyClient = await factory.CreateBearerClientAsync(empty.OwnerEmail);

        using var destination = await client.GetAtAsync($"{Overview}?warehouse_id={seeded.Destination}&days=3");
        using var unknown = await client.GetAtAsync($"{Overview}?warehouse_id={Guid.NewGuid()}");
        using var none = await emptyClient.GetAtAsync(Overview);

        var data = await destination.ReportDataAsync();
        Assert.Equal(("DESTINATION", 0, 0d, 3), (data.GetProperty("warehouse").GetProperty("code").GetString(), data.GetProperty("space").GetProperty("bins").GetInt32(), data.GetProperty("space").GetProperty("average_occupancy_pct").GetDouble(), data.GetProperty("dispatch_trend").GetArrayLength()));
        var missing = await unknown.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (missing.GetProperty("warehouse").ValueKind, missing.GetProperty("space").ValueKind));
        var nothing = await none.ReportDataAsync();
        Assert.Equal(JsonValueKind.Null, nothing.GetProperty("warehouse").ValueKind);
        Assert.Empty(nothing.GetProperty("cutoffs").EnumerateArray());
    }

    [Fact]
    public async Task Overview_RefusesBadParameters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WccOverviewInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var low = await client.GetAtAsync($"{Overview}?days=0&warehouse_id=nope");
        using var high = await client.GetAtAsync($"{Overview}?days=32");
        using var text = await client.GetAtAsync($"{Overview}?days=many");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, low.StatusCode);
        (await low.ReadJsonAsync()).AssertErrors("days", "warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, high.StatusCode);
        (await high.ReadJsonAsync()).AssertErrors("days");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        (await text.ReadJsonAsync()).AssertErrors("days");
    }

    [Fact]
    public async Task Map_DescribesTheStructureWithTheBinsOfEveryLevel()
    {
        var world = await factory.SeedInvoicingWorldAsync("WccMap");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedWmsOverviewAsync(world.Tenant);

        using var response = await client.GetAtAsync($"{Warehouses}/{seeded.Warehouse}/map");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal((seeded.Warehouse.ToString(), "occupancy"), (data.GetProperty("warehouse_id").GetString(), data.GetProperty("metric").GetString()));
        var zone = data.GetProperty("zones")[0];
        Assert.Equal((1, "Z1", "ambient"), (data.GetProperty("zones").GetArrayLength(), zone.GetProperty("code").GetString(), zone.GetProperty("temperature_control").GetString()));
        var rack = zone.GetProperty("aisles")[0].GetProperty("racks")[0];
        Assert.Equal(("A1", "R1"), (zone.GetProperty("aisles")[0].GetProperty("code").GetString(), rack.GetProperty("code").GetString()));
        var levels = rack.GetProperty("levels").EnumerateArray().ToList();
        Assert.Equal([3, 0], levels.Select(l => l.GetProperty("level").GetInt32()));
        var top = levels[0].GetProperty("bins")[0];
        Assert.Equal(("B1", "Z1-A1-R1-B1", "A", 100d, 125m, 0.5m, 2, 0, "full"), (top.GetProperty("code").GetString(), top.GetProperty("full_path_code").GetString(), top.GetProperty("abc_velocity_class").GetString(), top.GetProperty("occupancy_pct").GetDouble(), top.GetProperty("weight_kg").GetDecimal(), top.GetProperty("volume_m3").GetDecimal(), top.GetProperty("sku_count").GetInt32(), top.GetProperty("load_units").GetInt32(), top.GetProperty("bucket").GetString()));
        Assert.Equal(("storage", true, 3m, 100m), (top.GetProperty("bin_type").GetString(), top.GetProperty("is_hazmat_allowed").GetBoolean(), top.GetProperty("coord_z").GetDecimal(), top.GetProperty("max_weight_kg").GetDecimal()));
        var ground = levels[1].GetProperty("bins").EnumerateArray().ToList();
        Assert.Equal(["B2", "B3", "B4", "B5", "B6", "B7", "B8", "B9"], ground.Select(b => b.GetProperty("code").GetString()));
        Assert.Equal(["unknown", "blocked", "unknown", "empty", "empty", "empty", "empty", "full"], ground.Select(b => b.GetProperty("bucket").GetString()));
        Assert.Equal(("damaged rack", true), (ground[1].GetProperty("block_reason").GetString(), ground[1].GetProperty("is_locked").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, ground[0].GetProperty("occupancy_pct").ValueKind);
    }

    [Fact]
    public async Task Map_BucketsTheBinsByTheChosenMetric()
    {
        var world = await factory.SeedInvoicingWorldAsync("WccMetric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedWmsOverviewAsync(world.Tenant);

        var abc = await BucketsAsync(client, seeded.Warehouse, "abc");
        var temperature = await BucketsAsync(client, seeded.Warehouse, "temperature");
        var blocked = await BucketsAsync(client, seeded.Warehouse, "blocked");
        using var invalid = await client.GetAtAsync($"{Warehouses}/{seeded.Warehouse}/map?metric=colour");

        Assert.Equal([("A", 1), ("B", 1), ("none", 7)], abc);
        Assert.Equal([("ambient", 1), ("chilled", 1), ("frozen", 1), ("none", 5), ("warm", 1)], temperature);
        Assert.Equal([("blocked", 1), ("free", 8)], blocked);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("metric");
    }

    [Fact]
    public async Task Map_OfAWarehouseWithoutStructure_IsEmpty_AndOfAnUnknownOneIsNotFound()
    {
        var world = await factory.SeedInvoicingWorldAsync("WccEmptyMap");
        var other = await factory.SeedInvoicingWorldAsync("WccEmptyMapOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Bare");
        var foreign = await factory.AddWarehouseAsync(other.Tenant, "Foreign");

        using var bare = await client.GetAtAsync($"{Warehouses}/{warehouse}/map");
        using var unknown = await client.GetAtAsync($"{Warehouses}/{Guid.NewGuid()}/map");
        using var crossTenant = await client.GetAtAsync($"{Warehouses}/{foreign}/map");

        var data = await bare.ReportDataAsync();
        Assert.Equal((0, 0, 0d), (data.GetProperty("summary").GetProperty("bins").GetInt32(), data.GetProperty("zones").GetArrayLength(), data.GetProperty("summary").GetProperty("average_occupancy_pct").GetDouble()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossTenant.StatusCode);
    }

    [Fact]
    public async Task CommandCenter_NeedsAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WccAccess");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WccDenied", TenantRoles.Member, "deny:wms");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var deniedOverview = await denied.GetAtAsync(Overview);
        using var deniedMap = await denied.GetAtAsync($"{Warehouses}/{warehouse}/map");
        using var readerOverview = await reader.GetAtAsync(Overview);
        using var readerMap = await reader.GetAtAsync($"{Warehouses}/{warehouse}/map");
        using var anonymousOverview = await anonymous.GetAtAsync(Overview);
        using var anonymousMap = await anonymous.GetAtAsync($"{Warehouses}/{warehouse}/map");

        Assert.Equal(HttpStatusCode.Forbidden, deniedOverview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedMap.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerOverview.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerMap.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousOverview.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousMap.StatusCode);
    }

    private static async Task CreateServiceAsync(HttpClient client, Guid carrier, string code, object extra)
    {
        var body = new Dictionary<string, object?>
        {
            ["shipping_carrier_id"] = carrier,
            ["code"] = code,
            ["name"] = "Service " + code,
            ["volumetric_divisor"] = 5000,
            ["currency"] = "EUR",
        };
        foreach (var property in extra.GetType().GetProperties())
        {
            body[property.Name] = property.GetValue(extra);
        }

        using var response = await client.PostAsJsonAsync("/api/v1/wms/carrier-services", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static async Task<(string Name, int Count)[]> BucketsAsync(HttpClient client, Guid warehouse, string metric)
    {
        using var response = await client.GetAtAsync($"{Warehouses}/{warehouse}/map?metric={metric}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var buckets = (await response.ReportDataAsync()).GetProperty("buckets");
        return [.. buckets.EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal).Select(p => (p.Name, p.Value.GetInt32()))];
    }
}
