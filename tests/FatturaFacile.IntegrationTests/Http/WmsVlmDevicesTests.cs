// <copyright file="WmsVlmDevicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Wms;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The registry of the vertical lift modules: registration with a secret shown once, validation, listing, changes, deletion, the
/// rotation of the secret and the check of the gateway.
/// </summary>
/// <param name="factory">The API host with the scripted lift gateway.</param>
public sealed class WmsVlmDevicesTests(VlmFactory factory) : IClassFixture<VlmFactory>
{
    private const string Devices = "/api/v1/wms/vlm/devices";
    private const string Requests = "/api/v1/wms/vlm/requests";

    [Fact]
    public async Task Store_RegistersALift_ShowsTheSecretOnce_AndKeepsItProtected()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var bin = await factory.AddBinAsync(world.Tenant, warehouse, "picking", "storage");

        using var stored = await client.PostAsJsonAsync(Devices, new
        {
            warehouse_id = warehouse,
            warehouse_zone_id = bin.Zone,
            code = "VLM-1",
            name = "Modula 1",
            vendor = "modula",
            endpoint_url = "https://lift.example.test/gateway",
            auth_token = "gateway-token",
            is_active = true,
            settings = new { dispatch_path = "/custom/call", operations = new { pick = "TAKE" }, statuses = new Dictionary<string, string> { ["FINISHED"] = "completed" } },
            notes = "Hall 2",
        });
        using var minimal = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, code = "VLM-2", name = "Kardex 1", vendor = "kardex", settings = Array.Empty<string>() });

        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        var body = await stored.ReadJsonAsync();
        var data = body.GetProperty("data");
        var secret = body.GetProperty("meta").GetProperty("callback_secret").GetString()!;
        var id = data.GetProperty("id").GetGuid();
        Assert.Equal(48, secret.Length);
        Assert.Equal(("VLM-1", "modula", "offline", true, true, true), (data.GetProperty("code").GetString(), data.GetProperty("vendor").GetString(), data.GetProperty("status").GetString(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("has_auth_token").GetBoolean(), data.GetProperty("has_callback_secret").GetBoolean()));
        Assert.Equal($"/api/v1/wms/vlm/callbacks/{id}", data.GetProperty("callback_url").GetString());
        Assert.Equal(("MAIN", bin.Zone.ToString(), "/custom/call"), (data.GetProperty("warehouse").GetProperty("code").GetString(), data.GetProperty("zone").GetProperty("id").GetString(), data.GetProperty("settings").GetProperty("dispatch_path").GetString()));
        Assert.False(data.TryGetProperty("auth_token", out _));
        Assert.False(data.TryGetProperty("callback_secret", out _));
        var row = await factory.InGlobalScopeAsync(ctx => ctx.Set<VlmDevice>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(d => d.Id == id));
        Assert.NotEqual(secret, row.CallbackSecretProtected);
        Assert.NotEqual("gateway-token", row.AuthTokenProtected);
        Assert.False(string.IsNullOrEmpty(row.AuthTokenProtected));
        Assert.Equal(HttpStatusCode.Created, minimal.StatusCode);
        var plain = (await minimal.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((false, true, JsonValueKind.Null, JsonValueKind.Null), (plain.GetProperty("has_auth_token").GetBoolean(), plain.GetProperty("is_active").GetBoolean(), plain.GetProperty("warehouse_zone_id").ValueKind, plain.GetProperty("endpoint_url").ValueKind));
        using var shown = await client.GetAtAsync($"{Devices}/{id}");
        Assert.False((await shown.ReportDataAsync()).TryGetProperty("callback_secret", out _));
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidMistypedAndForeignValues()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmInvalid");
        var other = await factory.SeedInvoicingWorldAsync("VlmInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var second = await factory.AddWarehouseAsync(world.Tenant, "Second");
        var foreign = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var zoneOfSecond = await factory.AddBinAsync(world.Tenant, second, "picking", "storage");
        _ = await CreateAsync(client, warehouse, "TAKEN");

        using var empty = await client.PostAsJsonAsync(Devices, new { });
        using var invalid = await client.PostAsJsonAsync(Devices, new
        {
            warehouse_id = warehouse,
            code = new string('c', 41),
            name = new string('n', 121),
            vendor = "pager",
            endpoint_url = "ftp://lift.example.test",
            auth_token = new string('t', 501),
            notes = new string('x', 5001),
            settings = new { ping_path = new string('p', 201), operations = new { pick = new string('o', 41) }, statuses = new Dictionary<string, string> { ["DONE"] = "queued" } },
        });
        using var badUrl = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, code = "U1", name = "U", vendor = "haenel", endpoint_url = "not a url" });
        using var badSettings = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, code = "S1", name = "S", vendor = "haenel", settings = new { operations = "x", statuses = new[] { 1 } } });
        using var textSettings = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, code = "S2", name = "S", vendor = "haenel", settings = "x" });
        using var typed = await client.PostAsJsonAsync(Devices, new { warehouse_id = "nope", warehouse_zone_id = "nope", code = 5, name = true, vendor = 1, endpoint_url = 3, auth_token = 4, is_active = "maybe", notes = 6 });
        using var unknown = await client.PostAsJsonAsync(Devices, new { warehouse_id = Guid.NewGuid(), warehouse_zone_id = Guid.NewGuid(), code = "N1", name = "N", vendor = "modula" });
        using var elsewhere = await client.PostAsJsonAsync(Devices, new { warehouse_id = foreign, code = "N2", name = "N", vendor = "modula" });
        using var wrongZone = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, warehouse_zone_id = zoneOfSecond.Zone, code = "N3", name = "N", vendor = "modula" });
        using var unknownZone = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, warehouse_zone_id = Guid.NewGuid(), code = "N4", name = "N", vendor = "modula" });
        using var duplicate = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, code = "TAKEN", name = "Again", vendor = "modula" });
        using var otherWarehouse = await client.PostAsJsonAsync(Devices, new { warehouse_id = second, code = "TAKEN", name = "Same code, other warehouse", vendor = "modula" });

        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "code", "name", "vendor");
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "vendor", "endpoint_url", "auth_token", "notes", "settings.ping_path", "settings.operations.pick", "settings.statuses.DONE");
        (await badUrl.ReadJsonAsync()).AssertErrors("endpoint_url");
        (await badSettings.ReadJsonAsync()).AssertErrors("settings.operations", "settings.statuses");
        (await textSettings.ReadJsonAsync()).AssertErrors("settings");
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "warehouse_zone_id", "code", "name", "vendor", "endpoint_url", "auth_token", "is_active", "notes");
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id", "warehouse_zone_id");
        (await elsewhere.ReadJsonAsync()).AssertErrors("warehouse_id");
        (await wrongZone.ReadJsonAsync()).AssertErrors("warehouse_zone_id");
        (await unknownZone.ReadJsonAsync()).AssertErrors("warehouse_zone_id");
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, otherWarehouse.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheLifts_AndRefusesBadFilters()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        var a = await CreateAsync(client, north, "AAA", vendor: "modula", name: "Alpha");
        _ = await CreateAsync(client, south, "BBB", vendor: "kardex", name: "Beta", active: false);
        _ = await CreateAsync(client, south, "CCC", vendor: "kardex", name: "Gamma");
        using var pinged = await client.PostAsync(new Uri($"{Devices}/{a.Id}/ping", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.OK, pinged.StatusCode);
        Assert.Equal(["AAA", "BBB", "CCC"], await CodesAsync(client, string.Empty));
        Assert.Equal(["AAA"], await CodesAsync(client, "?warehouse_id=" + north));
        Assert.Equal(["BBB", "CCC"], await CodesAsync(client, "?vendor=kardex"));
        Assert.Equal(["AAA"], await CodesAsync(client, "?status=idle"));
        Assert.Equal(["BBB"], await CodesAsync(client, "?is_active=false"));
        Assert.Equal(["AAA", "CCC"], await CodesAsync(client, "?is_active=1"));
        Assert.Equal(["CCC"], await CodesAsync(client, "?search=gam"));
        Assert.Equal(["CCC", "BBB", "AAA"], await CodesAsync(client, "?sort_by=code&sort_dir=desc"));
        using var paged = await client.GetAtAsync(Devices + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Devices + "?grid_values=vendor");
        using var invalid = await client.GetAtAsync(Devices + "?warehouse_id=x&vendor=pager&status=gone&is_active=maybe&search=" + new string('s', 101));

        Assert.Equal("BBB", (await paged.ReadJsonAsync()).GetProperty("data")[0].GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "vendor", "status", "is_active", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndShowAndDestroyReadAndRemoveTheLift()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var other = await factory.AddWarehouseAsync(world.Tenant, "Other");
        var zone = await factory.AddBinAsync(world.Tenant, warehouse, "picking", "storage");
        var foreignZone = await factory.AddBinAsync(world.Tenant, other, "picking", "storage");
        var lift = await CreateAsync(client, warehouse, "UPD-1");
        _ = await CreateAsync(client, warehouse, "UPD-2");

        using var changed = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { code = "UPD-1B", name = "Renamed", vendor = "haenel", warehouse_zone_id = zone.Zone, endpoint_url = "https://other.example.test", auth_token = "new-token", is_active = false, settings = new { status_path = "/s" }, notes = "Moved" });
        using var cleared = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { warehouse_zone_id = (Guid?)null, endpoint_url = (string?)null, auth_token = (string?)null, settings = (object?)null, notes = (string?)null });
        using var untouched = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { });
        using var invalid = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { code = new string('c', 41), vendor = "pager", endpoint_url = "ftp://x", settings = new { statuses = new Dictionary<string, string> { ["A"] = "queued" } } });
        using var nulls = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { code = (string?)null, name = (string?)null, vendor = (string?)null });
        using var duplicate = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { code = "UPD-2" });
        using var sameCode = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { code = "UPD-1B" });
        using var wrongZone = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { warehouse_zone_id = foreignZone.Zone });
        using var unknownZone = await client.PutAsJsonAsync($"{Devices}/{lift.Id}", new { warehouse_zone_id = Guid.NewGuid() });
        using var unknown = await client.PutAsJsonAsync($"{Devices}/{Guid.NewGuid()}", new { name = "Z" });
        using var shown = await client.GetAtAsync($"{Devices}/{lift.Id}");
        using var missing = await client.GetAtAsync($"{Devices}/{Guid.NewGuid()}");
        using var deleted = await client.DeleteAtAsync($"{Devices}/{lift.Id}");
        using var again = await client.DeleteAtAsync($"{Devices}/{lift.Id}");
        using var gone = await client.GetAtAsync($"{Devices}/{lift.Id}");

        var data = await changed.ReportDataAsync();
        Assert.Equal(("UPD-1B", "Renamed", "haenel", zone.Zone.ToString(), "https://other.example.test", false, "/s", "Moved", true), (
            data.GetProperty("code").GetString(),
            data.GetProperty("name").GetString(),
            data.GetProperty("vendor").GetString(),
            data.GetProperty("warehouse_zone_id").GetString(),
            data.GetProperty("endpoint_url").GetString(),
            data.GetProperty("is_active").GetBoolean(),
            data.GetProperty("settings").GetProperty("status_path").GetString(),
            data.GetProperty("notes").GetString(),
            data.GetProperty("has_auth_token").GetBoolean()));
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, false, "Renamed"), (
            blank.GetProperty("warehouse_zone_id").ValueKind,
            blank.GetProperty("endpoint_url").ValueKind,
            blank.GetProperty("settings").ValueKind,
            blank.GetProperty("notes").ValueKind,
            blank.GetProperty("has_auth_token").GetBoolean(),
            blank.GetProperty("name").GetString()));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "vendor", "endpoint_url", "settings.statuses.A");
        (await nulls.ReadJsonAsync()).AssertErrors("code", "name", "vendor");
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.OK, sameCode.StatusCode);
        (await wrongZone.ReadJsonAsync()).AssertErrors("warehouse_zone_id");
        (await unknownZone.ReadJsonAsync()).AssertErrors("warehouse_zone_id");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("UPD-1B", (await shown.ReportDataAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Destroy_IsRefusedWhileTheLiftHasOpenRequests()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmDestroy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await CreateAsync(client, warehouse, "BUSY");
        using var sent = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-1" });
        var request = (await sent.ReportDataAsync()).GetProperty("id").GetString();

        using var refused = await client.DeleteAtAsync($"{Devices}/{lift.Id}");
        using var cancelled = await client.PostAsync(new Uri($"{Requests}/{request}/cancel", UriKind.Relative), content: null);
        using var deleted = await client.DeleteAtAsync($"{Devices}/{lift.Id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    [Fact]
    public async Task RotateSecret_IssuesANewSecret_AndTheOldOneStopsWorking()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmRotate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await CreateAsync(client, warehouse, "ROT-1");
        using var sent = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-1" });
        var correlation = (await sent.ReportDataAsync()).GetProperty("correlation_id").GetString();

        using var rotated = await client.PostAsync(new Uri($"{Devices}/{lift.Id}/rotate-secret", UriKind.Relative), content: null);
        using var missing = await client.PostAsync(new Uri($"{Devices}/{Guid.NewGuid()}/rotate-secret", UriKind.Relative), content: null);
        var fresh = (await rotated.ReportDataAsync()).GetProperty("callback_secret").GetString()!;
        using var oldSecret = await WmsVlmCallbackTests.CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = correlation, status = "in_progress" });
        using var newSecret = await WmsVlmCallbackTests.CallbackAsync(anonymous, lift.Id, fresh, new { correlation_id = correlation, status = "in_progress" });

        Assert.Equal(HttpStatusCode.OK, rotated.StatusCode);
        Assert.Equal(($"/api/v1/wms/vlm/callbacks/{lift.Id}", 48, true), ((await rotated.ReportDataAsync()).GetProperty("callback_url").GetString(), fresh.Length, !string.Equals(fresh, lift.Secret, StringComparison.Ordinal)));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, oldSecret.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newSecret.StatusCode);
    }

    [Fact]
    public async Task Ping_RecordsWhatTheGatewayAnswered()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmPing");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await CreateAsync(client, warehouse, "PING-1");
        var unreachable = await CreateAsync(client, warehouse, "PING-2", endpoint: null);

        var idle = await PingAsync(client, lift.Id);
        using var sent = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-1" });
        var busy = await PingAsync(client, lift.Id);
        factory.Gateway.Answers = false;
        var silent = await PingAsync(client, lift.Id);
        factory.Gateway.FailPing = true;
        var down = await PingAsync(client, lift.Id);
        factory.Gateway.Reset();
        var noEndpoint = await PingAsync(client, unreachable.Id);
        using var missing = await client.PostAsync(new Uri($"{Devices}/{Guid.NewGuid()}/ping", UriKind.Relative), content: null);

        Assert.Equal(("idle", JsonValueKind.Null), (idle.GetProperty("status").GetString(), idle.GetProperty("last_error").ValueKind));
        Assert.NotEqual(JsonValueKind.Null, idle.GetProperty("last_seen_at").ValueKind);
        Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
        Assert.Equal("busy", busy.GetProperty("status").GetString());
        Assert.Equal(("offline", "The gateway of the lift did not answer."), (silent.GetProperty("status").GetString(), silent.GetProperty("last_error").GetString()));
        Assert.Equal(("offline", "Ping unreachable."), (down.GetProperty("status").GetString(), down.GetProperty("last_error").GetString()));
        Assert.Equal("offline", noEndpoint.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ForeignCompanies_SeeNothing()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmForeign");
        var other = await factory.SeedInvoicingWorldAsync("VlmForeignOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await CreateAsync(client, warehouse, "OWN-1");
        using var sent = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-1" });
        var request = (await sent.ReportDataAsync()).GetProperty("id").GetString();

        using var hiddenShow = await foreign.GetAtAsync($"{Devices}/{lift.Id}");
        using var hiddenPut = await foreign.PutAsJsonAsync($"{Devices}/{lift.Id}", new { name = "X" });
        using var hiddenDelete = await foreign.DeleteAtAsync($"{Devices}/{lift.Id}");
        using var hiddenRotate = await foreign.PostAsync(new Uri($"{Devices}/{lift.Id}/rotate-secret", UriKind.Relative), content: null);
        using var hiddenPing = await foreign.PostAsync(new Uri($"{Devices}/{lift.Id}/ping", UriKind.Relative), content: null);
        using var hiddenSubmit = await foreign.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-1" });
        using var hiddenRequest = await foreign.GetAtAsync($"{Requests}/{request}");
        using var listed = await foreign.GetAtAsync(Devices);

        Assert.All(new[] { hiddenShow, hiddenPut, hiddenDelete, hiddenRotate, hiddenPing, hiddenRequest }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.True(hiddenSubmit.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity);
        Assert.Empty((await listed.ReportDataAsync()).EnumerateArray());
    }

    internal static Task<LiftRef> CreateAsync(HttpClient client, Guid warehouse, string code, string vendor = "modula", string? name = null, bool active = true, string? endpoint = "https://lift.example.test")
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateCoreAsync(client, warehouse, code, vendor, name, active, endpoint);
    }

    private static async Task<LiftRef> CreateCoreAsync(HttpClient client, Guid warehouse, string code, string vendor, string? name, bool active, string? endpoint)
    {
        using var stored = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, code, name = name ?? code, vendor, endpoint_url = endpoint, is_active = active });
        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        var body = await stored.ReadJsonAsync();
        return new LiftRef(body.GetProperty("data").GetProperty("id").GetGuid(), body.GetProperty("meta").GetProperty("callback_secret").GetString()!);
    }

    private static async Task<JsonElement> PingAsync(HttpClient client, Guid id)
    {
        using var pinged = await client.PostAsync(new Uri($"{Devices}/{id}/ping", UriKind.Relative), content: null);
        Assert.Equal(HttpStatusCode.OK, pinged.StatusCode);
        return (await pinged.ReportDataAsync()).Clone();
    }

    private static async Task<List<string?>> CodesAsync(HttpClient client, string query)
    {
        using var listed = await client.GetAtAsync(Devices + query);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        return [.. (await listed.ReportDataAsync()).EnumerateArray().Select(d => d.GetProperty("code").GetString())];
    }

    /// <summary>A registered lift and its callback secret.</summary>
    /// <param name="Id">The lift.</param>
    /// <param name="Secret">The callback secret shown at registration.</param>
    internal sealed record LiftRef(Guid Id, string Secret);
}
