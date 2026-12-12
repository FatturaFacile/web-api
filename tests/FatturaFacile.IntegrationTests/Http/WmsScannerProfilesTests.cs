// <copyright file="WmsScannerProfilesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class WmsScannerProfilesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Profiles = "/api/v1/wms/scanner-profiles";

    [Fact]
    public async Task Store_CreatesAProfileWithItsDefaults_AndKeepsTheStructuredSettings()
    {
        var world = await factory.SeedInvoicingWorldAsync("WspStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var plain = await client.PostAsJsonAsync(Profiles, new { code = "ZB-1", name = "Zebra", vendor_driver = "zebra_datawedge" });
        using var full = await client.PostAsJsonAsync(Profiles, new
        {
            code = "RF-1",
            name = "Reader",
            vendor_driver = "uhf_rfid_reader",
            description = "Dock reader",
            config = new { antenna_power_dbm = 30, session = "S2", rssi_threshold_dbm = -60, dedup_window_ms = 500, torch = true, scan_interval_ms = 100, action = "a", category = "c", data_extra = "d", intent_delivery = 1, scanner_selection = "auto" },
            symbologies = new[] { "ean13", "qr" },
            feedback_rules = new { success = new { beep = "high", vibrate_ms = new[] { 50, 60 }, led = "green", duration_ms = 100 } },
            wedge = new { prefix = ">", suffix = "<", inter_char_ms = 20, min_length = 3 },
            conflict_policy = "server_wins",
            is_default = true,
            is_active = false,
        });
        using var duplicate = await client.PostAsJsonAsync(Profiles, new { code = "ZB-1", name = "Again", vendor_driver = "zebra_datawedge" });
        using var emptyArrays = await client.PostAsJsonAsync(Profiles, new { code = "EA-1", name = "Empty", vendor_driver = "mobile_camera", config = Array.Empty<string>(), feedback_rules = Array.Empty<string>(), wedge = Array.Empty<string>() });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal((false, true, 0, JsonValueKind.Object, JsonValueKind.Array, JsonValueKind.Null), (created.GetProperty("is_default").GetBoolean(), created.GetProperty("is_active").GetBoolean(), created.GetProperty("devices_count").GetInt32(), created.GetProperty("config").ValueKind, created.GetProperty("symbologies").ValueKind, created.GetProperty("conflict_policy").ValueKind));
        var detailed = await full.ReportDataAsync();
        Assert.Equal((30, "S2", "qr", 2, "green", "<", "server_wins", true, false), (
            detailed.GetProperty("config").GetProperty("antenna_power_dbm").GetInt32(),
            detailed.GetProperty("config").GetProperty("session").GetString(),
            detailed.GetProperty("symbologies")[1].GetString(),
            detailed.GetProperty("feedback_rules").GetProperty("success").GetProperty("vibrate_ms").GetArrayLength(),
            detailed.GetProperty("feedback_rules").GetProperty("success").GetProperty("led").GetString(),
            detailed.GetProperty("wedge").GetProperty("suffix").GetString(),
            detailed.GetProperty("conflict_policy").GetString(),
            detailed.GetProperty("is_default").GetBoolean(),
            detailed.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.Created, emptyArrays.StatusCode);
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndMistypedValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WspInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Profiles, new { });
        using var invalid = await client.PostAsJsonAsync(Profiles, new
        {
            code = "bad code",
            name = new string('n', 121),
            vendor_driver = "pager",
            description = new string('d', 1001),
            config = new { action = new string('a', 201), category = 5, data_extra = new string('x', 201), intent_delivery = 3, scanner_selection = new string('s', 41), antenna_power_dbm = 34, session = "S9", rssi_threshold_dbm = 1, dedup_window_ms = -1, torch = "yes", scan_interval_ms = 10 },
            symbologies = new[] { "ean13", "morse" },
            feedback_rules = new { success = new { beep = new string('b', 41), vibrate_ms = new[] { 5, 3000 }, led = "blue", duration_ms = 6000 } },
            wedge = new { prefix = new string('p', 11), suffix = new string('s', 11), inter_char_ms = 1, min_length = 99 },
            conflict_policy = "chaos",
        });
        using var typed = await client.PostAsJsonAsync(Profiles, new { code = 5, name = true, vendor_driver = 1, config = "x", symbologies = "x", feedback_rules = 3, wedge = false, is_default = "maybe", is_active = "maybe" });
        using var shapes = await client.PostAsJsonAsync(Profiles, new
        {
            code = "SH-1",
            name = "Shapes",
            vendor_driver = "zebra_datawedge",
            config = new object[] { 1 },
            symbologies = Enumerable.Repeat("ean13", 31).ToArray(),
            feedback_rules = new { success = "loud", warning = new { vibrate_ms = "long" }, error = new { vibrate_ms = new object[] { "x", 20, 20, 20, 20, 20, 20, 20, 20, 20, 20 } }, other = (string?)null },
        });
        using var stringSymbology = await client.PostAsJsonAsync(Profiles, new { code = "SH-2", name = "S", vendor_driver = "zebra_datawedge", symbologies = new object[] { 1 }, config = new { antenna_power_dbm = "high", torch = 1, intent_delivery = 1.5 } });

        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "vendor_driver");
        (await invalid.ReadJsonAsync()).AssertErrors(
            "code",
            "name",
            "vendor_driver",
            "description",
            "config.action",
            "config.category",
            "config.data_extra",
            "config.intent_delivery",
            "config.scanner_selection",
            "config.antenna_power_dbm",
            "config.session",
            "config.rssi_threshold_dbm",
            "config.dedup_window_ms",
            "config.torch",
            "config.scan_interval_ms",
            "symbologies.1",
            "feedback_rules.success.beep",
            "feedback_rules.success.vibrate_ms.0",
            "feedback_rules.success.vibrate_ms.1",
            "feedback_rules.success.led",
            "feedback_rules.success.duration_ms",
            "wedge.prefix",
            "wedge.suffix",
            "wedge.inter_char_ms",
            "wedge.min_length",
            "conflict_policy");
        (await typed.ReadJsonAsync()).AssertErrors("code", "name", "vendor_driver", "config", "symbologies", "feedback_rules", "wedge", "is_default", "is_active");
        (await shapes.ReadJsonAsync()).AssertErrors("config", "symbologies", "feedback_rules.success", "feedback_rules.warning.vibrate_ms", "feedback_rules.error.vibrate_ms", "feedback_rules.error.vibrate_ms.0");
        (await stringSymbology.ReadJsonAsync()).AssertErrors("symbologies.0", "config.antenna_power_dbm", "config.torch", "config.intent_delivery");
    }

    [Fact]
    public async Task TheDefaultFlag_MovesToTheLastProfileSavedAsDefault_PerDriver()
    {
        var world = await factory.SeedInvoicingWorldAsync("WspDefault");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await CreateAsync(client, "DEF-1", "zebra_datawedge", isDefault: true);
        var camera = await CreateAsync(client, "DEF-C", "mobile_camera", isDefault: true);
        var second = await CreateAsync(client, "DEF-2", "zebra_datawedge", isDefault: true);
        var third = await CreateAsync(client, "DEF-3", "zebra_datawedge", isDefault: false);
        using var promoted = await client.PutAsJsonAsync($"{Profiles}/{third}", new { is_default = true });

        Assert.Equal(HttpStatusCode.OK, promoted.StatusCode);
        Assert.False(await IsDefaultAsync(client, first));
        Assert.False(await IsDefaultAsync(client, second));
        Assert.True(await IsDefaultAsync(client, third));
        Assert.True(await IsDefaultAsync(client, camera));
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheProfiles_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WspIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreateAsync(client, "AAA", "zebra_datawedge", name: "Alpha handheld");
        _ = await CreateAsync(client, "BBB", "mobile_camera", name: "Beta phone");
        _ = await CreateAsync(client, "CCC", "zebra_datawedge", name: "Gamma gun");

        Assert.Equal(["AAA", "BBB", "CCC"], await CodesAsync(client, string.Empty));
        Assert.Equal(["AAA", "CCC"], await CodesAsync(client, "?vendor_driver=zebra_datawedge"));
        Assert.Equal(["BBB"], await CodesAsync(client, "?search=phone"));
        Assert.Equal(["CCC", "BBB", "AAA"], await CodesAsync(client, "?sort_by=code&sort_dir=desc"));
        using var paged = await client.GetAtAsync(Profiles + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Profiles + "?grid_values=vendor_driver");
        using var invalid = await client.GetAtAsync(Profiles + "?vendor_driver=pager&search=" + new string('s', 101));

        Assert.Equal("BBB", (await paged.ReadJsonAsync()).GetProperty("data")[0].GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("vendor_driver", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndShow_AndDestroy_ReadAndRemoveTheProfile()
    {
        var world = await factory.SeedInvoicingWorldAsync("WspUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "UPD-1", "zebra_datawedge");
        _ = await CreateAsync(client, "UPD-2", "zebra_datawedge");

        using var changed = await client.PutAsJsonAsync($"{Profiles}/{id}", new { code = "UPD-9", name = "Renamed", vendor_driver = "honeywell_mobility", description = "Hand", config = new { scanner = "x" }, symbologies = new[] { "qr" }, feedback_rules = new { error = new { led = "red" } }, wedge = new { prefix = "#" }, conflict_policy = "merge_quantities", is_active = false });
        using var cleared = await client.PutAsJsonAsync($"{Profiles}/{id}", new { description = (string?)null, config = (object?)null, symbologies = (object?)null, feedback_rules = (object?)null, wedge = (object?)null, conflict_policy = (string?)null });
        using var untouched = await client.PutAsJsonAsync($"{Profiles}/{id}", new { });
        using var taken = await client.PutAsJsonAsync($"{Profiles}/{id}", new { code = "UPD-2" });
        using var same = await client.PutAsJsonAsync($"{Profiles}/{id}", new { code = "UPD-9" });
        using var invalid = await client.PutAsJsonAsync($"{Profiles}/{id}", new { code = "no way", vendor_driver = "pager" });
        using var nulls = await client.PutAsJsonAsync($"{Profiles}/{id}", new { code = (string?)null, name = (string?)null, vendor_driver = (string?)null });
        using var unknown = await client.PutAsJsonAsync($"{Profiles}/{Guid.NewGuid()}", new { name = "Z" });
        using var shown = await client.GetAtAsync($"{Profiles}/{id}");
        using var missing = await client.GetAtAsync($"{Profiles}/{Guid.NewGuid()}");
        using var deleted = await client.DeleteAtAsync($"{Profiles}/{id}");
        using var again = await client.DeleteAtAsync($"{Profiles}/{id}");
        using var gone = await client.GetAtAsync($"{Profiles}/{id}");

        var data = await changed.ReportDataAsync();
        Assert.Equal(("UPD-9", "Renamed", "honeywell_mobility", "Hand", "x", "qr", "merge_quantities", false), (
            data.GetProperty("code").GetString(),
            data.GetProperty("name").GetString(),
            data.GetProperty("vendor_driver").GetString(),
            data.GetProperty("description").GetString(),
            data.GetProperty("config").GetProperty("scanner").GetString(),
            data.GetProperty("symbologies")[0].GetString(),
            data.GetProperty("conflict_policy").GetString(),
            data.GetProperty("is_active").GetBoolean()));
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, 0, 0, JsonValueKind.Null), (blank.GetProperty("description").ValueKind, blank.GetProperty("config").EnumerateObject().Count(), blank.GetProperty("symbologies").GetArrayLength(), blank.GetProperty("conflict_policy").ValueKind));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "vendor_driver");
        (await nulls.ReadJsonAsync()).AssertErrors("code", "name", "vendor_driver");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("UPD-9", (await shown.ReportDataAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Destroy_RefusesAProfileThatDevicesUse_AndCountsThemInTheList()
    {
        var world = await factory.SeedInvoicingWorldAsync("WspInUse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "USE-1", "zebra_datawedge");
        using var registered = await client.PostAsJsonAsync("/api/v1/wms/devices/register", new { device_uid = "TC-USE", vendor_driver = "zebra_datawedge", profile_id = id });

        using var refused = await client.DeleteAtAsync($"{Profiles}/{id}");
        using var shown = await client.GetAtAsync($"{Profiles}/{id}");
        var device = Guid.Parse((await registered.ReportDataAsync()).GetProperty("id").GetString()!);
        using var removedDevice = await client.DeleteAtAsync($"/api/v1/wms/devices/{device}");
        using var accepted = await client.DeleteAtAsync($"{Profiles}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(1, (await shown.ReportDataAsync()).GetProperty("devices_count").GetInt32());
        Assert.Equal(HttpStatusCode.NoContent, removedDevice.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, accepted.StatusCode);
    }

    [Fact]
    public async Task TheProfiles_AreScopedToTheCompany_AndGuardedByTheModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WspAccess");
        var other = await factory.SeedInvoicingWorldAsync("WspAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WspDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await CreateAsync(client, "ACC-1", "zebra_datawedge");

        using var crossShow = await foreign.GetAtAsync($"{Profiles}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Profiles}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Profiles}/{id}");
        using var crossList = await foreign.GetAtAsync(Profiles);
        using var deniedList = await denied.GetAtAsync(Profiles);
        using var readerList = await reader.GetAtAsync(Profiles);
        using var readerStore = await reader.PostAsJsonAsync(Profiles, new { code = "RDR", name = "R", vendor_driver = "zebra_datawedge" });
        using var readerDelete = await reader.DeleteAtAsync($"{Profiles}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Profiles);

        foreach (var response in new[] { crossShow, crossUpdate, crossDelete })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, string code, string driver, string? name = null, bool isDefault = false)
    {
        using var response = await client.PostAsJsonAsync(Profiles, new { code, name = name ?? ("Profile " + code), vendor_driver = driver, is_default = isDefault });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<bool> IsDefaultAsync(HttpClient client, Guid id)
    {
        using var response = await client.GetAtAsync($"{Profiles}/{id}");
        return (await response.ReportDataAsync()).GetProperty("is_default").GetBoolean();
    }

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Profiles + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => c.GetProperty("code").GetString()!)];
    }
}
