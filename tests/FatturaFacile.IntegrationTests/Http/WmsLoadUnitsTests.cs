// <copyright file="WmsLoadUnitsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The load units of the WMS module: creation with its defaults and identifiers, listing and filtering, the rolled-up weights, deletion
/// rules, validation, access, the isolation between companies and the command center counts.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsLoadUnitsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Units = "/api/v1/wms/load-units";

    [Fact]
    public async Task Store_CreatesAnEmptyUnit_WithTheDefaultsOfItsContainerType()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);

        using var first = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "euro_pallet" });
        using var second = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "carton" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var pallet = await first.ReportDataAsync();
        Assert.Equal(("LPN-000001", "euro_pallet", "created", 25m, 120m, 80m, false), (pallet.GetProperty("lpn").GetString(), pallet.GetProperty("container_type").GetString(), pallet.GetProperty("status").GetString(), pallet.GetProperty("tare_weight_kg").GetDecimal(), pallet.GetProperty("length_cm").GetDecimal(), pallet.GetProperty("width_cm").GetDecimal(), pallet.GetProperty("is_hazmat").GetBoolean()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (pallet.GetProperty("max_weight_kg").ValueKind, pallet.GetProperty("height_cm").ValueKind, pallet.GetProperty("bin_id").ValueKind, pallet.GetProperty("parent_load_unit_id").ValueKind, pallet.GetProperty("notes").ValueKind));
        Assert.True(IsSscc(pallet.GetProperty("sscc").GetString()!, 1));
        var metrics = pallet.GetProperty("metrics");
        Assert.Equal((0m, 25m, 0m, 0, 1, 0m), (metrics.GetProperty("net_weight_kg").GetDecimal(), metrics.GetProperty("gross_weight_kg").GetDecimal(), metrics.GetProperty("volume_m3").GetDecimal(), metrics.GetProperty("item_lines").GetInt32(), metrics.GetProperty("units").GetInt32(), metrics.GetProperty("quantity").GetDecimal()));
        Assert.StartsWith("FLOOR-", pallet.GetProperty("warehouse").GetProperty("code").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var carton = await second.ReportDataAsync();
        Assert.Equal(("LPN-000002", 0.2m), (carton.GetProperty("lpn").GetString(), carton.GetProperty("tare_weight_kg").GetDecimal()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (carton.GetProperty("length_cm").ValueKind, carton.GetProperty("width_cm").ValueKind));
        Assert.True(IsSscc(carton.GetProperty("sscc").GetString()!, 2));
    }

    [Fact]
    public async Task Store_KeepsTheGivenValues_AndComputesTheEnvelopeVolume()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuValues");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);

        using var response = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, bin_id = floor.Storage, container_type = "tote", lpn = "MY-LPN.1", tare_weight_kg = 3, max_weight_kg = 100.5, length_cm = 10, width_cm = 20, height_cm = 30, is_hazmat = true, notes = "Fragile" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var unit = await response.ReportDataAsync();
        Assert.Equal(("MY-LPN.1", 3m, 100.5m, 10m, 20m, 30m, true, "Fragile"), (unit.GetProperty("lpn").GetString(), unit.GetProperty("tare_weight_kg").GetDecimal(), unit.GetProperty("max_weight_kg").GetDecimal(), unit.GetProperty("length_cm").GetDecimal(), unit.GetProperty("width_cm").GetDecimal(), unit.GetProperty("height_cm").GetDecimal(), unit.GetProperty("is_hazmat").GetBoolean(), unit.GetProperty("notes").GetString()));
        Assert.Equal(("S1", floor.Storage.ToString()), (unit.GetProperty("bin").GetProperty("code").GetString(), unit.GetProperty("bin_id").GetString()));
        Assert.StartsWith("BC-S1-", unit.GetProperty("bin").GetProperty("barcode").GetString(), StringComparison.Ordinal);
        Assert.Equal(0.006m, unit.GetProperty("metrics").GetProperty("volume_m3").GetDecimal());
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuInvalid");
        var other = await factory.SeedInvoicingWorldAsync("LuInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var elsewhere = await factory.AddWarehouseAsync(world.Tenant, "Elsewhere");
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Foreign");
        var taken = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = "TAKEN-1" });
        Assert.NotEqual(Guid.Empty, taken);

        using var empty = await client.PostAsJsonAsync(Units, new { });
        using var invalid = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "bag", lpn = "bad lpn!", tare_weight_kg = -1, max_weight_kg = 0, length_cm = 0, width_cm = 0, height_cm = 0, notes = new string('n', 5001) });
        using var longLpn = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = new string('a', 41), tare_weight_kg = 10_000_000, max_weight_kg = 10_000_000, length_cm = 1_000_000 });
        using var typed = await client.PostAsJsonAsync(Units, new { warehouse_id = "nope", bin_id = "nope", container_type = 5, lpn = 5, tare_weight_kg = "heavy", is_hazmat = "maybe", notes = 5 });
        using var unknown = await client.PostAsJsonAsync(Units, new { warehouse_id = Guid.NewGuid(), bin_id = Guid.NewGuid(), container_type = "tote" });
        using var foreign = await client.PostAsJsonAsync(Units, new { warehouse_id = foreignWarehouse, container_type = "tote" });
        using var duplicate = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = "TAKEN-1" });
        using var otherWarehouse = await client.PostAsJsonAsync(Units, new { warehouse_id = elsewhere, bin_id = floor.Storage, container_type = "tote" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "container_type");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("container_type", "lpn", "tare_weight_kg", "max_weight_kg", "length_cm", "width_cm", "height_cm", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longLpn.StatusCode);
        (await longLpn.ReadJsonAsync()).AssertErrors("lpn", "tare_weight_kg", "max_weight_kg", "length_cm");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "bin_id", "container_type", "lpn", "tare_weight_kg", "is_hazmat", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id", "bin_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("lpn");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherWarehouse.StatusCode);
        (await otherWarehouse.ReadJsonAsync()).AssertErrors("bin_id");
    }

    [Fact]
    public async Task Index_FiltersSortsAndRollsUpTheUnits_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var elsewhere = await factory.AddWarehouseAsync(world.Tenant, "Elsewhere");
        var item = await factory.AddStockItemAsync(world.Tenant, "LU-ITEM");
        var alpha = await CreateAsync(client, new { warehouse_id = floor.Warehouse, bin_id = floor.Storage, container_type = "euro_pallet", lpn = "ALPHA-1" });
        var beta = await CreateAsync(client, new { warehouse_id = elsewhere, container_type = "carton", lpn = "BETA-2" });
        var gamma = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "carton", lpn = "GAMMA-3" });
        await factory.NestAsync(gamma, alpha);
        await factory.PackAsync(world.Tenant, alpha, item, 2m);
        await factory.PackAsync(world.Tenant, gamma, item, 4m);
        await factory.SetLoadUnitStatusAsync(beta, WmsLoadUnitStatuses.Sealed);

        var all = await LpnsAsync(client, string.Empty);
        var byWarehouse = await LpnsAsync(client, $"?warehouse_id={elsewhere}");
        var byBin = await LpnsAsync(client, $"?bin_id={floor.Storage}");
        var byStatus = await LpnsAsync(client, "?status=sealed");
        var byType = await LpnsAsync(client, "?container_type=carton&sort_by=lpn&sort_dir=asc");
        var byLpn = await LpnsAsync(client, "?search=gamma");
        var bySscc = await LpnsAsync(client, "?search=" + await SsccOfAsync(client, beta));
        using var rolled = await client.GetAtAsync(Units + "?search=alpha");
        using var badWarehouse = await client.GetAtAsync($"{Units}?warehouse_id=nope");
        using var badBin = await client.GetAtAsync($"{Units}?bin_id=nope");
        using var badStatus = await client.GetAtAsync($"{Units}?status={new string('s', 21)}");
        using var badType = await client.GetAtAsync($"{Units}?container_type={new string('t', 31)}");
        using var badSearch = await client.GetAtAsync($"{Units}?search={new string('q', 101)}");

        Assert.Equal(["GAMMA-3", "BETA-2", "ALPHA-1"], all);
        Assert.Equal(["BETA-2"], byWarehouse);
        Assert.Equal(["ALPHA-1"], byBin);
        Assert.Equal(["BETA-2"], byStatus);
        Assert.Equal(["BETA-2", "GAMMA-3"], byType);
        Assert.Equal(["GAMMA-3"], byLpn);
        Assert.Equal(["BETA-2"], bySscc);
        var metrics = (await rolled.ReadJsonAsync()).GetProperty("data")[0].GetProperty("metrics");
        Assert.Equal((15m, 40.2m, 0.06m, 2, 2, 6m), (metrics.GetProperty("net_weight_kg").GetDecimal(), metrics.GetProperty("gross_weight_kg").GetDecimal(), metrics.GetProperty("volume_m3").GetDecimal(), metrics.GetProperty("item_lines").GetInt32(), metrics.GetProperty("units").GetInt32(), metrics.GetProperty("quantity").GetDecimal()));
        foreach (var (response, field) in new[] { (badWarehouse, "warehouse_id"), (badBin, "bin_id"), (badStatus, "status"), (badType, "container_type"), (badSearch, "search") })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            (await response.ReadJsonAsync()).AssertErrors(field);
        }
    }

    [Fact]
    public async Task Show_ReadsAUnit_AndDeleteOnlyTakesAwayAnEmptyOne()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var item = await factory.AddStockItemAsync(world.Tenant, "LU-DEL");
        var empty = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = "EMPTY-1" });
        var full = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = "FULL-1" });
        var parent = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "euro_pallet", lpn = "PARENT-1" });
        var child = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = "CHILD-1" });
        var staged = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = "STAGED-1" });
        var shipped = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = "SHIPPED-1" });
        await factory.PackAsync(world.Tenant, full, item, 1m);
        await factory.NestAsync(child, parent);
        await factory.SetLoadUnitStatusAsync(staged, WmsLoadUnitStatuses.Staged);
        await factory.SetLoadUnitStatusAsync(shipped, WmsLoadUnitStatuses.Shipped);

        using var shown = await client.GetAtAsync($"{Units}/{empty}");
        using var deleteFull = await client.DeleteAtAsync($"{Units}/{full}");
        using var deleteParent = await client.DeleteAtAsync($"{Units}/{parent}");
        using var deleteStaged = await client.DeleteAtAsync($"{Units}/{staged}");
        using var deleteShipped = await client.DeleteAtAsync($"{Units}/{shipped}");
        using var deleteEmpty = await client.DeleteAtAsync($"{Units}/{empty}");
        using var deleteChild = await client.DeleteAtAsync($"{Units}/{child}");
        using var deleteAgain = await client.DeleteAtAsync($"{Units}/{empty}");
        using var gone = await client.GetAtAsync($"{Units}/{empty}");
        using var reuse = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "tote", lpn = "EMPTY-1" });

        Assert.Equal("EMPTY-1", (await shown.ReportDataAsync()).GetProperty("lpn").GetString());
        foreach (var refused in new[] { deleteFull, deleteParent, deleteStaged, deleteShipped })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        }

        Assert.Equal(HttpStatusCode.NoContent, deleteEmpty.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleteChild.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reuse.StatusCode);
    }

    [Fact]
    public async Task LoadUnits_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuAccess");
        var other = await factory.SeedInvoicingWorldAsync("LuAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "LuDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var unit = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote" });

        using var crossShow = await foreign.GetAtAsync($"{Units}/{unit}");
        using var crossDelete = await foreign.DeleteAtAsync($"{Units}/{unit}");
        using var crossStore = await foreign.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "tote" });
        using var crossList = await foreign.GetAtAsync(Units);
        using var deniedList = await denied.GetAtAsync(Units);
        using var readerList = await reader.GetAtAsync(Units);
        using var readerShow = await reader.GetAtAsync($"{Units}/{unit}");
        using var readerStore = await reader.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "tote" });
        using var readerDelete = await reader.DeleteAtAsync($"{Units}/{unit}");
        using var anonymousList = await anonymous.GetAtAsync(Units);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossStore.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    [Fact]
    public async Task TheCommandCenter_CountsTheLoadUnitsByStatus_AndTheStagedOnes()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuOverview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var elsewhere = await factory.AddWarehouseAsync(world.Tenant, "Elsewhere");
        var created = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote" });
        var staged = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote" });
        var nested = await CreateAsync(client, new { warehouse_id = floor.Warehouse, container_type = "tote" });
        var foreignStaged = await CreateAsync(client, new { warehouse_id = elsewhere, container_type = "tote" });
        await factory.SetLoadUnitStatusAsync(staged, WmsLoadUnitStatuses.Staged);
        await factory.SetLoadUnitStatusAsync(nested, WmsLoadUnitStatuses.Staged);
        await factory.NestAsync(nested, staged);
        await factory.SetLoadUnitStatusAsync(foreignStaged, WmsLoadUnitStatuses.Staged);

        using var overview = await client.GetAtAsync($"/api/v1/wms/enterprise/overview?warehouse_id={floor.Warehouse}");

        Assert.NotEqual(created, staged);
        var data = await overview.ReportDataAsync();
        var counts = data.GetProperty("load_units");
        Assert.Equal((1, 2, 0, 1), (counts.GetProperty("created").GetInt32(), counts.GetProperty("staged").GetInt32(), counts.GetProperty("shipped").GetInt32(), data.GetProperty("staged_units").GetInt32()));
    }

    private static bool IsSscc(string value, int serial)
    {
        if (value.Length != 18 || !value.All(char.IsAsciiDigit) || !value.StartsWith("30000000", StringComparison.Ordinal))
        {
            return false;
        }

        var expectedSerial = serial.ToString("D9", CultureInfo.InvariantCulture);
        if (!string.Equals(value[8..17], expectedSerial, StringComparison.Ordinal))
        {
            return false;
        }

        var sum = 0;
        var weight = 3;
        for (var index = 16; index >= 0; index--)
        {
            sum += (value[index] - '0') * weight;
            weight = weight == 3 ? 1 : 3;
        }

        return (10 - (sum % 10)) % 10 == value[17] - '0';
    }

    private static async Task<Guid> CreateAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Units, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string> SsccOfAsync(HttpClient client, Guid unit)
    {
        using var response = await client.GetAtAsync($"{Units}/{unit}");
        return (await response.ReportDataAsync()).GetProperty("sscc").GetString()!;
    }

    private static async Task<string[]> LpnsAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Units + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(d => d.GetProperty("lpn").GetString()!)];
    }
}
