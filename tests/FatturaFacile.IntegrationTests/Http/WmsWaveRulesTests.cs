// <copyright file="WmsWaveRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The wave rules of the WMS module: creation with its defaults, listing and filtering, change, deletion, validation, access and the
/// isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsWaveRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rules = "/api/v1/wms/wave-rules";

    [Fact]
    public async Task Store_CreatesARuleWithItsDefaults_AndKeepsTheGivenValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WrStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "North");

        using var plain = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Default rule" });
        using var full = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Full rule", min_priority = 5, due_within_hours = 24, reference_prefix = "SO-", min_tasks = 2, max_tasks = 10, priority = 7, is_active = false, notes = "Morning wave" });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal((warehouse.ToString(), "Default rule", 1, 50, 100, true), (created.GetProperty("warehouse_id").GetString(), created.GetProperty("name").GetString(), created.GetProperty("min_tasks").GetInt32(), created.GetProperty("max_tasks").GetInt32(), created.GetProperty("priority").GetInt32(), created.GetProperty("is_active").GetBoolean()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (created.GetProperty("min_priority").ValueKind, created.GetProperty("due_within_hours").ValueKind, created.GetProperty("reference_prefix").ValueKind, created.GetProperty("notes").ValueKind));
        Assert.Equal(("NORTH", "North"), (created.GetProperty("warehouse").GetProperty("code").GetString(), created.GetProperty("warehouse").GetProperty("name").GetString()));
        var detailed = await full.ReportDataAsync();
        Assert.Equal((5, 24, "SO-", 2, 10, 7, false, "Morning wave"), (detailed.GetProperty("min_priority").GetInt32(), detailed.GetProperty("due_within_hours").GetInt32(), detailed.GetProperty("reference_prefix").GetString(), detailed.GetProperty("min_tasks").GetInt32(), detailed.GetProperty("max_tasks").GetInt32(), detailed.GetProperty("priority").GetInt32(), detailed.GetProperty("is_active").GetBoolean(), detailed.GetProperty("notes").GetString()));
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues_AndMinimumAboveMaximum()
    {
        var world = await factory.SeedInvoicingWorldAsync("WrInvalid");
        var other = await factory.SeedInvoicingWorldAsync("WrInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Own");
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");

        using var empty = await client.PostAsJsonAsync(Rules, new { });
        using var low = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Low", min_priority = -1, due_within_hours = -1, min_tasks = 0, max_tasks = 0, priority = -1 });
        using var high = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = new string('n', 121), min_priority = 101, due_within_hours = 721, reference_prefix = new string('p', 61), min_tasks = 1001, max_tasks = 1001, priority = 1001, notes = new string('x', 5001) });
        using var typed = await client.PostAsJsonAsync(Rules, new { warehouse_id = "not-a-uuid", name = 5, min_priority = "x", max_tasks = "many", is_active = "maybe" });
        using var nulls = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Nulls", min_tasks = (int?)null, priority = (int?)null, is_active = (bool?)null });
        using var unknown = await client.PostAsJsonAsync(Rules, new { warehouse_id = Guid.NewGuid(), name = "Unknown" });
        using var foreign = await client.PostAsJsonAsync(Rules, new { warehouse_id = foreignWarehouse, name = "Foreign" });
        using var bounds = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Bounds", min_tasks = 10, max_tasks = 5 });
        using var defaultMax = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Above default", min_tasks = 60 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "name");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, low.StatusCode);
        (await low.ReadJsonAsync()).AssertErrors("min_priority", "due_within_hours", "min_tasks", "max_tasks", "priority");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, high.StatusCode);
        (await high.ReadJsonAsync()).AssertErrors("name", "min_priority", "due_within_hours", "reference_prefix", "min_tasks", "max_tasks", "priority", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "name", "min_priority", "max_tasks", "is_active");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("min_tasks", "priority", "is_active");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bounds.StatusCode);
        (await bounds.ReadJsonAsync()).AssertErrors("min_tasks");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, defaultMax.StatusCode);
        (await defaultMax.ReadJsonAsync()).AssertErrors("min_tasks");
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheRules_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WrIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        _ = await CreateAsync(client, north, "Alpha", 30);
        _ = await CreateAsync(client, north, "Bravo", 10);
        _ = await CreateAsync(client, south, "Charlie", 20, isActive: false);

        var all = await NamesAsync(client, string.Empty);
        var byWarehouse = await NamesAsync(client, $"?warehouse_id={south}");
        var inactive = await NamesAsync(client, "?is_active=false");
        var active = await NamesAsync(client, "?is_active=1");
        var byName = await NamesAsync(client, "?search=ARL");
        var sorted = await NamesAsync(client, "?sort_by=name&sort_dir=desc");
        using var paged = await client.GetAtAsync(Rules + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Rules + "?grid_values=name");
        using var invalid = await client.GetAtAsync(Rules + "?warehouse_id=x&is_active=maybe&search=" + new string('s', 101));

        Assert.Equal(["Bravo", "Charlie", "Alpha"], all);
        Assert.Equal(["Charlie"], byWarehouse);
        Assert.Equal(["Charlie"], inactive);
        Assert.Equal(["Bravo", "Alpha"], active);
        Assert.Equal(["Charlie"], byName);
        Assert.Equal(["Charlie", "Bravo", "Alpha"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("Charlie", 3), (page.GetProperty("data")[0].GetProperty("name").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "is_active", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndChecksTheBoundsAgainstTheStoredValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WrUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var other = await factory.AddWarehouseAsync(world.Tenant, "Other");
        using var seeded = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Seed", min_priority = 4, due_within_hours = 12, reference_prefix = "A-", min_tasks = 5, max_tasks = 20, notes = "Keep" });
        var id = Guid.Parse((await seeded.ReportDataAsync()).GetProperty("id").GetString()!);

        using var changed = await client.PutAsJsonAsync($"{Rules}/{id}", new { name = "Renamed", priority = 3, is_active = false, warehouse_id = other });
        using var untouched = await client.PutAsJsonAsync($"{Rules}/{id}", new { });
        using var cleared = await client.PutAsJsonAsync($"{Rules}/{id}", new { min_priority = (int?)null, due_within_hours = (int?)null, reference_prefix = (string?)null, notes = (string?)null });
        using var raised = await client.PutAsJsonAsync($"{Rules}/{id}", new { min_tasks = 8, max_tasks = 9 });
        using var aboveStoredMax = await client.PutAsJsonAsync($"{Rules}/{id}", new { min_tasks = 10 });
        using var belowStoredMin = await client.PutAsJsonAsync($"{Rules}/{id}", new { max_tasks = 7 });
        using var invalid = await client.PutAsJsonAsync($"{Rules}/{id}", new { name = new string('n', 121), min_tasks = 0 });
        using var nulls = await client.PutAsJsonAsync($"{Rules}/{id}", new { name = (string?)null, priority = (int?)null });
        using var unknown = await client.PutAsJsonAsync($"{Rules}/{Guid.NewGuid()}", new { name = "Z" });

        var data = await changed.ReportDataAsync();
        Assert.Equal(("Renamed", 3, false, 4, 12, "A-", "Keep", warehouse.ToString()), (data.GetProperty("name").GetString(), data.GetProperty("priority").GetInt32(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("min_priority").GetInt32(), data.GetProperty("due_within_hours").GetInt32(), data.GetProperty("reference_prefix").GetString(), data.GetProperty("notes").GetString(), data.GetProperty("warehouse_id").GetString()));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (blank.GetProperty("min_priority").ValueKind, blank.GetProperty("due_within_hours").ValueKind, blank.GetProperty("reference_prefix").ValueKind, blank.GetProperty("notes").ValueKind));
        var resized = await raised.ReportDataAsync();
        Assert.Equal((8, 9), (resized.GetProperty("min_tasks").GetInt32(), resized.GetProperty("max_tasks").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, aboveStoredMax.StatusCode);
        (await aboveStoredMax.ReadJsonAsync()).AssertErrors("min_tasks");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, belowStoredMin.StatusCode);
        (await belowStoredMin.ReadJsonAsync()).AssertErrors("min_tasks");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "min_tasks");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("name", "priority");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Show_AndDestroy_ReadAndRemoveARule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WrShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "Shown", 50);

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
        var world = await factory.SeedInvoicingWorldAsync("WrAccess");
        var other = await factory.SeedInvoicingWorldAsync("WrAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WrDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "Private", 1);

        using var crossShow = await foreign.GetAtAsync($"{Rules}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Rules}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Rules}/{id}");
        using var crossList = await foreign.GetAtAsync(Rules);
        using var deniedList = await denied.GetAtAsync(Rules);
        using var readerList = await reader.GetAtAsync(Rules);
        using var readerShow = await reader.GetAtAsync($"{Rules}/{id}");
        using var readerStore = await reader.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name = "Nope" });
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

    private static async Task<Guid> CreateAsync(HttpClient client, Guid warehouse, string name, int priority, bool isActive = true)
    {
        using var response = await client.PostAsJsonAsync(Rules, new { warehouse_id = warehouse, name, priority, is_active = isActive });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> NamesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Rules + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("name").GetString()!)];
    }
}
