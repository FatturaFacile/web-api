// <copyright file="WmsScannerDevicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class WmsScannerDevicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Devices = "/api/v1/wms/devices";
    private const string Profiles = "/api/v1/wms/scanner-profiles";

    [Fact]
    public async Task Register_CreatesADeviceWithItsDefaultProfile_AndRefreshesAKnownOneKeepingItsAssignments()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsdRegister");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var user = Guid.NewGuid();
        var spare = await CreateProfileAsync(client, "AAA-SPARE", "zebra_datawedge");
        var inactive = await CreateProfileAsync(client, "000-OFF", "zebra_datawedge", isActive: false);
        var standard = await CreateProfileAsync(client, "ZZZ-STD", "zebra_datawedge", isDefault: true);

        using var plain = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = "TC-01", vendor_driver = "zebra_datawedge" });
        using var full = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = "TC-02", name = "Dock gun", vendor_driver = "zebra_datawedge", model = "TC52", os_version = "11", app_version = "1.0", warehouse_id = warehouse, profile_id = spare, assigned_user_id = user });
        using var refreshed = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = "TC-02", vendor_driver = "zebra_datawedge", app_version = "1.1" });
        using var renamed = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = "TC-02", name = "Renamed", vendor_driver = "honeywell_mobility" });
        using var noProfile = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = "UHF-01", vendor_driver = "uhf_rfid_reader" });

        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal(("TC-01", "TC-01", "active", true, standard.ToString(), "ZZZ-STD"), (created.GetProperty("device_uid").GetString(), created.GetProperty("name").GetString(), created.GetProperty("status").GetString(), created.GetProperty("is_online").GetBoolean(), created.GetProperty("profile_id").GetString(), created.GetProperty("profile").GetProperty("code").GetString()));
        var detailed = await full.ReportDataAsync();
        Assert.Equal(("Dock gun", "TC52", "11", spare.ToString(), user.ToString(), "MAIN"), (detailed.GetProperty("name").GetString(), detailed.GetProperty("model").GetString(), detailed.GetProperty("os_version").GetString(), detailed.GetProperty("profile_id").GetString(), detailed.GetProperty("assigned_user_id").GetString(), detailed.GetProperty("warehouse").GetProperty("code").GetString()));
        var again = await refreshed.ReportDataAsync();
        Assert.Equal((detailed.GetProperty("id").GetString(), "Dock gun", "1.1", "TC52", warehouse.ToString(), spare.ToString(), user.ToString()), (again.GetProperty("id").GetString(), again.GetProperty("name").GetString(), again.GetProperty("app_version").GetString(), again.GetProperty("model").GetString(), again.GetProperty("warehouse_id").GetString(), again.GetProperty("profile_id").GetString(), again.GetProperty("assigned_user_id").GetString()));
        var changed = await renamed.ReportDataAsync();
        Assert.Equal(("Renamed", "honeywell_mobility"), (changed.GetProperty("name").GetString(), changed.GetProperty("vendor_driver").GetString()));
        Assert.Equal(JsonValueKind.Null, (await noProfile.ReportDataAsync()).GetProperty("profile_id").ValueKind);
        Assert.NotEqual(inactive, spare);
    }

    [Fact]
    public async Task Register_AfterADelete_CreatesAFreshRecord()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsdAgain");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await RegisterAsync(client, "TC-AGAIN", "mobile_camera");
        using var removed = await client.DeleteAtAsync($"{Devices}/{first}");

        var second = await RegisterAsync(client, "TC-AGAIN", "mobile_camera");

        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public async Task Register_RefusesMissingInvalidMistypedAndForeignValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsdInvalid");
        var other = await factory.SeedInvoicingWorldAsync("WsdInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var foreignProfile = await CreateProfileAsync(foreignClient, "FOREIGN", "zebra_datawedge");

        using var empty = await client.PostAsJsonAsync(Devices + "/register", new { });
        using var invalid = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = "bad uid!", name = new string('n', 121), vendor_driver = "pager", model = new string('m', 81), os_version = new string('o', 41), app_version = new string('a', 41) });
        using var tooLong = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = new string('u', 81), vendor_driver = "zebra_datawedge" });
        using var typed = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = 5, name = true, vendor_driver = 1, warehouse_id = "nope", warehouse_zone_id = "nope", profile_id = "nope", assigned_user_id = 7 });
        using var unknown = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = "U-1", vendor_driver = "zebra_datawedge", warehouse_id = Guid.NewGuid(), warehouse_zone_id = Guid.NewGuid(), profile_id = Guid.NewGuid() });
        using var elsewhere = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = "U-2", vendor_driver = "zebra_datawedge", warehouse_id = foreignWarehouse, profile_id = foreignProfile });

        (await empty.ReadJsonAsync()).AssertErrors("device_uid", "vendor_driver");
        (await invalid.ReadJsonAsync()).AssertErrors("device_uid", "name", "vendor_driver", "model", "os_version", "app_version");
        (await tooLong.ReadJsonAsync()).AssertErrors("device_uid");
        (await typed.ReadJsonAsync()).AssertErrors("device_uid", "name", "vendor_driver", "warehouse_id", "warehouse_zone_id", "profile_id", "assigned_user_id");
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id", "warehouse_zone_id", "profile_id");
        (await elsewhere.ReadJsonAsync()).AssertErrors("warehouse_id", "profile_id");
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheDevices_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsdIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var a = await RegisterAsync(client, "UID-A", "zebra_datawedge", "Alpha", north);
        _ = await RegisterAsync(client, "UID-B", "mobile_camera", "Beta");
        _ = await RegisterAsync(client, "UID-C", "zebra_datawedge", "Gamma");
        using var retired = await client.PutAsJsonAsync($"{Devices}/{a}", new { status = "retired" });

        Assert.Equal(HttpStatusCode.OK, retired.StatusCode);
        Assert.Equal(["Alpha", "Beta", "Gamma"], await NamesAsync(client, string.Empty));
        Assert.Equal(["Alpha"], await NamesAsync(client, "?warehouse_id=" + north));
        Assert.Equal(["Alpha", "Gamma"], await NamesAsync(client, "?vendor_driver=zebra_datawedge"));
        Assert.Equal(["Alpha"], await NamesAsync(client, "?status=retired"));
        Assert.Equal(["Beta"], await NamesAsync(client, "?search=uid-b"));
        Assert.Equal(["Gamma", "Beta", "Alpha"], await NamesAsync(client, "?sort_by=name&sort_dir=desc"));
        using var paged = await client.GetAtAsync(Devices + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Devices + "?grid_values=vendor_driver");
        using var invalid = await client.GetAtAsync(Devices + "?warehouse_id=x&vendor_driver=pager&status=" + new string('s', 21) + "&search=" + new string('s', 101));

        Assert.Equal("Beta", (await paged.ReadJsonAsync()).GetProperty("data")[0].GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "vendor_driver", "status", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndShow_AndDestroy_ReadAndRemoveTheDevice()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsdUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var bin = await factory.AddBinAsync(world.Tenant, warehouse, "receiving", "receiving");
        var profile = await CreateProfileAsync(client, "UPD-P", "mobile_camera");
        var id = await RegisterAsync(client, "UPD-1", "zebra_datawedge", "Gun");

        using var changed = await client.PutAsJsonAsync($"{Devices}/{id}", new { name = "Renamed", vendor_driver = "mobile_camera", model = "Pixel", os_version = "14", app_version = "2.0", warehouse_id = warehouse, warehouse_zone_id = bin.Zone, profile_id = profile, assigned_user_id = Guid.NewGuid(), status = "inactive" });
        using var cleared = await client.PutAsJsonAsync($"{Devices}/{id}", new { model = (string?)null, os_version = (string?)null, app_version = (string?)null, warehouse_id = (Guid?)null, warehouse_zone_id = (Guid?)null, profile_id = (Guid?)null, assigned_user_id = (Guid?)null });
        using var untouched = await client.PutAsJsonAsync($"{Devices}/{id}", new { });
        using var invalid = await client.PutAsJsonAsync($"{Devices}/{id}", new { vendor_driver = "pager", status = "lost", warehouse_id = Guid.NewGuid() });
        using var nulls = await client.PutAsJsonAsync($"{Devices}/{id}", new { name = (string?)null, vendor_driver = (string?)null });
        using var unknown = await client.PutAsJsonAsync($"{Devices}/{Guid.NewGuid()}", new { name = "Z" });
        using var shown = await client.GetAtAsync($"{Devices}/{id}");
        using var missing = await client.GetAtAsync($"{Devices}/{Guid.NewGuid()}");
        using var deleted = await client.DeleteAtAsync($"{Devices}/{id}");
        using var again = await client.DeleteAtAsync($"{Devices}/{id}");
        using var gone = await client.GetAtAsync($"{Devices}/{id}");

        var data = await changed.ReportDataAsync();
        Assert.Equal(("Renamed", "mobile_camera", "Pixel", "inactive", profile.ToString(), warehouse.ToString(), bin.Zone.ToString()), (
            data.GetProperty("name").GetString(),
            data.GetProperty("vendor_driver").GetString(),
            data.GetProperty("model").GetString(),
            data.GetProperty("status").GetString(),
            data.GetProperty("profile_id").GetString(),
            data.GetProperty("warehouse_id").GetString(),
            data.GetProperty("warehouse_zone_id").GetString()));
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (
            blank.GetProperty("model").ValueKind,
            blank.GetProperty("os_version").ValueKind,
            blank.GetProperty("app_version").ValueKind,
            blank.GetProperty("warehouse_id").ValueKind,
            blank.GetProperty("profile_id").ValueKind,
            blank.GetProperty("assigned_user_id").ValueKind));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("vendor_driver", "status", "warehouse_id");
        (await nulls.ReadJsonAsync()).AssertErrors("name", "vendor_driver");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("UPD-1", (await shown.ReportDataAsync()).GetProperty("device_uid").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Heartbeat_StoresTheTelemetry_KeepsWhatIsNotSent_AndMarksStaleDevicesOffline()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsdBeat");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await RegisterAsync(client, "BEAT-1", "zebra_datawedge");

        using var full = await client.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { battery_level = 80, is_charging = true, connectivity = "wifi", app_version = "3.0", telemetry = new { signal_dbm = -60, queued_events = 4, free_storage_mb = 900, scanner_status = "ok", custom = "kept" } });
        using var partial = await client.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { battery_level = 70 });
        using var unplugged = await client.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { is_charging = (bool?)null });
        using var empty = await client.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { });
        using var invalid = await client.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { battery_level = 101, connectivity = "carrier pigeon", app_version = new string('a', 41), telemetry = new { signal_dbm = 5, queued_events = -1, free_storage_mb = "lots", scanner_status = new string('s', 41) } });
        using var typed = await client.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { battery_level = "full", is_charging = "maybe", connectivity = 5, telemetry = "x" });
        using var low = await client.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { battery_level = -1 });
        using var unknown = await client.PostAsJsonAsync($"{Devices}/{Guid.NewGuid()}/heartbeat", new { battery_level = 1 });

        var stored = await full.ReportDataAsync();
        Assert.Equal((80, true, "wifi", "3.0", -60, "kept", true), (stored.GetProperty("battery_level").GetInt32(), stored.GetProperty("is_charging").GetBoolean(), stored.GetProperty("connectivity").GetString(), stored.GetProperty("app_version").GetString(), stored.GetProperty("telemetry").GetProperty("signal_dbm").GetInt32(), stored.GetProperty("telemetry").GetProperty("custom").GetString(), stored.GetProperty("is_online").GetBoolean()));
        var kept = await partial.ReportDataAsync();
        Assert.Equal((70, true, "wifi", -60), (kept.GetProperty("battery_level").GetInt32(), kept.GetProperty("is_charging").GetBoolean(), kept.GetProperty("connectivity").GetString(), kept.GetProperty("telemetry").GetProperty("signal_dbm").GetInt32()));
        Assert.False((await unplugged.ReportDataAsync()).GetProperty("is_charging").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("battery_level", "connectivity", "app_version", "telemetry.signal_dbm", "telemetry.queued_events", "telemetry.free_storage_mb", "telemetry.scanner_status");
        (await typed.ReadJsonAsync()).AssertErrors("battery_level", "is_charging", "connectivity", "telemetry");
        (await low.ReadJsonAsync()).AssertErrors("battery_level");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        await factory.InGlobalScopeAsync(async ctx =>
        {
            var device = await ctx.Set<ScannerDevice>().IgnoreQueryFilters().FirstAsync(d => d.Id == id);
            device.Touch(DateTime.UtcNow.AddHours(-2), "10.0.0.1");
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
        using var stale = await client.GetAtAsync($"{Devices}/{id}");
        var offline = await stale.ReportDataAsync();
        Assert.False(offline.GetProperty("is_online").GetBoolean());
        Assert.Equal("10.0.0.1", offline.GetProperty("last_ip").GetString());
    }

    [Fact]
    public async Task Provisioning_BuildsThePayloadOfEachDriver_AndCanBeDownloaded()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsdProv");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        // Registered before any profile exists: a device without one gets the default profile of its driver on registration
        var bare = await RegisterAsync(client, "bare.device:1", "zebra_datawedge");
        var zebraProfile = await CreateProfileAsync(
            client,
            "ZB.PRO",
            "zebra_datawedge",
            extra: new { symbologies = new[] { "ean13", "code128", "qr" }, config = new { intent_delivery = 1, keystroke_output = true, scanner_selection = "internal" }, feedback_rules = new { success = new { vibrate_ms = Array.Empty<int>() } } });
        var honeywellProfile = await CreateProfileAsync(client, "HW-1", "honeywell_mobility", extra: new { symbologies = new[] { "ean13", "ean8", "upca", "gs1_128", "gs1_datamatrix", "pdf417", "qr", "code39", "gs1_databar" }, feedback_rules = new { error = new { beep = string.Empty } } });
        var datalogicProfile = await CreateProfileAsync(client, "DL-1", "datalogic_sdk", extra: new { config = new { enable_decodewedge = false } });
        var rfidProfile = await CreateProfileAsync(client, "RF-1", "uhf_rfid_reader", extra: new { config = new { antenna_power_dbm = 20, tag_filter = new[] { "sgtin-96" } } });
        var cameraProfile = await CreateProfileAsync(client, "CAM-1", "mobile_camera", extra: new { symbologies = new[] { "qr" } });
        var wedgeProfile = await CreateProfileAsync(client, "KB-1", "keyboard_wedge", extra: new { wedge = new { prefix = ">", min_length = 8 } });

        var zebra = await RegisterAsync(client, "PROV-ZB", "zebra_datawedge", profile: zebraProfile);
        var honeywell = await RegisterAsync(client, "PROV-HW", "honeywell_mobility", profile: honeywellProfile);
        var datalogic = await RegisterAsync(client, "PROV-DL", "datalogic_sdk", profile: datalogicProfile);
        var rfid = await RegisterAsync(client, "PROV-RF", "uhf_rfid_reader", profile: rfidProfile);
        var camera = await RegisterAsync(client, "PROV-CAM", "mobile_camera", profile: cameraProfile);
        var wedge = await RegisterAsync(client, "PROV-KB", "keyboard_wedge", profile: wedgeProfile);

        var zebraData = await ProvisioningAsync(client, zebra);
        var setConfig = zebraData.GetProperty("payload").GetProperty("extras").GetProperty("com.symbol.datawedge.api.SET_CONFIG");
        Assert.Equal(("zebra_datawedge", "datawedge_set_config", "FFWMS_ZB_PRO", "ffwms_zb_pro.json", "PROV-ZB"), (zebraData.GetProperty("driver").GetString(), zebraData.GetProperty("format").GetString(), zebraData.GetProperty("profile_name").GetString(), zebraData.GetProperty("filename").GetString(), zebraData.GetProperty("device_uid").GetString()));
        Assert.Equal(64, zebraData.GetProperty("checksum").GetString()!.Length);
        var plugins = setConfig.GetProperty("PLUGIN_CONFIG");
        Assert.Equal(("true", "false", "internal", "false", "1", "true"), (
            plugins[0].GetProperty("PARAM_LIST").GetProperty("decoder_ean13").GetString(),
            plugins[0].GetProperty("PARAM_LIST").GetProperty("decoder_ean8").GetString(),
            plugins[0].GetProperty("PARAM_LIST").GetProperty("scanner_selection").GetString(),
            plugins[0].GetProperty("PARAM_LIST").GetProperty("decode_haptic_feedback").GetString(),
            plugins[1].GetProperty("PARAM_LIST").GetProperty("intent_delivery").GetString(),
            plugins[2].GetProperty("PARAM_LIST").GetProperty("keystroke_output_enabled").GetString()));

        var honeywellData = await ProvisioningAsync(client, honeywell);
        var properties = honeywellData.GetProperty("payload").GetProperty("extras").GetProperty("com.honeywell.aidc.extra.EXTRA_PROPERTIES");
        Assert.Equal(("honeywell_claim_scanner", true, true, false, true), (honeywellData.GetProperty("format").GetString(), properties.GetProperty("DEC_EAN13_ENABLED").GetBoolean(), properties.GetProperty("NOTIFY_GOOD_READ_ENABLED").GetBoolean(), properties.GetProperty("NOTIFY_BAD_READ_ENABLED").GetBoolean(), properties.GetProperty("DEC_CODE128_ENABLED").GetBoolean()));

        var datalogicData = await ProvisioningAsync(client, datalogic);
        Assert.Equal(("datalogic_decodewedge", false, "ean13", true, "red"), (datalogicData.GetProperty("format").GetString(), datalogicData.GetProperty("payload").GetProperty("decodewedge").GetProperty("enabled").GetBoolean(), datalogicData.GetProperty("payload").GetProperty("symbologies")[0].GetString(), datalogicData.GetProperty("payload").GetProperty("good_read_feedback").GetProperty("vibrate").GetBoolean(), datalogicData.GetProperty("payload").GetProperty("bad_read_feedback").GetProperty("led").GetString()));

        var rfidData = await ProvisioningAsync(client, rfid);
        Assert.Equal(("uhf_rfid_settings", 20, 1, "S1"), (rfidData.GetProperty("format").GetString(), rfidData.GetProperty("payload").GetProperty("reader").GetProperty("antenna_power_dbm").GetInt32(), rfidData.GetProperty("payload").GetProperty("reader").GetProperty("tag_filter").GetArrayLength(), rfidData.GetProperty("payload").GetProperty("reader").GetProperty("session").GetString()));

        var cameraData = await ProvisioningAsync(client, camera);
        Assert.Equal(("camera_settings", 1, "back"), (cameraData.GetProperty("format").GetString(), cameraData.GetProperty("payload").GetProperty("symbologies").GetArrayLength(), cameraData.GetProperty("payload").GetProperty("camera").GetProperty("facing").GetString()));

        var wedgeData = await ProvisioningAsync(client, wedge);
        Assert.Equal(("keyboard_wedge", ">", 8, "Enter"), (wedgeData.GetProperty("format").GetString(), wedgeData.GetProperty("payload").GetProperty("wedge").GetProperty("prefix").GetString(), wedgeData.GetProperty("payload").GetProperty("wedge").GetProperty("min_length").GetInt32(), wedgeData.GetProperty("payload").GetProperty("wedge").GetProperty("suffix").GetString()));

        var bareData = await ProvisioningAsync(client, bare);
        Assert.Equal("FFWMS_BARE_DEVICE_1", bareData.GetProperty("profile_name").GetString());

        using var download = await client.GetAtAsync($"{Devices}/{zebra}/provisioning?download=1");
        using var asTrue = await client.GetAtAsync($"{Devices}/{zebra}/provisioning?download=true");
        using var unknown = await client.GetAtAsync($"{Devices}/{Guid.NewGuid()}/provisioning");
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/json", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal("ffwms_zb_pro.json", download.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains("PROFILE_NAME", await download.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("application/json", asTrue.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task TheDevices_AreScopedToTheCompany_AndGuardedByTheModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsdAccess");
        var other = await factory.SeedInvoicingWorldAsync("WsdAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WsdDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await RegisterAsync(client, "ACC-1", "zebra_datawedge");

        using var crossShow = await foreign.GetAtAsync($"{Devices}/{id}");
        using var crossProvisioning = await foreign.GetAtAsync($"{Devices}/{id}/provisioning");
        using var crossHeartbeat = await foreign.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { battery_level = 1 });
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Devices}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Devices}/{id}");
        using var crossList = await foreign.GetAtAsync(Devices);
        using var deniedList = await denied.GetAtAsync(Devices);
        using var readerList = await reader.GetAtAsync(Devices);
        using var readerProvisioning = await reader.GetAtAsync($"{Devices}/{id}/provisioning");
        using var readerRegister = await reader.PostAsJsonAsync(Devices + "/register", new { device_uid = "RDR", vendor_driver = "zebra_datawedge" });
        using var readerHeartbeat = await reader.PostAsJsonAsync($"{Devices}/{id}/heartbeat", new { battery_level = 1 });
        using var readerDelete = await reader.DeleteAtAsync($"{Devices}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Devices);

        foreach (var response in new[] { crossShow, crossProvisioning, crossHeartbeat, crossUpdate, crossDelete })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerProvisioning.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRegister.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerHeartbeat.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> CreateProfileAsync(HttpClient client, string code, string driver, bool isDefault = false, bool isActive = true, object? extra = null)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code, ["name"] = "Profile " + code, ["vendor_driver"] = driver, ["is_default"] = isDefault, ["is_active"] = isActive };
        if (extra is not null)
        {
            foreach (var property in JsonSerializer.SerializeToElement(extra).EnumerateObject())
            {
                body[property.Name] = property.Value;
            }
        }

        using var response = await client.PostAsJsonAsync(Profiles, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<Guid> RegisterAsync(HttpClient client, string uid, string driver, string? name = null, Guid? warehouse = null, Guid? profile = null)
    {
        using var response = await client.PostAsJsonAsync(Devices + "/register", new { device_uid = uid, vendor_driver = driver, name, warehouse_id = warehouse, profile_id = profile });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<JsonElement> ProvisioningAsync(HttpClient client, Guid id)
    {
        using var response = await client.GetAtAsync($"{Devices}/{id}/provisioning");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.ReportDataAsync();
    }

    private static async Task<string[]> NamesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Devices + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => c.GetProperty("name").GetString()!)];
    }
}
