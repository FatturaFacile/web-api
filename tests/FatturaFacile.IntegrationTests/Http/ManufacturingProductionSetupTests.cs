// <copyright file="ManufacturingProductionSetupTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The working calendars, machines, posting accounts and KPIs of manufacturing.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingProductionSetupTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Items = "/api/v1/manufacturing/items";
    private const string Centers = "/api/v1/manufacturing/work-centers";
    private const string Routings = "/api/v1/manufacturing/routings";
    private const string Calendars = "/api/v1/manufacturing/working-calendars";
    private const string Machines = "/api/v1/manufacturing/machines";
    private const string Accounting = "/api/v1/manufacturing/settings/accounting";
    private const string Kpis = "/api/v1/manufacturing/kpis";

    [Fact]
    public async Task Calendars_ResolveDays_ScheduleRoutings_AndAreDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgCalendars");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var shifts = new[] { new { day_of_week = 1, shift_code = "D", start_time = "08:00", end_time = "16:00", break_minutes = 0 } };

        using var invalid = await client.PostAsJsonAsync(Calendars, new { timezone = "Nowhere/City", country_code = "DE", region_code = "1", inherit_holiday_calendar_id = Guid.NewGuid(), shifts = new[] { new { day_of_week = 9, start_time = "25:00" } }, closures = new[] { new { starts_on = "2026-02-01", ends_on = "2026-01-01" } } });
        var calendar = await Create(client, Calendars, new { code = "CH-TI", name = "Ticino", region_code = "ti", is_default = true, shifts, closures = new[] { new { starts_on = "2026-03-09", ends_on = "2026-03-09", reason = "Inventory" } } });
        var id = calendar.Id();
        using var taken = await client.PostAsJsonAsync(Calendars, new { code = "CH-TI", name = "Again" });
        var italian = (await Create(client, Calendars, new { code = "IT-MI", name = "Milano", country_code = "IT", region_code = "MI", timezone = "Europe/Rome", is_default = true })).Id();
        using var shown = await client.GetAtAsync($"{Calendars}/{id}");
        using var updated = await client.PutAsJsonAsync($"{Calendars}/{id}", new { name = "Ticino 2", shifts });
        using var list = await client.GetAtAsync(Calendars);
        using var preview = await client.GetAtAsync($"{Calendars}/{id}/preview-days?from=2026-03-02&to=2026-03-09");
        using var patron = await client.GetAtAsync($"{Calendars}/{italian}/preview-days?from=2026-12-07&to=2026-12-07");
        using var badWindow = await client.GetAtAsync($"{Calendars}/{id}/preview-days");
        var center = (await Create(client, Centers, new { work_center_code = "WC-1", name = "Center", working_calendar_id = id })).Id();
        var good = (await Create(client, Items, new { item_code = "FG", name = "Good", item_type = "finished_good" })).Id();
        var routing = (await Create(client, Routings, new { mfg_item_id = good, name = "R", operations = new[] { new { operation_code = "A", name = "A", work_center_id = center, run_time_minutes_per_unit = 600 } } })).Id();
        using var calculated = await client.PostAsJsonAsync($"{Routings}/{routing}/calculate-lead-time-and-cost", new { quantity = 1, start_datetime = "2026-03-02T07:00:00Z" });
        using var inUse = await client.DeleteAsync(new Uri($"{Calendars}/{id}", UriKind.Relative));
        using var deleted = await client.DeleteAsync(new Uri($"{Calendars}/{italian}", UriKind.Relative));
        using var missing = await client.GetAtAsync($"{Calendars}/{italian}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badWindow.StatusCode);
        var current = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.False(current.GetProperty("is_default").GetBoolean());
        Assert.Equal(480, current.GetProperty("shifts")[0].GetProperty("net_available_minutes").GetInt32());
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(1, (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("closures").GetArrayLength());
        Assert.Equal(2, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var days = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("working_shift", days[0].GetProperty("day_type").GetString());
        Assert.Equal("non_working_weekend", days[5].GetProperty("day_type").GetString());
        Assert.Equal("planned_shutdown", days[7].GetProperty("day_type").GetString());
        Assert.Equal("holiday", (await patron.ReadJsonAsync()).GetProperty("data")[0].GetProperty("day_type").GetString());

        // 600 minutes from Monday 08:00 local: 480 that day, then the next working Monday after the shutdown.
        var finish = (await calculated.ReadJsonAsync()).GetProperty("data").GetProperty("lead_time").GetProperty("calendar").GetProperty("finish_at").GetDateTime();
        Assert.Equal(new DateTime(2026, 3, 16, 9, 0, 0, DateTimeKind.Utc), finish.ToUniversalTime());
        Assert.Equal(HttpStatusCode.Conflict, inUse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Machines_AreManaged_AndReportTelemetry()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgMachines");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var center = (await Create(client, Centers, new { work_center_code = "WC-1", name = "Center" })).Id();
        var good = (await Create(client, Items, new { item_code = "FG", name = "Good", item_type = "finished_good" })).Id();

        using var invalid = await client.PostAsJsonAsync(Machines, new { work_center_id = Guid.NewGuid(), asset_id = Guid.NewGuid(), maintenance_schedule_id = Guid.NewGuid(), status = "broken", mes_profile = new { unknown = 1 } });
        var machine = await Create(client, Machines, new { machine_code = "M-1", name = "Lathe", work_center_id = center, is_industria_40_enabled = true, telemetry_endpoint_key = "secret-key", parallel_capacity_units = 2, mes_profile = new { debounce_ms = 100, tag_roles = new { run = "Running" } } });
        var id = machine.Id();
        var plain = (await Create(client, Machines, new { machine_code = "M-2", name = "Saw", work_center_id = center })).Id();
        using var taken = await client.PostAsJsonAsync(Machines, new { machine_code = "M-1", name = "Copy", work_center_id = center });
        using var updated = await client.PutAsJsonAsync($"{Machines}/{id}", new { name = "Lathe 2", status = "maintenance" });
        using var shown = await client.GetAtAsync($"{Machines}/{id}");
        using var list = await client.GetAtAsync($"{Machines}?work_center_id={center}&status=maintenance");
        using var hierarchy = await client.GetAtAsync($"{Centers}/{center}/hierarchy");
        using var wrongKey = await client.PostAsJsonAsync($"{Machines}/{id}/telemetry-ping", new { telemetry_endpoint_key = "nope" });
        using var disabled = await client.PostAsJsonAsync($"{Machines}/{plain}/telemetry-ping", new { telemetry_endpoint_key = "secret-key" });
        using var badPeriod = await client.PostAsJsonAsync($"{Machines}/{id}/telemetry-ping", new { telemetry_endpoint_key = "secret-key", period_start = "2026-03-02T08:00:00Z" });
        using var ping = await client.PostAsJsonAsync($"{Machines}/{id}/telemetry-ping", new { telemetry_endpoint_key = "secret-key", status = "idle", period_start = "2026-03-02T08:00:00Z", period_end = "2026-03-02T09:00:00Z", good_units = 10 });
        _ = await Create(client, Routings, new { mfg_item_id = good, name = "R", operations = new[] { new { operation_code = "A", name = "A", work_center_id = center, machine_center_id = id } } });
        using var inUse = await client.DeleteAsync(new Uri($"{Machines}/{id}", UriKind.Relative));
        using var deleted = await client.DeleteAsync(new Uri($"{Machines}/{plain}", UriKind.Relative));
        using var missing = await client.GetAtAsync($"{Machines}/{plain}");

        Assert.All(new[] { invalid, taken, wrongKey, disabled, badPeriod }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.True(machine.GetProperty("has_telemetry_endpoint_key").GetBoolean());
        Assert.Equal(100, machine.GetProperty("mes_profile").GetProperty("debounce_ms").GetInt32());
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Lathe 2", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await hierarchy.ReadJsonAsync()).GetProperty("data").GetProperty("machines").GetArrayLength());
        Assert.Equal("idle", (await ping.ReadJsonAsync()).GetProperty("data").GetProperty("telemetry_status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, inUse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Accounts_FallBackToDefaults_AndKpisNeedAWindow()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await Create(client, Centers, new { work_center_code = "WC-1", name = "Center" });

        using var invalid = await client.PutAsJsonAsync(Accounting, new { wip_account_code = "no spaces" });
        using var changed = await client.PutAsJsonAsync(Accounting, new { wip_account_code = "1299" });
        using var changedAgain = await client.PutAsJsonAsync(Accounting, new { wip_account_code = "1298", raw_material_account_code = "1201" });
        using var reset = await client.PutAsJsonAsync(Accounting, new { wip_account_code = (string?)null });
        using var shown = await client.GetAtAsync(Accounting);
        using var kpis = await client.GetAtAsync($"{Kpis}?from=2026-03-01&to=2026-03-31");
        using var noWindow = await client.GetAtAsync(Kpis);
        using var unknownCenter = await client.GetAtAsync($"{Kpis}?from=2026-03-01&to=2026-03-31&work_center_id={Guid.NewGuid()}");

        Assert.All(new[] { invalid, noWindow, unknownCenter }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal("1299", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("wip_account_code").GetString());
        Assert.Equal("1298", (await changedAgain.ReadJsonAsync()).GetProperty("data").GetProperty("wip_account_code").GetString());
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
        var codes = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("1210", codes.GetProperty("wip_account_code").GetString());
        Assert.Equal("1201", codes.GetProperty("raw_material_account_code").GetString());
        var summary = (await kpis.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, summary.GetProperty("orders").GetProperty("completed").GetInt32());
        Assert.Equal(1, summary.GetProperty("work_centers").GetArrayLength());
    }

    private static async Task<JsonElement> Create(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
