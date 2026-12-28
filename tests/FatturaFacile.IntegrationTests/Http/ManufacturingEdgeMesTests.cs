// <copyright file="ManufacturingEdgeMesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using FatturaFacile.Application.ManufacturingMes;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The edge gateways, the signal mappings and the signed MES Core routes.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingEdgeMesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/manufacturing";
    private const string Secret = "mes-test-secret";

    [Fact]
    public async Task Gateway_SendsSignedTelemetryAndMappedMessages()
    {
        var plant = await Plant.CreateAsync(factory, "EdgeFlow");
        var client = plant.Client;
        var gateway = await Data(() => client.PostAsJsonAsync($"{Root}/edge/gateways", new { name = "Line 1" }), HttpStatusCode.Created);
        var secret = gateway.GetProperty("secret").GetString()!;
        var listed = await Data(() => client.GetAtAsync($"{Root}/edge/gateways"), HttpStatusCode.OK);
        Assert.False(listed[0].TryGetProperty("secret", out _));
        await Expect(() => client.PostAsJsonAsync($"{Root}/edge/gateways", new { name = string.Empty }), HttpStatusCode.UnprocessableEntity);

        var map = new { machine_id = plant.Machine, protocol = "mqtt", source_key = "plant/+/state", signal = "state", state_map = new Dictionary<string, string>(StringComparer.Ordinal) { ["1"] = "RUNNING" } };
        var created = await Data(() => client.PostAsJsonAsync($"{Root}/machine-signal-maps", map), HttpStatusCode.Created);
        await Expect(() => client.PostAsJsonAsync($"{Root}/machine-signal-maps", map), HttpStatusCode.UnprocessableEntity);
        await Expect(() => client.PostAsJsonAsync($"{Root}/machine-signal-maps", new { machine_id = plant.Machine, protocol = "modbus", source_key = "bad", signal = "piece_count" }), HttpStatusCode.UnprocessableEntity);
        var counter = new { machine_id = plant.Machine, protocol = "modbus", source_key = "holding:10", signal = "piece_count", data_type = "uint32", scale_factor = 2 };
        _ = await Data(() => client.PostAsJsonAsync($"{Root}/machine-signal-maps", counter), HttpStatusCode.Created);
        var updated = await Data(() => client.PutAsJsonAsync($"{Root}/machine-signal-maps/{created.Id()}", map), HttpStatusCode.OK);
        Assert.Equal("RUNNING", updated.GetProperty("state_map").GetProperty("1").GetString());
        var filtered = await Data(() => client.GetAtAsync($"{Root}/machine-signal-maps?protocol=mqtt&machine_id={plant.Machine}"), HttpStatusCode.OK);
        Assert.Equal(1, filtered.GetArrayLength());

        using var device = factory.CreateClient();
        var telemetry = JsonSerializer.Serialize(new { events = new[] { new { event_uuid = Guid.NewGuid(), machine_id = plant.Machine, state = "RUNNING", occurred_at = "2026-01-05T08:00:00Z" }, new { event_uuid = Guid.NewGuid(), machine_id = Guid.NewGuid().ToString(), state = "IDLE", occurred_at = "2026-01-05T08:00:00Z" } } });
        var accepted = await Data(() => Relay(device, $"{Root}/edge/telemetry", gateway.Id(), secret, telemetry), HttpStatusCode.OK);
        Assert.Equal(1, accepted.GetProperty("accepted").GetInt32());
        Assert.Equal(1, accepted.GetProperty("rejected").GetArrayLength());
        var resent = await Data(() => Relay(device, $"{Root}/edge/telemetry", gateway.Id(), secret, telemetry), HttpStatusCode.OK);
        Assert.Equal(1, resent.GetProperty("duplicates").GetInt32());
        await Expect(() => Relay(device, $"{Root}/edge/telemetry", gateway.Id(), "wrong", telemetry), HttpStatusCode.Unauthorized);
        await Expect(() => Relay(device, $"{Root}/edge/telemetry", gateway.Id(), secret, "{}"), HttpStatusCode.UnprocessableEntity);

        const string Mqtt = /*lang=json,strict*/ """{"protocol":"mqtt","messages":[{"topic":"plant/a/state","payload":1,"timestamp":1767600000},{"topic":"other","payload":1},{"payload":1}]}""";
        var states = await Data(() => Relay(device, $"{Root}/edge/gateway-messages", gateway.Id(), secret, Mqtt), HttpStatusCode.OK);
        Assert.Equal(1, states.GetProperty("states").GetProperty("accepted").GetInt32());
        Assert.Equal(1, states.GetProperty("unmapped").GetInt32());
        Assert.Equal(1, states.GetProperty("errors").GetArrayLength());
        const string Modbus = /*lang=json,strict*/ """{"protocol":"modbus","messages":[{"unit_id":1,"timestamp":"2026-01-05T09:00:00Z","blocks":[{"function":"holding","address":10,"registers":[0,21]}]}]}""";
        var readings = await Data(() => Relay(device, $"{Root}/edge/gateway-messages", gateway.Id(), secret, Modbus), HttpStatusCode.OK);
        Assert.Equal(1, readings.GetProperty("readings").GetProperty("accepted").GetInt32());

        using var deleted = await client.DeleteAsync(new Uri($"{Root}/machine-signal-maps/{created.Id()}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var missing = await client.DeleteAsync(new Uri($"{Root}/machine-signal-maps/{created.Id()}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task MesCore_PullsTheFeedAndSendsEvents()
    {
        var plant = await Plant.CreateAsync(factory, "MesSync");
        var key = new MesKeyOptions { Secret = Secret };
        key.Tenants.Add(plant.Tenant);
        factory.Services.GetRequiredService<IOptions<MesIntegrationOptions>>().Value.Keys["k1"] = key;
        using var core = factory.CreateClient();

        foreach (var resource in new[] { "machines", "work-orders", "shift-calendars", "reason-codes" })
        {
            var page = await Json(() => Signed(core, HttpMethod.Get, $"{Root}/mes-sync/{resource}", plant.Tenant), HttpStatusCode.OK);
            var manifest = await Json(() => Signed(core, HttpMethod.Get, $"{Root}/mes-sync/{resource}/manifest?limit=1", plant.Tenant), HttpStatusCode.OK);
            Assert.Equal(resource, page.GetProperty("resource").GetString());
            if (manifest.GetProperty("has_more").GetBoolean())
            {
                _ = await Json(() => Signed(core, HttpMethod.Get, $"{Root}/mes-sync/{resource}/manifest?cursor={manifest.GetProperty("next_cursor").GetString()}", plant.Tenant), HttpStatusCode.OK);
            }
        }

        var first = await Json(() => Signed(core, HttpMethod.Get, $"{Root}/mes-sync/machines", plant.Tenant), HttpStatusCode.OK);
        var cursor = first.GetProperty("watermark").GetInt64();
        using (var removed = await plant.Client.DeleteAsync(new Uri($"{Root}/machines/{plant.Machine}", UriKind.Relative)))
        {
            Assert.True(removed.IsSuccessStatusCode, removed.StatusCode.ToString());
        }

        var changes = await Json(() => Signed(core, HttpMethod.Get, string.Create(CultureInfo.InvariantCulture, $"{Root}/mes-sync/machines?after_seq={cursor}"), plant.Tenant), HttpStatusCode.OK);
        Assert.True(changes.GetProperty("data")[0].GetProperty("deleted").GetBoolean());
        _ = await Json(() => Signed(core, HttpMethod.Get, $"{Root}/mes-sync/machines?updated_since=2000-01-01T00:00:00Z&limit=1", plant.Tenant), HttpStatusCode.OK);
        await Expect(() => Signed(core, HttpMethod.Get, $"{Root}/mes-sync/machines?after_seq=999999", plant.Tenant), HttpStatusCode.Gone);
        await Expect(() => Signed(core, HttpMethod.Get, $"{Root}/mes-sync/machines", Guid.NewGuid()), HttpStatusCode.Forbidden);
        await Expect(() => Signed(core, HttpMethod.Get, $"{Root}/mes-sync/machines", plant.Tenant, secret: "wrong"), HttpStatusCode.Unauthorized);

        var second = await Plant.AddMachineAsync(plant.Client, plant.Center, "M2");
        var snapshot = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["event_id"] = Guid.NewGuid(),
            ["idempotency_key"] = "k-1",
            ["event_type"] = "OeeShiftClosed",
            ["schema_version"] = 1,
            ["tenant_id"] = plant.Tenant,
            ["machine_id"] = second,
            ["scope"] = "Shift",
            ["scope_key"] = "s1",
            ["revision"] = 2,
            ["policy_version"] = 1,
            ["as_of_event_time"] = "2026-01-05T14:00:00Z",
            ["occurred_at"] = "2026-01-05T14:00:00Z",
            ["metrics"] = new { run_ms = 1000 },
        };
        var older = new Dictionary<string, object>(snapshot, StringComparer.Ordinal) { ["event_id"] = Guid.NewGuid(), ["revision"] = 1 };
        var body = JsonSerializer.Serialize(new { events = new object[] { snapshot, snapshot, older, new { event_id = "x" } } });
        var feedback = await Json(() => Signed(core, HttpMethod.Post, $"{Root}/mes-feedback/events", plant.Tenant, body), HttpStatusCode.MultiStatus);
        Assert.Equal(["applied", "duplicate", "stale", "rejected"], feedback.GetProperty("results").EnumerateArray().Select(r => r.GetProperty("status").GetString()));

        var wire = JsonSerializer.Serialize(new
        {
            events = new object[]
            {
                new { id = Guid.NewGuid(), dedupe_key = "d-1", type = "MachineAlarmRaised", occurred_at = "2026-01-05T15:00:00Z", payload = new { machine_id = second, raised_at = "2026-01-05T15:00:00Z" } },
                new { id = Guid.NewGuid(), dedupe_key = "d-2", type = "OeeSnapshotRevised", occurred_at = "2026-01-05T15:00:00Z", payload = new { machine_id = second } },
            },
        });
        var relayed = await Json(() => Signed(core, HttpMethod.Post, $"{Root}/mes-events", plant.Tenant, wire), HttpStatusCode.MultiStatus);
        Assert.Equal(["applied", "rejected"], relayed.GetProperty("results").EnumerateArray().Select(r => r.GetProperty("status").GetString()));
    }

    private static async Task<HttpResponseMessage> Relay(HttpClient client, string url, string gateway, string secret, string body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(url, UriKind.Relative)) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add("X-Gateway-Id", gateway);
        request.Headers.Add("X-Signature", GatewayAuthenticator.Sign(secret, body));
        return await client.SendAsync(request);
    }

    private static async Task<HttpResponseMessage> Signed(HttpClient client, HttpMethod method, string url, Guid tenant, string body = "", string secret = Secret)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        using var request = new HttpRequestMessage(method, new Uri(url, UriKind.Relative));
        if (body.Length > 0)
        {
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        }

        request.Headers.Add("X-Tenant-Id", tenant.ToString());
        request.Headers.Add("X-Mes-Signature", string.Create(CultureInfo.InvariantCulture, $"t={now},kid=k1,v1={MesCallerAuthenticator.Sign(secret, now, body)}"));
        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> Json(Func<Task<HttpResponseMessage>> send, HttpStatusCode expected)
    {
        using var response = await send();
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, $"{response.RequestMessage?.RequestUri}: {json}");
        return json.Clone();
    }

    private static async Task<JsonElement> Data(Func<Task<HttpResponseMessage>> send, HttpStatusCode expected) =>
        (await Json(send, expected)).GetProperty("data");

    private static async Task Expect(Func<Task<HttpResponseMessage>> send, HttpStatusCode expected)
    {
        using var response = await send();
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{response.RequestMessage?.RequestUri}: {text}");
    }

    private sealed record Plant(HttpClient Client, Guid Tenant, string Center, string Machine)
    {
        public static async Task<Plant> CreateAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedInventoryWorldAsync(label);
            var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
            var center = (await Data(() => client.PostAsJsonAsync($"{Root}/work-centers", new { work_center_code = "WC", name = "Center", capacity_hours_per_day = 8 }), HttpStatusCode.Created)).Id();
            var machine = await AddMachineAsync(client, center, "M1");
            return new Plant(client, world.Tenant, center, machine);
        }

        public static async Task<string> AddMachineAsync(HttpClient client, string center, string code) =>
            (await Data(() => client.PostAsJsonAsync($"{Root}/machines", new { machine_code = code, name = code, work_center_id = center }), HttpStatusCode.Created)).Id();
    }
}
