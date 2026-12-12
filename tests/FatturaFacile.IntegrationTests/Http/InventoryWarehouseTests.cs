// <copyright file="InventoryWarehouseTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryWarehouseTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/warehouses";

    [Fact]
    public async Task Create_StoresTheWarehouse_WithTheTypeAndTheAddress()
    {
        var world = await factory.SeedInventoryWorldAsync("WhCreate");
        var contact = await factory.AddContactAsync(world.Tenant, "Owner SA");
        var manager = Guid.NewGuid();
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await member.PostAsJsonAsync(Root, new { code = " MAIN ", name = "Main warehouse", type = "van", picking_strategy = "fefo", is_virtual = true, owner_contact_id = contact, address = "Via Roma 1", city = "Lugano", postal_code = "6900", country = "CH", manager_user_id = manager, legal_owner_type = "vendor", is_active = false });
        using var plain = await owner.PostAsJsonAsync(Root, new { code = "SECOND", name = "Second", type = "standard", warehouse_type = "subcontractor" });
        using var typed = await owner.PostAsJsonAsync(Root, new { code = "THIRD", name = "Third", type = "virtual" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var data = await created.DataAsync();
        Assert.Equal(("MAIN", "Main warehouse", "van", "van", "fefo", true, false, "vendor", false), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("type").GetString(), data.GetProperty("warehouse_type").GetString(), data.GetProperty("picking_strategy").GetString(), data.GetProperty("is_virtual").GetBoolean(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("legal_owner_type").GetString(), data.GetProperty("is_primary").GetBoolean()));
        Assert.Equal((contact.ToString(), "Via Roma 1", "Lugano", "6900", "CH", manager.ToString()), (data.GetProperty("owner_contact_id").GetString(), data.GetProperty("address").GetString(), data.GetProperty("city").GetString(), data.GetProperty("postal_code").GetString(), data.GetProperty("country").GetString(), data.GetProperty("manager_user_id").GetString()));
        Assert.Equal(0, data.GetProperty("zones").GetArrayLength());
        Assert.Equal("standard", (await plain.DataAsync()).GetProperty("warehouse_type").GetString());
        var third = await typed.DataAsync();
        Assert.Equal(("virtual", true, "company"), (third.GetProperty("type").GetString(), third.GetProperty("is_active").GetBoolean(), third.GetProperty("legal_owner_type").GetString()));
        Assert.Equal(JsonValueKind.Null, third.GetProperty("address").ValueKind);
    }

    [Fact]
    public async Task Create_ValidatesTheBody_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("WhRules");
        _ = await factory.AddPlainWarehouseAsync(world.Tenant, "TAKEN");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var taken = await owner.PostAsJsonAsync(Root, new { code = "TAKEN", name = "Again", type = "standard" });
        using var invalid = await owner.PostAsJsonAsync(Root, new { code = new string('c', 51), name = new string('n', 256), type = "depot", warehouse_type = "moon", picking_strategy = "random", legal_owner_type = "state", owner_contact_id = Guid.NewGuid(), address = new string('a', 256), city = new string('c', 101), postal_code = new string('p', 21), country = "CHE" });
        using var typed = await owner.PostAsJsonAsync(Root, new { code = 1, name = 2, type = 3, warehouse_type = 4, picking_strategy = 5, is_virtual = "x", owner_contact_id = "y", address = 6, city = 7, postal_code = 8, country = 9, is_active = "z", manager_user_id = "w", legal_owner_type = 10 });
        using var forbidden = await reader.PostAsJsonAsync(Root, new { code = "NEW", name = "New", type = "standard" });
        using var noModule = await denied.GetAtAsync(Root);

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "code", "name", "type" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).GetProperty("errors").TryGetProperty("code", out _));
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "code", "name", "type", "warehouse_type", "picking_strategy", "legal_owner_type", "owner_contact_id", "address", "city", "postal_code", "country" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "code", "name", "type", "warehouse_type", "picking_strategy", "is_virtual", "owner_contact_id", "address", "city", "postal_code", "country", "is_active", "manager_user_id", "legal_owner_type" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesTheSuppliedFields_ByPutOrPatch()
    {
        var world = await factory.SeedInventoryWorldAsync("WhUpdate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, new { code = "UPD", name = "To change", type = "standard", city = "Lugano", address = "Via Roma 1" });

        using var put = await owner.PutAsJsonAsync($"{Root}/{id}", new { code = "UPD2", name = "Changed", type = "transit", is_active = false, picking_strategy = "lifo", is_virtual = true, legal_owner_type = "customer", address = (string?)null, country = "IT" });
        using var patch = await owner.PatchAsJsonAsync($"{Root}/{id}", new { warehouse_type = "mobile_van", city = (string?)null });
        using var sameCode = await owner.PatchAsJsonAsync($"{Root}/{id}", new { code = "UPD2", name = "Same code" });
        using var untouched = await owner.PatchAsJsonAsync($"{Root}/{id}", new { });

        var first = await put.DataAsync();
        Assert.Equal(("UPD2", "Changed", "transit", false, "lifo", true, "customer", "Lugano", "IT"), (first.GetProperty("code").GetString(), first.GetProperty("name").GetString(), first.GetProperty("type").GetString(), first.GetProperty("is_active").GetBoolean(), first.GetProperty("picking_strategy").GetString(), first.GetProperty("is_virtual").GetBoolean(), first.GetProperty("legal_owner_type").GetString(), first.GetProperty("city").GetString(), first.GetProperty("country").GetString()));
        Assert.Equal(JsonValueKind.Null, first.GetProperty("address").ValueKind);
        var second = await patch.DataAsync();
        Assert.Equal(("mobile_van", "Changed"), (second.GetProperty("warehouse_type").GetString(), second.GetProperty("name").GetString()));
        Assert.Equal(JsonValueKind.Null, second.GetProperty("city").ValueKind);
        Assert.Equal(("Same code", "mobile_van"), ((await sameCode.DataAsync()).GetProperty("name").GetString(), (await untouched.DataAsync()).GetProperty("warehouse_type").GetString()));
    }

    [Fact]
    public async Task Update_ValidatesTheBody_AndFindsTheWarehouse()
    {
        var world = await factory.SeedInventoryWorldAsync("WhUpdateRules");
        _ = await factory.AddPlainWarehouseAsync(world.Tenant, "OTHER");
        var foreign = await factory.AddPlainWarehouseAsync(world.Foreign, "FOREIGN");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await CreateAsync(owner, new { code = "MINE", name = "Mine", type = "standard" });

        using var taken = await owner.PutAsJsonAsync($"{Root}/{id}", new { code = "OTHER" });
        using var nulls = await owner.PatchAsJsonAsync($"{Root}/{id}", new { code = (string?)null, name = (string?)null, type = (string?)null, warehouse_type = (string?)null, legal_owner_type = (string?)null, is_active = (bool?)null });
        using var invalid = await owner.PatchAsJsonAsync($"{Root}/{id}", new { type = "depot", picking_strategy = "random", owner_contact_id = Guid.NewGuid() });
        using var unknown = await owner.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { name = "Ghost" });
        using var foreignUpdate = await owner.PutAsJsonAsync($"{Root}/{foreign}", new { name = "Stolen" });
        using var forbidden = await reader.PutAsJsonAsync($"{Root}/{id}", new { name = "Read only" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).GetProperty("errors").TryGetProperty("code", out _));
        var nullErrors = (await nulls.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "code", "name", "type", "warehouse_type", "legal_owner_type", "is_active" })
        {
            Assert.True(nullErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "type", "picking_strategy", "owner_contact_id" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task List_ShowsTheWarehousesWithTheirZones_AndFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("WhList");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedStockAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await CreateAsync(owner, new { code = "AAA-VAN", name = "Van", type = "van", is_active = false });
        _ = await CreateAsync(owner, new { code = "AAA-STD", name = "Standard", type = "standard" });

        using var all = await reader.GetAtAsync(Root);
        using var vans = await reader.GetAtAsync($"{Root}?type=van");
        using var active = await reader.GetAtAsync($"{Root}?is_active=1");
        using var inactive = await reader.GetAtAsync($"{Root}?is_active=0");

        var rows = (await all.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(3, rows.Count);
        Assert.Equal(["AAA-STD", "AAA-VAN"], rows.Select(r => r.GetProperty("code").GetString()).Take(2));
        var stocked = rows.Single(r => string.Equals(r.GetProperty("id").GetString(), stock.Warehouse.ToString(), StringComparison.Ordinal));
        var zone = Assert.Single(stocked.GetProperty("zones").EnumerateArray());
        Assert.Equal(("Z1", "Zone 1", 2), (zone.GetProperty("code").GetString(), zone.GetProperty("name").GetString(), zone.GetProperty("bins_count").GetInt32()));
        Assert.Equal("AAA-VAN", Assert.Single((await vans.DataAsync()).EnumerateArray()).GetProperty("code").GetString());
        Assert.Equal(2, (await active.DataAsync()).GetArrayLength());
        Assert.Equal("AAA-VAN", Assert.Single((await inactive.DataAsync()).EnumerateArray()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Show_ReturnsTheWarehouse_AndNotFoundForAnotherTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("WhShow");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedStockAsync(world.Foreign);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var found = await reader.GetAtAsync($"{Root}/{stock.Warehouse}");
        using var other = await reader.GetAtAsync($"{Root}/{foreign.Warehouse}");
        using var missing = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        var data = await found.DataAsync();
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("id").GetString());
        Assert.Equal("Z1", Assert.Single(data.GetProperty("zones").EnumerateArray()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesAnEmptyWarehouse_AndRefusesTheOthers()
    {
        var world = await factory.SeedInventoryWorldAsync("WhDelete");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var primary = await factory.AddPlainWarehouseAsync(world.Tenant, "PRIMARY", isPrimary: true);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var empty = await CreateAsync(owner, new { code = "GONE", name = "Gone", type = "standard" });

        using var forbidden = await reader.DeleteAtAsync($"{Root}/{empty}");
        using var removed = await owner.DeleteAtAsync($"{Root}/{empty}");
        using var again = await owner.DeleteAtAsync($"{Root}/{empty}");
        using var shown = await owner.GetAtAsync($"{Root}/{empty}");
        using var stocked = await owner.DeleteAtAsync($"{Root}/{stock.Warehouse}");
        using var protectedPrimary = await owner.DeleteAtAsync($"{Root}/{primary}");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stocked.StatusCode);
        Assert.Equal("inventory_warehouse_holds_stock", (await stocked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, protectedPrimary.StatusCode);
        Assert.Equal("inventory_warehouse_primary", (await protectedPrimary.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Structure_ShowsTheTree_TheCapacity_TheZonesAndTheBins()
    {
        var world = await factory.SeedInventoryWorldAsync("WhStructure");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var limits = await owner.PatchAsJsonAsync($"{InventoryTestSupport.Root}/bins/{stock.Bin}", new { max_weight_kg = 1000, max_volume_cbm = 10 });
        using var blocked = await owner.PatchAsJsonAsync($"{InventoryTestSupport.Root}/bins/{stock.OtherBin}", new { is_locked = true, block_reason = "Damaged", bin_type = "quarantine" });
        Assert.Equal(HttpStatusCode.OK, limits.StatusCode);
        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);

        using var tree = await reader.GetAtAsync($"{Root}/{stock.Warehouse}/tree");
        using var capacity = await reader.GetAtAsync($"{Root}/{stock.Warehouse}/capacity-summary");
        using var zones = await reader.GetAtAsync($"{Root}/{stock.Warehouse}/zones");

        var zone = Assert.Single((await tree.DataAsync()).EnumerateArray());
        Assert.Equal(("zone", "Z1", "Zone 1", "storage"), (zone.GetProperty("type").GetString(), zone.GetProperty("code").GetString(), zone.GetProperty("name").GetString(), zone.GetProperty("zone_type").GetString()));
        var aisle = Assert.Single(zone.GetProperty("children").EnumerateArray());
        var rack = Assert.Single(aisle.GetProperty("children").EnumerateArray());
        Assert.Equal(("aisle", "A1", "rack", "R1"), (aisle.GetProperty("type").GetString(), aisle.GetProperty("code").GetString(), rack.GetProperty("type").GetString(), rack.GetProperty("code").GetString()));
        var bins = rack.GetProperty("children").EnumerateArray().ToList();
        Assert.Equal(["B1", "B2"], bins.Select(b => b.GetProperty("code").GetString()));
        Assert.Equal(("bin", "Z1-A1-R1-B1", false, 50m, 50m), (bins[0].GetProperty("type").GetString(), bins[0].GetProperty("full_path_code").GetString(), bins[0].GetProperty("is_locked").GetBoolean(), bins[0].GetProperty("weight_utilization_pct").GetDecimal(), bins[0].GetProperty("volume_utilization_pct").GetDecimal()));
        Assert.Equal(500m, decimal.Parse(bins[0].GetProperty("occupancy").GetProperty("quantity").GetString()!, CultureInfo.InvariantCulture));
        Assert.Equal((true, "Damaged", "quarantine"), (bins[1].GetProperty("is_locked").GetBoolean(), bins[1].GetProperty("block_reason").GetString(), bins[1].GetProperty("bin_type").GetString()));
        Assert.Equal(JsonValueKind.Null, bins[1].GetProperty("weight_utilization_pct").ValueKind);

        var summary = Assert.Single((await capacity.DataAsync()).EnumerateArray());
        Assert.Equal(("Z1", 2, 1, 1, 500m, 1000m, 50m, 5m, 10m, 50m), (summary.GetProperty("zone_code").GetString(), summary.GetProperty("bins").GetInt32(), summary.GetProperty("blocked_bins").GetInt32(), summary.GetProperty("occupied_bins").GetInt32(), summary.GetProperty("weight_kg").GetDecimal(), summary.GetProperty("max_weight_kg").GetDecimal(), summary.GetProperty("weight_utilization_pct").GetDecimal(), summary.GetProperty("volume_m3").GetDecimal(), summary.GetProperty("max_volume_m3").GetDecimal(), summary.GetProperty("volume_utilization_pct").GetDecimal()));
        var listed = Assert.Single((await zones.DataAsync()).EnumerateArray());
        Assert.Equal(("Z1", 2, stock.Warehouse.ToString()), (listed.GetProperty("code").GetString(), listed.GetProperty("bins_count").GetInt32(), listed.GetProperty("warehouse_id").GetString()));
    }

    [Fact]
    public async Task Bins_ListsTheLocationsWithTheirOccupancy_AndFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("WhBins");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var quarantine = await owner.PatchAsJsonAsync($"{InventoryTestSupport.Root}/bins/{stock.OtherBin}", new { bin_type = "quarantine" });
        Assert.Equal(HttpStatusCode.OK, quarantine.StatusCode);
        var zoneId = (await (await owner.GetAtAsync($"{Root}/{stock.Warehouse}/zones")).DataAsync()).EnumerateArray().First().GetProperty("id").GetString();

        using var all = await owner.GetAtAsync($"{Root}/{stock.Warehouse}/bins");
        using var byType = await owner.GetAtAsync($"{Root}/{stock.Warehouse}/bins?bin_type=quarantine");
        using var byZone = await owner.GetAtAsync($"{Root}/{stock.Warehouse}/bins?zone_id={zoneId}");
        using var otherZone = await owner.GetAtAsync($"{Root}/{stock.Warehouse}/bins?zone_id={Guid.NewGuid()}");
        using var malformed = await owner.GetAtAsync($"{Root}/{stock.Warehouse}/bins?zone_id=x");

        var rows = (await all.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(["B1", "B2"], rows.Select(r => r.GetProperty("code").GetString()));
        Assert.Equal((stock.Warehouse.ToString(), "Z1", "A1", "R1", 1), (rows[0].GetProperty("warehouse_id").GetString(), rows[0].GetProperty("zone_code").GetString(), rows[0].GetProperty("aisle_code").GetString(), rows[0].GetProperty("rack_code").GetString(), rows[0].GetProperty("occupancy").GetProperty("items").GetInt32()));
        Assert.Equal("B2", Assert.Single((await byType.DataAsync()).EnumerateArray()).GetProperty("code").GetString());
        Assert.Equal(2, (await byZone.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await otherZone.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
    }

    [Fact]
    public async Task Structure_IsNotFoundForAnotherTenantOrAnUnknownWarehouse()
    {
        var world = await factory.SeedInventoryWorldAsync("WhForeign");
        var foreign = await factory.SeedStockAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var path in new[] { "tree", "capacity-summary", "zones", "bins" })
        {
            using var other = await owner.GetAtAsync($"{Root}/{foreign.Warehouse}/{path}");
            using var missing = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}/{path}");
            Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }
    }

    private static async Task<string> CreateAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.DataAsync()).GetProperty("id").GetString()!;
    }
}
