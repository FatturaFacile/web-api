// <copyright file="InventoryWarehouseLocationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryWarehouseLocationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/warehouses";
    private const string Zones = InventoryTestSupport.Root + "/zones";

    [Fact]
    public async Task AddLocation_CreatesTheZoneAisleRackAndBin_AndReusesThemTheSecondTime()
    {
        var world = await factory.SeedInventoryWorldAsync("LocAdd");
        var warehouse = await factory.AddPlainWarehouseAsync(world.Tenant, "LOC-A");
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var member = await factory.CreateBearerClientAsync(writer);

        using var first = await member.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "QZ", zone_name = "Quarantine", zone_type = "quarantine", aisle_code = "A1", rack_code = "R1", bin_code = "B1", barcode = "LOC-A-1", pick_sequence = 7, max_quantity = 12.5, max_weight_kg = 100, max_volume_cbm = 2, coord_x = 1.5, coord_y = 2, coord_z = 3, length_cm = 40, width_cm = 30, height_cm = 20, allow_mixed_skus = false, allow_mixed_lots = false });
        using var second = await member.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "QZ", zone_type = "storage", aisle_code = "A1", rack_code = "R1", bin_code = "B2", shelf_code = "S9", barcode = "LOC-A-2", bin_type = "picking" });
        using var tree = await member.GetAtAsync($"{Root}/{warehouse}/zones");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var created = await first.DataAsync();
        Assert.Equal((warehouse.ToString(), "B1", "LOC-A-1", 7, "quarantine", 12.5m), (created.GetProperty("warehouse_id").GetString(), created.GetProperty("code").GetString(), created.GetProperty("barcode").GetString(), created.GetProperty("pick_sequence").GetInt32(), created.GetProperty("bin_type").GetString(), created.GetProperty("max_quantity").GetDecimal()));
        var reused = await second.DataAsync();
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(("S9-B2", "picking", JsonValueKind.Null), (reused.GetProperty("code").GetString(), reused.GetProperty("bin_type").GetString(), reused.GetProperty("pick_sequence").ValueKind));
        var zone = Assert.Single((await tree.DataAsync()).EnumerateArray());
        Assert.Equal(("QZ", "Quarantine", "quarantine", 2), (zone.GetProperty("code").GetString(), zone.GetProperty("name").GetString(), zone.GetProperty("zone_type").GetString(), zone.GetProperty("bins_count").GetInt32()));
    }

    [Fact]
    public async Task AddLocation_TakesTheBinTypeOfTheZone_AndRefusesADuplicateBinInTheRack()
    {
        var world = await factory.SeedInventoryWorldAsync("LocDup");
        var warehouse = await factory.AddPlainWarehouseAsync(world.Tenant, "LOC-D");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var packing = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "PK", zone_type = "packing", aisle_code = "A", rack_code = "R", bin_code = "B", barcode = "LOC-D-1" });
        using var plain = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "ST", aisle_code = "A", rack_code = "R", bin_code = "B", barcode = "LOC-D-2" });
        using var duplicate = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "ST", aisle_code = "A", rack_code = "R", bin_code = "B", barcode = "LOC-D-3" });

        Assert.Equal("staging", (await packing.DataAsync()).GetProperty("bin_type").GetString());
        Assert.Equal("storage", (await plain.DataAsync()).GetProperty("bin_type").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("inventory_bin_code_taken", (await duplicate.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task AddLocation_ValidatesTheBody_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("LocRules");
        var warehouse = await factory.AddPlainWarehouseAsync(world.Tenant, "LOC-R");
        var foreign = await factory.AddPlainWarehouseAsync(world.Foreign, "LOC-F");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        _ = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "Z", aisle_code = "A", rack_code = "R", bin_code = "B", barcode = "LOC-R-TAKEN" });

        using var empty = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { });
        using var taken = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "Z", aisle_code = "A", rack_code = "R", bin_code = "B2", barcode = "LOC-R-TAKEN" });
        using var invalid = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = new string('z', 51), zone_name = new string('n', 101), zone_type = "bulk", aisle_code = new string('a', 51), rack_code = new string('r', 51), bin_code = new string('b', 51), shelf_code = new string('s', 51), barcode = new string('c', 101), pick_sequence = -1, max_weight_kg = -1, max_volume_cbm = -1, max_quantity = 0, bin_type = "moon", length_cm = 0, width_cm = 0, height_cm = 0 });
        using var tooLong = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "Z", aisle_code = "A", rack_code = "R", bin_code = new string('b', 30), shelf_code = new string('s', 30), barcode = "LOC-R-LONG" });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = 1, aisle_code = 2, rack_code = 3, bin_code = 4, barcode = 5, pick_sequence = "x", max_quantity = "y", allow_mixed_skus = "z" });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/locations", new { zone_code = "Z", aisle_code = "A", rack_code = "R", bin_code = "B", barcode = "LOC-R-X" });
        using var foreignWarehouse = await owner.PostAsJsonAsync($"{Root}/{foreign}/locations", new { zone_code = "Z", aisle_code = "A", rack_code = "R", bin_code = "B", barcode = "LOC-R-Y" });
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { zone_code = "Z", aisle_code = "A", rack_code = "R", bin_code = "B", barcode = "LOC-R-Z" });
        using var noModule = await denied.PostAsJsonAsync($"{Root}/{warehouse}/locations", new { });

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "zone_code", "aisle_code", "rack_code", "bin_code", "barcode" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await taken.ReadJsonAsync()).GetProperty("errors").TryGetProperty("barcode", out _));
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "zone_code", "zone_name", "zone_type", "aisle_code", "rack_code", "bin_code", "shelf_code", "barcode", "pick_sequence", "max_weight_kg", "max_volume_cbm", "max_quantity", "bin_type", "length_cm", "width_cm", "height_cm" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await tooLong.ReadJsonAsync()).GetProperty("errors").TryGetProperty("bin_code", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "zone_code", "aisle_code", "rack_code", "bin_code", "barcode", "pick_sequence", "max_quantity", "allow_mixed_skus" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
    }

    [Fact]
    public async Task Bulk_GeneratesTheLayoutOfAZone_WithBarcodesAndCoordinates()
    {
        var world = await factory.SeedInventoryWorldAsync("LocBulk");
        var warehouse = await factory.AddPlainWarehouseAsync(world.Tenant, "BULK-W");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", new { zone_code = "BZ", zone_name = "Bulk zone", zone_type = "cold", aisles = 2, racks = 2, shelves = 2, bins = 2, max_weight_kg = 50, max_volume_cbm = 1, max_quantity = 9, length_cm = 40, width_cm = 30, height_cm = 20, spacing = 3, storage_type = "flow_rack", min_temp_c = -20, max_temp_c = 5, is_hazmat_allowed = true, abc_velocity_class = "A", max_handling_units = 4 });
        using var bins = await owner.GetAtAsync($"{Root}/{warehouse}/bins");
        using var zones = await owner.GetAtAsync($"{Root}/{warehouse}/zones");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.DataAsync();
        Assert.Equal(16, data.GetProperty("created").GetInt32());
        var first = data.GetProperty("data")[0];
        Assert.Equal(16, data.GetProperty("data").GetArrayLength());
        Assert.Equal("BULK-W-BZ-A01-R01-S01-B01", first.GetProperty("barcode").GetString());
        Assert.Equal("BULK-W-BZ-A01-R01-S01-B01", first.GetProperty("full_path_code").GetString());
        var rows = (await bins.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(16, rows.Count);
        Assert.Contains(rows, r => string.Equals(r.GetProperty("code").GetString(), "S02-B02", StringComparison.Ordinal));
        Assert.All(rows, r => Assert.Equal("storage", r.GetProperty("bin_type").GetString()));
        var zone = Assert.Single((await zones.DataAsync()).EnumerateArray());
        Assert.Equal(("BZ", "Bulk zone", "cold", 16), (zone.GetProperty("code").GetString(), zone.GetProperty("name").GetString(), zone.GetProperty("zone_type").GetString(), zone.GetProperty("bins_count").GetInt32()));
    }

    [Fact]
    public async Task Bulk_ReportsOnlyTheFirstFiftyBins_AndRefusesARepeatedLayout()
    {
        var world = await factory.SeedInventoryWorldAsync("LocBulkMany");
        var warehouse = await factory.AddPlainWarehouseAsync(world.Tenant, "BULK-M");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { zone_code = "MZ", aisles = 3, racks = 5, shelves = 2, bins = 2 };

        using var first = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", body);
        using var again = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", body);

        var data = await first.DataAsync();
        Assert.Equal((60, 50), (data.GetProperty("created").GetInt32(), data.GetProperty("data").GetArrayLength()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var error = (await again.ReadJsonAsync()).GetProperty("errors").GetProperty("aisles")[0].GetString()!;
        Assert.StartsWith("Bin barcodes already exist: BULK-M-MZ-A01-R01-S01-B01, ", error, StringComparison.Ordinal);
        Assert.EndsWith(", ....", error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Bulk_ValidatesTheLayout_AndNeedsAManager()
    {
        var world = await factory.SeedInventoryWorldAsync("LocBulkRules");
        var warehouse = await factory.AddPlainWarehouseAsync(world.Tenant, "BULK-R");
        var longWarehouse = await factory.AddPlainWarehouseAsync(world.Tenant, new string('w', 50));
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", new { });
        using var tooMany = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", new { zone_code = "Z", aisles = 100, racks = 100, shelves = 1, bins = 1 });
        using var invalid = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", new { zone_code = new string('z', 51), zone_name = new string('n', 101), zone_type = "moon", aisles = 0, racks = 5001, shelves = 1, bins = 1, max_weight_kg = 0, max_volume_cbm = 0, max_quantity = 0, length_cm = 0, width_cm = 0, height_cm = 0, spacing = 0, storage_type = "moon", min_temp_c = -81, max_temp_c = 81, abc_velocity_class = "D", max_handling_units = 1001 });
        using var temperatures = await owner.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", new { zone_code = "Z", aisles = 1, racks = 1, shelves = 1, bins = 1, min_temp_c = 10, max_temp_c = 5 });
        using var longCode = await owner.PostAsJsonAsync($"{Root}/{longWarehouse}/locations/bulk", new { zone_code = new string('z', 50), aisles = 1, racks = 1, shelves = 1, bins = 1 });
        using var notManager = await member.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", new { zone_code = "Z", aisles = 1, racks = 1, shelves = 1, bins = 1 });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/locations/bulk", new { zone_code = "Z", aisles = 1, racks = 1, shelves = 1, bins = 1 });
        using var readOnly = await reader.PostAsJsonAsync($"{Root}/{warehouse}/locations/bulk", new { zone_code = "Z", aisles = 1, racks = 1, shelves = 1, bins = 1 });

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "zone_code", "aisles", "racks", "shelves", "bins" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal("A bulk generation creates at most 5000 bins; this layout would create 10000.", (await tooMany.ReadJsonAsync()).GetProperty("errors").GetProperty("aisles")[0].GetString());
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "zone_code", "zone_name", "zone_type", "aisles", "racks", "max_weight_kg", "max_volume_cbm", "max_quantity", "length_cm", "width_cm", "height_cm", "spacing", "storage_type", "min_temp_c", "max_temp_c", "abc_velocity_class", "max_handling_units" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await temperatures.ReadJsonAsync()).GetProperty("errors").TryGetProperty("max_temp_c", out _));
        Assert.True((await longCode.ReadJsonAsync()).GetProperty("errors").TryGetProperty("zone_code", out _));
        Assert.Equal(HttpStatusCode.Forbidden, notManager.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    [Fact]
    public async Task UpdateZone_RenamesTheZone_AndChangesItsType()
    {
        var world = await factory.SeedInventoryWorldAsync("ZoneUpdate");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var zone = await ZoneOfAsync(owner, stock.Warehouse);

        using var renamed = await owner.PatchAsJsonAsync($"{Zones}/{zone}", new { name = "Old racks" });
        using var retyped = await owner.PatchAsJsonAsync($"{Zones}/{zone}", new { zone_type = "scrap_expired" });
        using var untouched = await owner.PatchAsJsonAsync($"{Zones}/{zone}", new { });

        var first = await renamed.DataAsync();
        Assert.Equal((zone, stock.Warehouse.ToString(), "Z1", "Old racks", "storage", 2), (first.GetProperty("id").GetString(), first.GetProperty("warehouse_id").GetString(), first.GetProperty("code").GetString(), first.GetProperty("name").GetString(), first.GetProperty("zone_type").GetString(), first.GetProperty("bins_count").GetInt32()));
        var second = await retyped.DataAsync();
        Assert.Equal(("Old racks", "scrap_expired"), (second.GetProperty("name").GetString(), second.GetProperty("zone_type").GetString()));
        Assert.Equal(("Old racks", "scrap_expired"), ((await untouched.DataAsync()).GetProperty("name").GetString(), (await untouched.DataAsync()).GetProperty("zone_type").GetString()));
    }

    [Fact]
    public async Task UpdateZone_ValidatesTheBody_AndFindsTheZone()
    {
        var world = await factory.SeedInventoryWorldAsync("ZoneRules");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreignWorld = await factory.SeedInventoryWorldAsync("ZoneForeign");
        var foreign = await factory.SeedStockAsync(foreignWorld.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var outsider = await factory.CreateBearerClientAsync(foreignWorld.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var zone = await ZoneOfAsync(owner, stock.Warehouse);
        var foreignZone = await ZoneOfAsync(outsider, foreign.Warehouse);

        using var nulls = await owner.PatchAsJsonAsync($"{Zones}/{zone}", new { name = (string?)null, zone_type = (string?)null });
        using var invalid = await owner.PatchAsJsonAsync($"{Zones}/{zone}", new { name = new string('n', 101), zone_type = "bulk" });
        using var unknown = await owner.PatchAsJsonAsync($"{Zones}/{Guid.NewGuid()}", new { name = "Ghost" });
        using var foreignPatch = await owner.PatchAsJsonAsync($"{Zones}/{foreignZone}", new { name = "Stolen" });
        using var forbidden = await reader.PatchAsJsonAsync($"{Zones}/{zone}", new { name = "Read only" });

        var nullErrors = (await nulls.ReadJsonAsync()).GetProperty("errors");
        Assert.True(nullErrors.TryGetProperty("name", out _));
        Assert.True(nullErrors.TryGetProperty("zone_type", out _));
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        Assert.True(invalidErrors.TryGetProperty("name", out _));
        Assert.True(invalidErrors.TryGetProperty("zone_type", out _));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static async Task<string> ZoneOfAsync(HttpClient client, Guid warehouse)
    {
        using var response = await client.GetAtAsync($"{Root}/{warehouse}/zones");
        return Assert.Single((await response.DataAsync()).EnumerateArray()).GetProperty("id").GetString()!;
    }
}
