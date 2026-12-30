// <copyright file="WmsPackingStationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class WmsPackingStationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Stations = "/api/v1/wms/packing/stations";

    [Fact]
    public async Task Store_CreatesAStationWithItsDefaults_AndTheCodeIsUnique()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "North");

        using var plain = await client.PostAsJsonAsync(Stations, new { warehouse_id = warehouse, code = "PK-1", name = "Bench one" });
        using var full = await client.PostAsJsonAsync(Stations, new { warehouse_id = warehouse, code = "PK-2", name = "Bench two", scale_mode = "network_tcp", scale_endpoint = "scale.local:4001", label_printer_name = "Zebra", doc_printer_name = "Laser", is_active = false });
        using var duplicate = await client.PostAsJsonAsync(Stations, new { warehouse_id = warehouse, code = "PK-1", name = "Again" });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal(("manual", true, "NORTH", JsonValueKind.Null), (created.GetProperty("scale_mode").GetString(), created.GetProperty("is_active").GetBoolean(), created.GetProperty("warehouse").GetProperty("code").GetString(), created.GetProperty("last_scale_at").ValueKind));
        var detailed = await full.ReportDataAsync();
        Assert.Equal(("network_tcp", "scale.local:4001", "Zebra", "Laser", false), (detailed.GetProperty("scale_mode").GetString(), detailed.GetProperty("scale_endpoint").GetString(), detailed.GetProperty("label_printer_name").GetString(), detailed.GetProperty("doc_printer_name").GetString(), detailed.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsInvalid");
        var other = await factory.SeedInvoicingWorldAsync("WsInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var foreign = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Own");

        using var empty = await client.PostAsJsonAsync(Stations, new { });
        using var invalid = await client.PostAsJsonAsync(Stations, new { warehouse_id = warehouse, code = "bad code", name = new string('n', 121), scale_mode = "psychic", scale_endpoint = "no port", label_printer_name = new string('l', 121), doc_printer_name = new string('d', 121) });
        using var typed = await client.PostAsJsonAsync(Stations, new { warehouse_id = "nope", code = 5, name = true, is_active = "maybe" });
        using var unknown = await client.PostAsJsonAsync(Stations, new { warehouse_id = Guid.NewGuid(), code = "X", name = "X" });
        using var elsewhere = await client.PostAsJsonAsync(Stations, new { warehouse_id = foreign, code = "X", name = "X" });

        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "code", "name");
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "scale_mode", "scale_endpoint", "label_printer_name", "doc_printer_name");
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "code", "name", "is_active");
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, elsewhere.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheStations_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        _ = await CreateAsync(client, north, "AAA", "Alpha bench");
        _ = await CreateAsync(client, north, "BBB", "Beta bench", isActive: false);
        _ = await CreateAsync(client, south, "CCC", "Gamma table");

        Assert.Equal(["AAA", "BBB", "CCC"], await CodesAsync(client, string.Empty));
        Assert.Equal(["AAA", "BBB"], await CodesAsync(client, "?warehouse_id=" + north));
        Assert.Equal(["AAA", "CCC"], await CodesAsync(client, "?is_active=true"));
        Assert.Equal(["BBB"], await CodesAsync(client, "?is_active=0"));
        Assert.Equal(["CCC"], await CodesAsync(client, "?search=table"));
        Assert.Equal(["CCC", "BBB", "AAA"], await CodesAsync(client, "?sort_by=code&sort_dir=desc"));
        using var paged = await client.GetAtAsync(Stations + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Stations + "?grid_values=scale_mode");
        using var invalid = await client.GetAtAsync(Stations + "?warehouse_id=x&is_active=maybe&search=" + new string('s', 101));

        Assert.Equal("BBB", (await paged.ReadJsonAsync()).GetProperty("data")[0].GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "is_active", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndShow_AndDestroy_ReadAndRemoveTheStation()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "UPD-1", "Bench");
        _ = await CreateAsync(client, warehouse, "UPD-2", "Second");

        using var changed = await client.PutAsJsonAsync($"{Stations}/{id}", new { code = "UPD-9", name = "Renamed", scale_mode = "serial_bridge", scale_endpoint = "bridge:5000", label_printer_name = "Zebra", doc_printer_name = "Laser", is_active = false });
        using var cleared = await client.PutAsJsonAsync($"{Stations}/{id}", new { scale_endpoint = (string?)null, label_printer_name = (string?)null, doc_printer_name = (string?)null });
        using var untouched = await client.PutAsJsonAsync($"{Stations}/{id}", new { });
        using var taken = await client.PutAsJsonAsync($"{Stations}/{id}", new { code = "UPD-2" });
        using var invalid = await client.PutAsJsonAsync($"{Stations}/{id}", new { code = "no way", scale_endpoint = "bad" });
        using var nulls = await client.PutAsJsonAsync($"{Stations}/{id}", new { code = (string?)null, name = (string?)null });
        using var unknown = await client.PutAsJsonAsync($"{Stations}/{Guid.NewGuid()}", new { name = "Z" });
        using var shown = await client.GetAtAsync($"{Stations}/{id}");
        using var deleted = await client.DeleteAtAsync($"{Stations}/{id}");
        using var again = await client.DeleteAtAsync($"{Stations}/{id}");
        using var gone = await client.GetAtAsync($"{Stations}/{id}");

        var data = await changed.ReportDataAsync();
        Assert.Equal(("UPD-9", "Renamed", "serial_bridge", "bridge:5000", false), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("scale_mode").GetString(), data.GetProperty("scale_endpoint").GetString(), data.GetProperty("is_active").GetBoolean()));
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (blank.GetProperty("scale_endpoint").ValueKind, blank.GetProperty("label_printer_name").ValueKind, blank.GetProperty("doc_printer_name").ValueKind));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        (await invalid.ReadJsonAsync()).AssertErrors("code", "scale_endpoint");
        (await nulls.ReadJsonAsync()).AssertErrors("code", "name");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("UPD-9", (await shown.ReportDataAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task TheScale_IsReadPerModeAndFedByTheSerialBridge()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsScale");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var manual = await CreateAsync(client, warehouse, "MAN", "Manual");
        var bridge = await CreateAsync(client, warehouse, "BRG", "Bridge", scaleMode: "serial_bridge");
        var network = await CreateAsync(client, warehouse, "NET", "Network", scaleMode: "network_tcp");
        var blocked = await CreateAsync(client, warehouse, "LOC", "Loopback", scaleMode: "network_tcp", endpoint: "127.0.0.1:99");

        using var manualRead = await client.GetAtAsync($"{Stations}/{manual}/scale");
        using var emptyBridge = await client.GetAtAsync($"{Stations}/{bridge}/scale");
        using var pushed = await client.PostAsJsonAsync($"{Stations}/{bridge}/scale-reading", new { weight_kg = 1.2345 });
        using var bridgeRead = await client.GetAtAsync($"{Stations}/{bridge}/scale");
        using var noEndpoint = await client.GetAtAsync($"{Stations}/{network}/scale");
        using var loopback = await client.GetAtAsync($"{Stations}/{blocked}/scale");
        using var unknown = await client.GetAtAsync($"{Stations}/{Guid.NewGuid()}/scale");
        using var notBridge = await client.PostAsJsonAsync($"{Stations}/{manual}/scale-reading", new { weight_kg = 1 });
        using var missing = await client.PostAsJsonAsync($"{Stations}/{bridge}/scale-reading", new { });
        using var zero = await client.PostAsJsonAsync($"{Stations}/{bridge}/scale-reading", new { weight_kg = 0 });
        using var heavy = await client.PostAsJsonAsync($"{Stations}/{bridge}/scale-reading", new { weight_kg = 100_000 });
        using var typed = await client.PostAsJsonAsync($"{Stations}/{bridge}/scale-reading", new { weight_kg = "heavy" });
        using var unknownPush = await client.PostAsJsonAsync($"{Stations}/{Guid.NewGuid()}/scale-reading", new { weight_kg = 1 });

        var read = await manualRead.ReportDataAsync();
        Assert.Equal(("manual", false, JsonValueKind.Null), (read.GetProperty("mode").GetString(), read.GetProperty("available").GetBoolean(), read.GetProperty("weight_kg").ValueKind));
        Assert.False((await emptyBridge.ReportDataAsync()).GetProperty("available").GetBoolean());
        var stored = await pushed.ReportDataAsync();
        Assert.Equal(("serial_bridge", true, 1.235m), (stored.GetProperty("mode").GetString(), stored.GetProperty("available").GetBoolean(), stored.GetProperty("weight_kg").GetDecimal()));
        var fresh = await bridgeRead.ReportDataAsync();
        Assert.Equal((true, 1.235m), (fresh.GetProperty("available").GetBoolean(), fresh.GetProperty("weight_kg").GetDecimal()));
        Assert.False((await noEndpoint.ReportDataAsync()).GetProperty("available").GetBoolean());
        Assert.False((await loopback.ReportDataAsync()).GetProperty("available").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notBridge.StatusCode);
        foreach (var refused in new[] { missing, zero, heavy, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
            (await refused.ReadJsonAsync()).AssertErrors("weight_kg");
        }

        Assert.Equal(HttpStatusCode.NotFound, unknownPush.StatusCode);
    }

    [Fact]
    public async Task Stations_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsAccess");
        var other = await factory.SeedInvoicingWorldAsync("WsAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WsDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "ACC-1", "Bench", scaleMode: "serial_bridge");

        using var crossShow = await foreign.GetAtAsync($"{Stations}/{id}");
        using var crossScale = await foreign.GetAtAsync($"{Stations}/{id}/scale");
        using var crossPush = await foreign.PostAsJsonAsync($"{Stations}/{id}/scale-reading", new { weight_kg = 1 });
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Stations}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Stations}/{id}");
        using var crossList = await foreign.GetAtAsync(Stations);
        using var deniedList = await denied.GetAtAsync(Stations);
        using var readerList = await reader.GetAtAsync(Stations);
        using var readerScale = await reader.GetAtAsync($"{Stations}/{id}/scale");
        using var readerPush = await reader.PostAsJsonAsync($"{Stations}/{id}/scale-reading", new { weight_kg = 1 });
        using var readerStore = await reader.PostAsJsonAsync(Stations, new { warehouse_id = warehouse, code = "RDR", name = "R" });
        using var readerDelete = await reader.DeleteAtAsync($"{Stations}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Stations);

        foreach (var response in new[] { crossShow, crossScale, crossPush, crossUpdate, crossDelete })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerScale.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPush.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, Guid warehouse, string code, string name, bool isActive = true, string scaleMode = "manual", string? endpoint = null)
    {
        using var response = await client.PostAsJsonAsync(Stations, new { warehouse_id = warehouse, code, name, is_active = isActive, scale_mode = scaleMode, scale_endpoint = endpoint });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Stations + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => c.GetProperty("code").GetString()!)];
    }
}
