// <copyright file="WmsPickingWaveRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The picking wave rules of the WMS module: creation with its defaults, listing and filtering, change, deletion, validation, access,
/// the isolation between companies and the simulation of the wave a rule would plan.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsPickingWaveRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rules = "/api/v1/wms/picking/wave-rules";

    [Fact]
    public async Task Store_CreatesARuleWithItsDefaults_AndTheCodeIsUniquePerCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "UPS");

        using var plain = await client.PostAsJsonAsync(Rules, new { warehouse_id = north, name = "Plain", code = "R-1" });
        using var full = await client.PostAsJsonAsync(Rules, new
        {
            warehouse_id = north,
            name = "Full",
            code = "R_2.x",
            is_active = false,
            priority = 5,
            carrier_ids = new[] { carrier, carrier },
            cutoff_time = "16:30",
            delivery_priority = "express",
            shipping_zone = "North",
            country_codes = new[] { "IT", "ch" },
            postal_code_prefixes = new[] { "20", "80" },
            single_line_only = true,
            max_orders_per_wave = 25,
            max_lines_per_wave = 200,
            max_total_weight_kg = 120.12345m,
            default_picking_strategy = "cluster",
            auto_release = true,
            notes = "Morning wave",
        });
        using var duplicate = await client.PostAsJsonAsync(Rules, new { warehouse_id = south, name = "Again", code = "R-1" });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal((north.ToString(), "R-1", "Plain", true, 100), (created.GetProperty("warehouse_id").GetString(), created.GetProperty("code").GetString(), created.GetProperty("name").GetString(), created.GetProperty("is_active").GetBoolean(), created.GetProperty("priority").GetInt32()));
        Assert.Equal(("all", "wave", false, false), (created.GetProperty("delivery_priority").GetString(), created.GetProperty("default_picking_strategy").GetString(), created.GetProperty("single_line_only").GetBoolean(), created.GetProperty("auto_release").GetBoolean()));
        Assert.Empty(created.GetProperty("carrier_ids").EnumerateArray());
        Assert.Empty(created.GetProperty("country_codes").EnumerateArray());
        Assert.Empty(created.GetProperty("postal_code_prefixes").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, created.GetProperty("cutoff_time").ValueKind);
        Assert.Equal(JsonValueKind.Null, created.GetProperty("max_total_weight_kg").ValueKind);
        Assert.Equal(("NORTH", "North"), (created.GetProperty("warehouse").GetProperty("code").GetString(), created.GetProperty("warehouse").GetProperty("name").GetString()));

        Assert.Equal(HttpStatusCode.Created, full.StatusCode);
        var detailed = await full.ReportDataAsync();
        Assert.Equal(("R_2.x", false, 5, "16:30", "express", "North"), (detailed.GetProperty("code").GetString(), detailed.GetProperty("is_active").GetBoolean(), detailed.GetProperty("priority").GetInt32(), detailed.GetProperty("cutoff_time").GetString(), detailed.GetProperty("delivery_priority").GetString(), detailed.GetProperty("shipping_zone").GetString()));
        Assert.Equal([carrier.ToString()], detailed.GetProperty("carrier_ids").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(["IT", "ch"], detailed.GetProperty("country_codes").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(["20", "80"], detailed.GetProperty("postal_code_prefixes").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal((true, 25, 200, 120.123m, "cluster", true, "Morning wave"), (detailed.GetProperty("single_line_only").GetBoolean(), detailed.GetProperty("max_orders_per_wave").GetInt32(), detailed.GetProperty("max_lines_per_wave").GetInt32(), detailed.GetProperty("max_total_weight_kg").GetDecimal(), detailed.GetProperty("default_picking_strategy").GetString(), detailed.GetProperty("auto_release").GetBoolean(), detailed.GetProperty("notes").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwInvalid");
        var other = await factory.SeedInvoicingWorldAsync("PwInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Own");
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var foreignCarrier = await factory.AddShippingCarrierAsync(other.Tenant, "FOR");

        using var empty = await client.PostAsJsonAsync(Rules, new { });
        using var invalid = await client.PostAsJsonAsync(Rules, new
        {
            warehouse_id = warehouse,
            name = new string('n', 121),
            code = "bad code!",
            priority = 1001,
            cutoff_time = "25:00",
            delivery_priority = "slow",
            shipping_zone = new string('z', 61),
            max_orders_per_wave = 0,
            max_lines_per_wave = 50001,
            max_total_weight_kg = 0,
            default_picking_strategy = "chaos",
            notes = new string('x', 5001),
        });
        using var lists = await client.PostAsJsonAsync(Rules, new
        {
            warehouse_id = warehouse,
            name = "Lists",
            code = "L-1",
            carrier_ids = new object[] { "not-a-uuid", Guid.NewGuid(), foreignCarrier },
            country_codes = new[] { "ITA", "1a", "it" },
            postal_code_prefixes = new[] { new string('9', 11) },
        });
        using var tooMany = await client.PostAsJsonAsync(Rules, new
        {
            warehouse_id = warehouse,
            name = "Many",
            code = "M-1",
            carrier_ids = Enumerable.Range(0, 51).Select(_ => Guid.NewGuid()).ToArray(),
            country_codes = Enumerable.Repeat("IT", 61).ToArray(),
            postal_code_prefixes = Enumerable.Repeat("2", 101).ToArray(),
        });
        using var typed = await client.PostAsJsonAsync(Rules, new { warehouse_id = "nope", name = 4, code = 5, is_active = "maybe", priority = "high", carrier_ids = "DHL", country_codes = new object[] { 1 }, max_total_weight_kg = "heavy", single_line_only = "x", auto_release = "x" });
        using var nulls = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Nulls", code = "N-1", is_active = (bool?)null, priority = (int?)null, delivery_priority = (string?)null, default_picking_strategy = (string?)null, single_line_only = (bool?)null, auto_release = (bool?)null });
        using var unknown = await client.PostAsJsonAsync(Rules, new { warehouse_id = Guid.NewGuid(), name = "X", code = "X" });
        using var foreign = await client.PostAsJsonAsync(Rules, new { warehouse_id = foreignWarehouse, name = "X", code = "X" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "name", "code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "code", "priority", "cutoff_time", "delivery_priority", "shipping_zone", "max_orders_per_wave", "max_lines_per_wave", "max_total_weight_kg", "default_picking_strategy", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lists.StatusCode);
        (await lists.ReadJsonAsync()).AssertErrors("carrier_ids.0", "carrier_ids.1", "carrier_ids.2", "country_codes.0", "country_codes.1", "postal_code_prefixes.0");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        (await tooMany.ReadJsonAsync()).AssertErrors("carrier_ids", "country_codes", "postal_code_prefixes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "name", "code", "is_active", "priority", "carrier_ids", "country_codes.0", "max_total_weight_kg", "single_line_only", "auto_release");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("is_active", "priority", "delivery_priority", "default_picking_strategy", "single_line_only", "auto_release");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("warehouse_id");
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheRules_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        _ = await CreateAsync(client, north, "Alpha rule", "A-1", priority: 20);
        _ = await CreateAsync(client, north, "Beta rule", "B-2", priority: 10);
        _ = await CreateAsync(client, south, "Gamma rule", "G-3", priority: 10, isActive: false);

        var all = await CodesAsync(client, string.Empty);
        var byWarehouse = await CodesAsync(client, $"?warehouse_id={south}");
        var inactive = await CodesAsync(client, "?is_active=false");
        var active = await CodesAsync(client, "?is_active=1");
        var byName = await CodesAsync(client, "?search=ALPHA");
        var byCode = await CodesAsync(client, "?search=g-");
        var sorted = await CodesAsync(client, "?sort_by=code&sort_dir=desc");
        using var paged = await client.GetAtAsync(Rules + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Rules + "?grid_values=delivery_priority");
        using var invalid = await client.GetAtAsync(Rules + "?warehouse_id=x&is_active=maybe&search=" + new string('s', 101));

        Assert.Equal(["B-2", "G-3", "A-1"], all);
        Assert.Equal(["G-3"], byWarehouse);
        Assert.Equal(["G-3"], inactive);
        Assert.Equal(["B-2", "A-1"], active);
        Assert.Equal(["A-1"], byName);
        Assert.Equal(["G-3"], byCode);
        Assert.Equal(["G-3", "B-2", "A-1"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("G-3", 3), (page.GetProperty("data")[0].GetProperty("code").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "is_active", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndKeepsTheWarehouse()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var other = await factory.AddWarehouseAsync(world.Tenant, "Other");
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "TNT");
        var id = await CreateAsync(client, warehouse, "Original", "U-1", priority: 50);
        _ = await CreateAsync(client, warehouse, "Second", "U-2", priority: 60);

        using var changed = await client.PutAsJsonAsync($"{Rules}/{id}", new
        {
            name = "Changed",
            code = "U-9",
            is_active = false,
            priority = 7,
            carrier_ids = new[] { carrier },
            cutoff_time = "09:15",
            delivery_priority = "economy",
            shipping_zone = "Zone",
            country_codes = new[] { "DE" },
            postal_code_prefixes = new[] { "10" },
            single_line_only = true,
            max_orders_per_wave = 3,
            max_lines_per_wave = 30,
            max_total_weight_kg = 9.5m,
            default_picking_strategy = "zone",
            auto_release = true,
            notes = "Closed",
            warehouse_id = other,
        });
        using var same = await client.PutAsJsonAsync($"{Rules}/{id}", new { code = "U-9" });
        using var cleared = await client.PutAsJsonAsync($"{Rules}/{id}", new
        {
            carrier_ids = (string[]?)null,
            cutoff_time = (string?)null,
            shipping_zone = (string?)null,
            country_codes = (string[]?)null,
            postal_code_prefixes = (string[]?)null,
            max_orders_per_wave = (int?)null,
            max_lines_per_wave = (int?)null,
            max_total_weight_kg = (decimal?)null,
            notes = (string?)null,
        });
        using var untouched = await client.PutAsJsonAsync($"{Rules}/{id}", new { });
        using var taken = await client.PutAsJsonAsync($"{Rules}/{id}", new { code = "U-2" });
        using var invalid = await client.PutAsJsonAsync($"{Rules}/{id}", new { name = (string?)null, code = "no good", priority = -1, delivery_priority = "slow", default_picking_strategy = "chaos", carrier_ids = new[] { Guid.NewGuid() } });
        using var unknown = await client.PutAsJsonAsync($"{Rules}/{Guid.NewGuid()}", new { name = "Z" });

        var data = await changed.ReportDataAsync();
        Assert.Equal(("Changed", "U-9", false, 7, "09:15", "economy", warehouse.ToString()), (data.GetProperty("name").GetString(), data.GetProperty("code").GetString(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("priority").GetInt32(), data.GetProperty("cutoff_time").GetString(), data.GetProperty("delivery_priority").GetString(), data.GetProperty("warehouse_id").GetString()));
        Assert.Equal([carrier.ToString()], data.GetProperty("carrier_ids").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(["DE"], data.GetProperty("country_codes").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(["10"], data.GetProperty("postal_code_prefixes").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal((true, 3, 30, 9.5m, "zone", true, "Closed"), (data.GetProperty("single_line_only").GetBoolean(), data.GetProperty("max_orders_per_wave").GetInt32(), data.GetProperty("max_lines_per_wave").GetInt32(), data.GetProperty("max_total_weight_kg").GetDecimal(), data.GetProperty("default_picking_strategy").GetString(), data.GetProperty("auto_release").GetBoolean(), data.GetProperty("notes").GetString()));
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        var blank = await cleared.ReportDataAsync();
        Assert.Empty(blank.GetProperty("carrier_ids").EnumerateArray());
        Assert.Empty(blank.GetProperty("country_codes").EnumerateArray());
        Assert.Empty(blank.GetProperty("postal_code_prefixes").EnumerateArray());
        Assert.All(new[] { "cutoff_time", "shipping_zone", "max_orders_per_wave", "max_lines_per_wave", "max_total_weight_kg", "notes" }, field => Assert.Equal(JsonValueKind.Null, blank.GetProperty(field).ValueKind));
        Assert.Equal("U-9", blank.GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "code", "priority", "delivery_priority", "default_picking_strategy", "carrier_ids.0");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Show_AndDestroy_ReadAndRemoveARule()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "Shown", "S-1");

        using var shown = await client.GetAtAsync($"{Rules}/{id}");
        using var deleted = await client.DeleteAtAsync($"{Rules}/{id}");
        using var again = await client.DeleteAtAsync($"{Rules}/{id}");
        using var gone = await client.GetAtAsync($"{Rules}/{id}");
        using var reused = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Again", code = "S-1" });

        Assert.Equal("S-1", (await shown.ReportDataAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task Rules_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwAccess");
        var other = await factory.SeedInvoicingWorldAsync("PwAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "PwDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "Guarded", "X-1");

        using var crossShow = await foreign.GetAtAsync($"{Rules}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Rules}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Rules}/{id}");
        using var crossPreview = await foreign.PostAsJsonAsync($"{Rules}/{id}/preview", new { });
        using var crossList = await foreign.GetAtAsync(Rules);
        using var deniedList = await denied.GetAtAsync(Rules);
        using var deniedPreview = await denied.PostAsJsonAsync($"{Rules}/{id}/preview", new { });
        using var readerList = await reader.GetAtAsync(Rules);
        using var readerShow = await reader.GetAtAsync($"{Rules}/{id}");
        using var readerPreview = await reader.PostAsJsonAsync($"{Rules}/{id}/preview", new { });
        using var readerStore = await reader.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "R", code = "R-1" });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Rules}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Rules}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Rules);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossPreview.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPreview.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    [Fact]
    public async Task Preview_TakesTheOrdersInDeliveryOrder_AndLeavesTheOthersOut()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var rule = await CreateAsync(client, seeded.Warehouse, "Preview", "P-1");

        using var response = await client.PostAsync($"{Rules}/{rule}/preview", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal("wave", data.GetProperty("strategy").GetString());
        var orders = data.GetProperty("orders").EnumerateArray().ToList();
        Assert.Equal([seeded.Express, seeded.Standard, seeded.Economy], orders.Select(o => o.GetProperty("sales_order_id").GetGuid()));
        Assert.Equal(["Acme Spa", "Acme Spa", "Acme Spa"], orders.Select(o => o.GetProperty("customer").GetString()));
        Assert.Equal([1, 2, 1], orders.Select(o => o.GetProperty("lines").GetInt32()));
        Assert.Equal(["4.0000", "8.0000", "1.0000"], orders.Select(o => o.GetProperty("units").GetString()));
        Assert.Equal(["10.000", "25.000", "12.500"], orders.Select(o => o.GetProperty("weight_kg").GetString()));
        Assert.Empty(orders[0].GetProperty("shortages").EnumerateArray());
        var standardShortage = Assert.Single(orders[1].GetProperty("shortages").EnumerateArray());
        Assert.Equal(("2.0000", "WAVE-1"), (standardShortage.GetProperty("quantity").GetString(), standardShortage.GetProperty("sku").GetString()));
        Assert.Equal("4.0000", Assert.Single(orders[2].GetProperty("shortages").EnumerateArray()).GetProperty("quantity").GetString());
        var totals = data.GetProperty("totals");
        Assert.Equal((3, 4, "13.0000", "47.500", 0), (totals.GetProperty("orders").GetInt32(), totals.GetProperty("lines").GetInt32(), totals.GetProperty("units").GetString(), totals.GetProperty("weight_kg").GetString(), totals.GetProperty("required_cart_slots").GetInt32()));
        Assert.Equal(JsonValueKind.Null, totals.GetProperty("cart_slots_available").ValueKind);
        Assert.Equal((0, 0), (totals.GetProperty("tasks").GetInt32(), totals.GetProperty("estimated_walk_distance_meters").GetInt32()));
        var skipped = Assert.Single(data.GetProperty("skipped").EnumerateArray());
        Assert.Equal((seeded.Late, "no_stock"), (skipped.GetProperty("sales_order_id").GetGuid(), skipped.GetProperty("reason").GetString()));
    }

    [Fact]
    public async Task Preview_AppliesTheFiltersOfTheRequest_OverTheValuesOfTheRule()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwFilters");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var rule = await CreateAsync(client, seeded.Warehouse, "Filters", "F-1");
        var today = DateTime.UtcNow.Date;

        var express = await OrdersAsync(client, rule, new { delivery_priority = "express" });
        var economy = await OrdersAsync(client, rule, new { delivery_priority = "economy" });
        var standard = await OrdersAsync(client, rule, new { delivery_priority = "standard" });
        var swiss = await OrdersAsync(client, rule, new { country_codes = new[] { "ch" } });
        var italian = await OrdersAsync(client, rule, new { postal_code_prefixes = new[] { "20" }, country_codes = new[] { "IT" } });
        var zoned = await OrdersAsync(client, rule, new { shipping_zone = "north" });
        var countryZone = await OrdersAsync(client, rule, new { shipping_zone = "CH" });
        var singles = await OrdersAsync(client, rule, new { single_line_only = true });
        var capped = await OrdersAsync(client, rule, new { max_orders = 1 });
        var carrier = await OrdersAsync(client, rule, new { carrier_ids = new[] { seeded.Carrier } });
        var category = await OrdersAsync(client, rule, new { product_category_id = seeded.CategoryOfSecondItem });
        var customer = await OrdersAsync(client, rule, new { customer_id = seeded.OtherCustomer });
        var chosen = await OrdersAsync(client, rule, new { sales_order_ids = new[] { seeded.Economy, seeded.Covered } });
        var early = await OrdersAsync(client, rule, new { delivery_date_to = today.AddDays(1) });
        var late = await OrdersAsync(client, rule, new { delivery_date_from = today.AddDays(3) });
        var window = await OrdersAsync(client, rule, new { delivery_date_from = today.AddDays(2), delivery_date_to = today.AddDays(2) });
        var beforeCutoff = await OrdersAsync(client, rule, new { cutoff_time = "00:00" });

        Assert.Equal([seeded.Express], express);
        Assert.Equal([seeded.Economy], economy);
        Assert.Equal([seeded.Standard, seeded.Late], standard);
        Assert.Equal([seeded.Standard], swiss);
        Assert.Equal([seeded.Express], italian);
        Assert.Equal([seeded.Express], zoned);
        Assert.Equal([seeded.Standard], countryZone);
        Assert.Equal([seeded.Express, seeded.Economy, seeded.Late], singles);
        Assert.Equal([seeded.Express], capped);
        Assert.Equal([seeded.Standard], carrier);
        Assert.Equal([seeded.Standard, seeded.Economy], category);
        Assert.Equal([seeded.Late], customer);
        Assert.Equal([seeded.Economy], chosen);
        Assert.Equal([seeded.Express], early);
        Assert.Equal([seeded.Economy, seeded.Late], late);
        Assert.Equal([seeded.Standard], window);
        Assert.Empty(beforeCutoff);
    }

    [Fact]
    public async Task Preview_AppliesTheSizeCaps_AndReportsTheClusterCart()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwCaps");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var rule = await CreateAsync(client, seeded.Warehouse, "Caps", "C-1");
        var capped = await CreateAsync(client, seeded.Warehouse, "Capped rule", "C-2", extra: new { max_lines_per_wave = 3, single_line_only = false, default_picking_strategy = "cluster" });

        using var lines = await client.PostAsJsonAsync($"{Rules}/{rule}/preview", new { max_lines = 2 });
        using var weight = await client.PostAsJsonAsync($"{Rules}/{rule}/preview", new { max_weight_kg = 12 });
        using var cluster = await client.PostAsJsonAsync($"{Rules}/{rule}/preview", new { strategy = "cluster", cart_id = seeded.Cart });
        using var ofRule = await client.PostAsJsonAsync($"{Rules}/{capped}/preview", new { });

        var byLines = await lines.ReportDataAsync();
        Assert.Equal([seeded.Express, seeded.Economy], byLines.GetProperty("orders").EnumerateArray().Select(o => o.GetProperty("sales_order_id").GetGuid()));
        Assert.Equal([(seeded.Standard, "max_lines"), (seeded.Late, "max_lines")], byLines.GetProperty("skipped").EnumerateArray().Select(s => (s.GetProperty("sales_order_id").GetGuid(), s.GetProperty("reason").GetString()!)));
        var byWeight = await weight.ReportDataAsync();
        Assert.Equal([seeded.Express], byWeight.GetProperty("orders").EnumerateArray().Select(o => o.GetProperty("sales_order_id").GetGuid()));
        Assert.Equal(["max_weight", "max_weight", "max_weight"], byWeight.GetProperty("skipped").EnumerateArray().Select(s => s.GetProperty("reason").GetString()));
        var clustered = await cluster.ReportDataAsync();
        Assert.Equal("cluster", clustered.GetProperty("strategy").GetString());
        Assert.Equal((3, 3, 6), (clustered.GetProperty("totals").GetProperty("orders").GetInt32(), clustered.GetProperty("totals").GetProperty("required_cart_slots").GetInt32(), clustered.GetProperty("totals").GetProperty("cart_slots_available").GetInt32()));
        var viaRule = await ofRule.ReportDataAsync();
        Assert.Equal("cluster", viaRule.GetProperty("strategy").GetString());
        Assert.Equal(2, viaRule.GetProperty("totals").GetProperty("orders").GetInt32());
    }

    [Fact]
    public async Task Preview_RefusesAnInactiveRule_AnUnknownRule_AndBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwRefuse");
        var other = await factory.SeedInvoicingWorldAsync("PwRefuseOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var inactive = await CreateAsync(client, warehouse, "Off", "O-1", isActive: false);
        var active = await CreateAsync(client, warehouse, "On", "O-2");

        using var off = await client.PostAsJsonAsync($"{Rules}/{inactive}/preview", new { });
        using var unknown = await client.PostAsJsonAsync($"{Rules}/{Guid.NewGuid()}/preview", new { });
        using var invalid = await client.PostAsJsonAsync($"{Rules}/{active}/preview", new
        {
            strategy = "chaos",
            delivery_priority = "slow",
            cutoff_time = "99:99",
            shipping_zone = new string('z', 61),
            country_codes = new[] { "ITA" },
            postal_code_prefixes = new[] { new string('1', 11) },
            max_orders = 0,
            max_lines = 50001,
            max_weight_kg = 0,
            delivery_date_from = "2026-05-10",
            delivery_date_to = "2026-05-01",
            sales_order_ids = new[] { "x" },
            carrier_ids = new[] { "y" },
        });
        using var foreign = await client.PostAsJsonAsync($"{Rules}/{active}/preview", new
        {
            warehouse_id = foreignWarehouse,
            customer_id = Guid.NewGuid(),
            product_category_id = Guid.NewGuid(),
            cart_id = Guid.NewGuid(),
            carrier_ids = new[] { Guid.NewGuid() },
            sales_order_ids = new[] { Guid.NewGuid() },
        });
        using var typed = await client.PostAsJsonAsync($"{Rules}/{active}/preview", new { warehouse_id = "x", delivery_date_from = "soon", max_orders = "many", single_line_only = "x", country_codes = "IT" });
        using var tooMany = await client.PostAsJsonAsync($"{Rules}/{active}/preview", new { carrier_ids = Enumerable.Range(0, 51).Select(_ => Guid.NewGuid()).ToArray(), country_codes = Enumerable.Repeat("IT", 61).ToArray(), postal_code_prefixes = Enumerable.Repeat("2", 101).ToArray() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, off.StatusCode);
        Assert.Equal("wms_picking_wave_rule_inactive", (await off.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("strategy", "delivery_priority", "cutoff_time", "shipping_zone", "country_codes.0", "postal_code_prefixes.0", "max_orders", "max_lines", "max_weight_kg", "delivery_date_to", "sales_order_ids.0", "carrier_ids.0");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("warehouse_id", "customer_id", "product_category_id", "cart_id", "carrier_ids.0", "sales_order_ids.0");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "delivery_date_from", "max_orders", "single_line_only", "country_codes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        (await tooMany.ReadJsonAsync()).AssertErrors("carrier_ids", "country_codes", "postal_code_prefixes");
    }

    private static async Task<Guid> CreateAsync(HttpClient client, Guid warehouse, string name, string code, int priority = 100, bool isActive = true, object? extra = null)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal) { ["warehouse_id"] = warehouse, ["name"] = name, ["code"] = code, ["priority"] = priority, ["is_active"] = isActive };
        foreach (var property in extra?.GetType().GetProperties() ?? [])
        {
            body[property.Name] = property.GetValue(extra);
        }

        using var response = await client.PostAsJsonAsync(Rules, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Rules + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(d => d.GetProperty("code").GetString()!)];
    }

    private static async Task<Guid[]> OrdersAsync(HttpClient client, Guid rule, object filters)
    {
        using var response = await client.PostAsJsonAsync($"{Rules}/{rule}/preview", filters);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        return [.. data.GetProperty("orders").EnumerateArray().Select(o => o.GetProperty("sales_order_id").GetGuid())];
    }
}
