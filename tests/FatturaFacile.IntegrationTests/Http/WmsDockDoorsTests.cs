// <copyright file="WmsDockDoorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The dock doors of the WMS module: creation with its defaults, listing and filtering, change, deletion, validation, access and the
/// isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsDockDoorsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Doors = "/api/v1/wms/dock-doors";
    private const string Appointments = "/api/v1/wms/dock-appointments";

    [Fact]
    public async Task Store_CreatesADoorWithItsDefaults_AndTheCodeIsUniquePerWarehouse()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");

        using var plain = await client.PostAsJsonAsync(Doors, new { warehouse_id = north, code = "D1" });
        using var full = await client.PostAsJsonAsync(Doors, new { warehouse_id = north, code = "D2", name = "Gate two", direction = "outbound", is_active = false, notes = "Cold chain" });
        using var otherWarehouse = await client.PostAsJsonAsync(Doors, new { warehouse_id = south, code = "D1" });
        using var duplicate = await client.PostAsJsonAsync(Doors, new { warehouse_id = north, code = "D1" });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal((north.ToString(), "D1", "both", true), (created.GetProperty("warehouse_id").GetString(), created.GetProperty("code").GetString(), created.GetProperty("direction").GetString(), created.GetProperty("is_active").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, created.GetProperty("name").ValueKind);
        Assert.Equal(("NORTH", "North"), (created.GetProperty("warehouse").GetProperty("code").GetString(), created.GetProperty("warehouse").GetProperty("name").GetString()));
        var detailed = await full.ReportDataAsync();
        Assert.Equal(("Gate two", "outbound", false, "Cold chain"), (detailed.GetProperty("name").GetString(), detailed.GetProperty("direction").GetString(), detailed.GetProperty("is_active").GetBoolean(), detailed.GetProperty("notes").GetString()));
        Assert.Equal(HttpStatusCode.Created, otherWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdInvalid");
        var other = await factory.SeedInvoicingWorldAsync("WdInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Own");

        using var empty = await client.PostAsJsonAsync(Doors, new { });
        using var invalid = await client.PostAsJsonAsync(Doors, new { warehouse_id = warehouse, code = new string('c', 31), name = new string('n', 121), direction = "sideways", notes = new string('x', 5001) });
        using var typed = await client.PostAsJsonAsync(Doors, new { warehouse_id = "not-a-uuid", code = 5, is_active = "maybe" });
        using var unknown = await client.PostAsJsonAsync(Doors, new { warehouse_id = Guid.NewGuid(), code = "X" });
        using var foreign = await client.PostAsJsonAsync(Doors, new { warehouse_id = foreignWarehouse, code = "X" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "direction", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "code", "is_active");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("warehouse_id");
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheDoors_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        _ = await CreateAsync(client, north, "A-1", "Inbound gate", "inbound");
        _ = await CreateAsync(client, north, "B-2", "Outbound gate", "outbound");
        _ = await CreateAsync(client, south, "C-3", "Spare gate", "both", isActive: false);

        var all = await CodesAsync(client, string.Empty);
        var byWarehouse = await CodesAsync(client, $"?warehouse_id={south}");
        var byDirection = await CodesAsync(client, "?direction=outbound");
        var inactive = await CodesAsync(client, "?is_active=false");
        var active = await CodesAsync(client, "?is_active=1");
        var byName = await CodesAsync(client, "?search=spare");
        var byCode = await CodesAsync(client, "?search=B-");
        var sorted = await CodesAsync(client, "?sort_by=code&sort_dir=desc");
        using var paged = await client.GetAtAsync(Doors + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Doors + "?grid_values=direction");
        using var invalid = await client.GetAtAsync(Doors + "?warehouse_id=x&direction=up&is_active=maybe&search=" + new string('s', 101));

        Assert.Equal(["A-1", "B-2", "C-3"], all);
        Assert.Equal(["C-3"], byWarehouse);
        Assert.Equal(["B-2"], byDirection);
        Assert.Equal(["C-3"], inactive);
        Assert.Equal(["A-1", "B-2"], active);
        Assert.Equal(["C-3"], byName);
        Assert.Equal(["B-2"], byCode);
        Assert.Equal(["C-3", "B-2", "A-1"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("B-2", 3), (page.GetProperty("data")[0].GetProperty("code").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "direction", "is_active", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndKeepsTheWarehouse()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var other = await factory.AddWarehouseAsync(world.Tenant, "Other");
        var id = await CreateAsync(client, warehouse, "U-1", "Gate", "inbound");
        _ = await CreateAsync(client, warehouse, "U-2", "Second", "both");

        using var changed = await client.PutAsJsonAsync($"{Doors}/{id}", new { code = "U-9", direction = "both", is_active = false, notes = "Closed", warehouse_id = other });
        using var same = await client.PutAsJsonAsync($"{Doors}/{id}", new { code = "U-9" });
        using var cleared = await client.PutAsJsonAsync($"{Doors}/{id}", new { name = (string?)null, notes = (string?)null });
        using var untouched = await client.PutAsJsonAsync($"{Doors}/{id}", new { });
        using var taken = await client.PutAsJsonAsync($"{Doors}/{id}", new { code = "U-2" });
        using var invalid = await client.PutAsJsonAsync($"{Doors}/{id}", new { code = new string('c', 31), direction = "up" });
        using var nulls = await client.PutAsJsonAsync($"{Doors}/{id}", new { code = (string?)null });
        using var unknown = await client.PutAsJsonAsync($"{Doors}/{Guid.NewGuid()}", new { code = "Z" });

        var data = await changed.ReportDataAsync();
        Assert.Equal(("U-9", "both", false, "Closed", warehouse.ToString()), (data.GetProperty("code").GetString(), data.GetProperty("direction").GetString(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("notes").GetString(), data.GetProperty("warehouse_id").GetString()));
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, "U-9"), (blank.GetProperty("name").ValueKind, blank.GetProperty("notes").ValueKind, blank.GetProperty("code").GetString()));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "direction");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Show_AndDestroy_ReadAndRemoveADoor()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "S-1", "Gate", "both");

        using var shown = await client.GetAtAsync($"{Doors}/{id}");
        using var deleted = await client.DeleteAtAsync($"{Doors}/{id}");
        using var again = await client.DeleteAtAsync($"{Doors}/{id}");
        using var gone = await client.GetAtAsync($"{Doors}/{id}");
        using var reused = await client.PostAsJsonAsync(Doors, new { warehouse_id = warehouse, code = "S-1" });

        Assert.Equal("S-1", (await shown.ReportDataAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task Guards_ProtectADoorThatStillHasLiveAppointments()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdGuards");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var door = await CreateAsync(client, warehouse, "G-1", "Gate", "both");
        var start = DateTime.SpecifyKind(DateTime.UtcNow.Date.AddDays(3).AddHours(8), DateTimeKind.Utc);
        var scheduled = await BookAsync(client, door, start, start.AddHours(1), "inbound");

        using var toOutbound = await client.PutAsJsonAsync($"{Doors}/{door}", new { direction = "outbound" });
        using var toInbound = await client.PutAsJsonAsync($"{Doors}/{door}", new { direction = "inbound" });
        using var toBoth = await client.PutAsJsonAsync($"{Doors}/{door}", new { direction = "both", name = "Still fine" });
        using var renamed = await client.PutAsJsonAsync($"{Doors}/{door}", new { name = "Renamed" });
        using var blocked = await client.DeleteAtAsync($"{Doors}/{door}");
        using var checkIn = await client.PostAsync($"{Appointments}/{scheduled}/check-in", null);
        using var blockedWhileCheckedIn = await client.DeleteAtAsync($"{Doors}/{door}");
        using var complete = await client.PostAsync($"{Appointments}/{scheduled}/complete", null);
        using var allowed = await client.DeleteAtAsync($"{Doors}/{door}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, toOutbound.StatusCode);
        (await toOutbound.ReadJsonAsync()).AssertErrors("direction");
        Assert.Equal(HttpStatusCode.OK, toInbound.StatusCode);
        Assert.Equal(HttpStatusCode.OK, toBoth.StatusCode);
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        (await blocked.ReadJsonAsync()).AssertErrors("id");
        Assert.Equal(HttpStatusCode.OK, checkIn.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blockedWhileCheckedIn.StatusCode);
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, allowed.StatusCode);
    }

    [Fact]
    public async Task Doors_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WdAccess");
        var other = await factory.SeedInvoicingWorldAsync("WdAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WdDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "X-1", "Gate", "both");

        using var crossShow = await foreign.GetAtAsync($"{Doors}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Doors}/{id}", new { code = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Doors}/{id}");
        using var crossList = await foreign.GetAtAsync(Doors);
        using var deniedList = await denied.GetAtAsync(Doors);
        using var readerList = await reader.GetAtAsync(Doors);
        using var readerShow = await reader.GetAtAsync($"{Doors}/{id}");
        using var readerStore = await reader.PostAsJsonAsync(Doors, new { warehouse_id = warehouse, code = "R-1" });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Doors}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Doors}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Doors);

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

    private static async Task<Guid> CreateAsync(HttpClient client, Guid warehouse, string code, string name, string direction, bool isActive = true)
    {
        using var response = await client.PostAsJsonAsync(Doors, new { warehouse_id = warehouse, code, name, direction, is_active = isActive });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<Guid> BookAsync(HttpClient client, Guid door, DateTime start, DateTime end, string direction)
    {
        using var response = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Carrier", direction, starts_at = start, ends_at = end });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Doors + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(d => d.GetProperty("code").GetString()!)];
    }
}
