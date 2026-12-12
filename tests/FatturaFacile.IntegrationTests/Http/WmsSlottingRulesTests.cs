// <copyright file="WmsSlottingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The slotting rules of the WMS module: creation with its defaults, listing and filtering, change, deletion, validation, access and the
/// isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsSlottingRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rules = "/api/v1/wms/slotting-rules";

    [Fact]
    public async Task Store_CreatesARuleWithItsDefaults_AndKeepsTheGivenValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("SrStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "North");
        var zone = await AddZoneAsync(world.Tenant, warehouse, "ZF");

        using var plain = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Default rule", target_bin_type = "storage" });
        using var full = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Fast movers", abc_class = "A", min_velocity = 10.5, max_velocity = 99.1234, target_bin_type = "picking", target_zone_id = zone, priority = 5, is_active = false, notes = "Near the dock" });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal((warehouse.ToString(), "Default rule", "storage", 100, true), (created.GetProperty("warehouse_id").GetString(), created.GetProperty("name").GetString(), created.GetProperty("target_bin_type").GetString(), created.GetProperty("priority").GetInt32(), created.GetProperty("is_active").GetBoolean()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (created.GetProperty("abc_class").ValueKind, created.GetProperty("min_velocity").ValueKind, created.GetProperty("max_velocity").ValueKind, created.GetProperty("target_zone_id").ValueKind, created.GetProperty("notes").ValueKind));
        Assert.Equal(("NORTH", "North"), (created.GetProperty("warehouse").GetProperty("code").GetString(), created.GetProperty("warehouse").GetProperty("name").GetString()));
        var detailed = await full.ReportDataAsync();
        Assert.Equal(("A", 10.5m, 99.1234m, "picking", zone.ToString(), 5, false, "Near the dock"), (detailed.GetProperty("abc_class").GetString(), detailed.GetProperty("min_velocity").GetDecimal(), detailed.GetProperty("max_velocity").GetDecimal(), detailed.GetProperty("target_bin_type").GetString(), detailed.GetProperty("target_zone_id").GetString(), detailed.GetProperty("priority").GetInt32(), detailed.GetProperty("is_active").GetBoolean(), detailed.GetProperty("notes").GetString()));
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues_AndMinimumAboveMaximum()
    {
        var world = await factory.SeedInvoicingWorldAsync("SrInvalid");
        var other = await factory.SeedInvoicingWorldAsync("SrInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Own");
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var foreignZone = await AddZoneAsync(other.Tenant, foreignWarehouse, "ZX");

        using var empty = await client.PostAsJsonAsync(Rules, new { });
        using var invalid = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = new string('n', 121), abc_class = "D", min_velocity = -1, max_velocity = 10_000_000_000m, target_bin_type = "attic", priority = 1001, notes = new string('x', 5001) });
        using var negativePriority = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Low", target_bin_type = "bulk", priority = -1 });
        using var typed = await client.PostAsJsonAsync(Rules, new { warehouse_id = "not-a-uuid", name = 5, min_velocity = "fast", target_bin_type = 3, target_zone_id = "zone", is_active = "maybe" });
        using var nulls = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Nulls", target_bin_type = "bulk", priority = (int?)null, is_active = (bool?)null });
        using var unknown = await client.PostAsJsonAsync(Rules, new { warehouse_id = Guid.NewGuid(), name = "Unknown", target_bin_type = "bulk", target_zone_id = Guid.NewGuid() });
        using var foreign = await client.PostAsJsonAsync(Rules, new { warehouse_id = foreignWarehouse, name = "Foreign", target_bin_type = "bulk", target_zone_id = foreignZone });
        using var bounds = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Bounds", target_bin_type = "bulk", min_velocity = 5, max_velocity = 4 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "name", "target_bin_type");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "abc_class", "min_velocity", "max_velocity", "target_bin_type", "priority", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negativePriority.StatusCode);
        (await negativePriority.ReadJsonAsync()).AssertErrors("priority");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "name", "min_velocity", "target_bin_type", "target_zone_id", "is_active");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("priority", "is_active");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id", "target_zone_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("warehouse_id", "target_zone_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bounds.StatusCode);
        (await bounds.ReadJsonAsync()).AssertErrors("min_velocity");
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheRules_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("SrIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        _ = await CreateAsync(client, north, "Alpha", 30, "A");
        _ = await CreateAsync(client, north, "Bravo", 10, "B");
        _ = await CreateAsync(client, south, "Charlie", 20, "A", isActive: false);

        var all = await NamesAsync(client, string.Empty);
        var byWarehouse = await NamesAsync(client, $"?warehouse_id={south}");
        var byClass = await NamesAsync(client, "?abc_class=A");
        var inactive = await NamesAsync(client, "?is_active=false");
        var active = await NamesAsync(client, "?is_active=1");
        var byName = await NamesAsync(client, "?search=ARL");
        var sorted = await NamesAsync(client, "?sort_by=name&sort_dir=desc");
        using var paged = await client.GetAtAsync(Rules + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Rules + "?grid_values=abc_class");
        using var invalid = await client.GetAtAsync(Rules + "?warehouse_id=x&abc_class=Z&is_active=maybe&search=" + new string('s', 101));

        Assert.Equal(["Bravo", "Charlie", "Alpha"], all);
        Assert.Equal(["Charlie"], byWarehouse);
        Assert.Equal(["Charlie", "Alpha"], byClass);
        Assert.Equal(["Charlie"], inactive);
        Assert.Equal(["Bravo", "Alpha"], active);
        Assert.Equal(["Charlie"], byName);
        Assert.Equal(["Charlie", "Bravo", "Alpha"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("Charlie", 3), (page.GetProperty("data")[0].GetProperty("name").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "abc_class", "is_active", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndChecksTheBoundsAgainstTheStoredValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("SrUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var other = await factory.AddWarehouseAsync(world.Tenant, "Other");
        var zone = await AddZoneAsync(world.Tenant, warehouse, "ZU");
        using var seeded = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Seed", abc_class = "B", min_velocity = 5, max_velocity = 20, target_bin_type = "bulk", target_zone_id = zone, notes = "Keep" });
        var id = Guid.Parse((await seeded.ReportDataAsync()).GetProperty("id").GetString()!);

        using var changed = await client.PutAsJsonAsync($"{Rules}/{id}", new { name = "Renamed", target_bin_type = "picking", priority = 3, is_active = false, warehouse_id = other });
        using var untouched = await client.PutAsJsonAsync($"{Rules}/{id}", new { });
        using var raised = await client.PutAsJsonAsync($"{Rules}/{id}", new { min_velocity = 8, max_velocity = 9 });
        using var aboveStoredMax = await client.PutAsJsonAsync($"{Rules}/{id}", new { min_velocity = 10 });
        using var belowStoredMin = await client.PutAsJsonAsync($"{Rules}/{id}", new { max_velocity = 7 });
        using var cleared = await client.PutAsJsonAsync($"{Rules}/{id}", new { abc_class = (string?)null, min_velocity = (decimal?)null, max_velocity = (decimal?)null, target_zone_id = (Guid?)null, notes = (string?)null });
        using var invalid = await client.PutAsJsonAsync($"{Rules}/{id}", new { name = new string('n', 121), abc_class = "Z", target_bin_type = "attic", target_zone_id = Guid.NewGuid() });
        using var nulls = await client.PutAsJsonAsync($"{Rules}/{id}", new { name = (string?)null, target_bin_type = (string?)null });
        using var unknown = await client.PutAsJsonAsync($"{Rules}/{Guid.NewGuid()}", new { name = "Z" });

        var data = await changed.ReportDataAsync();
        Assert.Equal(("Renamed", "picking", 3, false, "B", zone.ToString(), "Keep", warehouse.ToString()), (data.GetProperty("name").GetString(), data.GetProperty("target_bin_type").GetString(), data.GetProperty("priority").GetInt32(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("abc_class").GetString(), data.GetProperty("target_zone_id").GetString(), data.GetProperty("notes").GetString(), data.GetProperty("warehouse_id").GetString()));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        var resized = await raised.ReportDataAsync();
        Assert.Equal((8m, 9m), (resized.GetProperty("min_velocity").GetDecimal(), resized.GetProperty("max_velocity").GetDecimal()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, aboveStoredMax.StatusCode);
        (await aboveStoredMax.ReadJsonAsync()).AssertErrors("min_velocity");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, belowStoredMin.StatusCode);
        (await belowStoredMin.ReadJsonAsync()).AssertErrors("min_velocity");
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (blank.GetProperty("abc_class").ValueKind, blank.GetProperty("min_velocity").ValueKind, blank.GetProperty("max_velocity").ValueKind, blank.GetProperty("target_zone_id").ValueKind, blank.GetProperty("notes").ValueKind));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "abc_class", "target_bin_type", "target_zone_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("name", "target_bin_type");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Show_AndDestroy_ReadAndRemoveARule()
    {
        var world = await factory.SeedInvoicingWorldAsync("SrShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "Shown", 50, "C");

        using var shown = await client.GetAtAsync($"{Rules}/{id}");
        using var deleted = await client.DeleteAtAsync($"{Rules}/{id}");
        using var again = await client.DeleteAtAsync($"{Rules}/{id}");
        using var gone = await client.GetAtAsync($"{Rules}/{id}");

        Assert.Equal("Shown", (await shown.ReportDataAsync()).GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Rules_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("SrAccess");
        var other = await factory.SeedInvoicingWorldAsync("SrAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "SrDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "Private", 1, "A");

        using var crossShow = await foreign.GetAtAsync($"{Rules}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Rules}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Rules}/{id}");
        using var crossList = await foreign.GetAtAsync(Rules);
        using var deniedList = await denied.GetAtAsync(Rules);
        using var readerList = await reader.GetAtAsync(Rules);
        using var readerShow = await reader.GetAtAsync($"{Rules}/{id}");
        using var readerStore = await reader.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Nope", target_bin_type = "bulk" });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Rules}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Rules}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Rules);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, Guid warehouse, string name, int priority, string abcClass, bool isActive = true)
    {
        using var response = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name, priority, abc_class = abcClass, target_bin_type = "storage", is_active = isActive });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> NamesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Rules + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("name").GetString()!)];
    }

    private Task<Guid> AddZoneAsync(Guid tenant, Guid warehouse, string code) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var zone = new WarehouseZone(warehouse, code, "Zone " + code);
            zone.AssignTenant(tenant);
            _ = ctx.WarehouseZones.Add(zone);
            _ = await ctx.SaveChangesAsync();
            return zone.Id;
        });
}
