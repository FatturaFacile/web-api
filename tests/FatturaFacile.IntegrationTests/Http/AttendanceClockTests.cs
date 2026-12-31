// <copyright file="AttendanceClockTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The time clock over HTTP: the punches, the consent, the geofence check, the daily entry, the settings and the sites.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AttendanceClockTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/attendance";
    private const string Employees = "/api/v1/hr/employees";

    /// <summary>An employee follows the shift, a repeat of a punch is recognised, and the shift state and the totals follow.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Clock_FollowsTheShift_AndRecognisesRepeats()
    {
        await WaitForSafeSecondAsync();
        var world = await factory.SeedPurchasesWorldAsync("AttClock");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-att@example.test");

        using var before = await member.GetAtAsync($"{Base}/status");
        using var invalid = await member.PostAsJsonAsync($"{Base}/clock", new { event_type = "lunch", latitude = 91, accuracy_meters = 1_000_000 });
        using var breakFirst = await member.PostAsJsonAsync($"{Base}/break-start", new { });
        using var dailyNotAllowed = await member.PostAsJsonAsync($"{Base}/simplified-daily", new { work_date = "2020-06-02", duration_minutes = 450, work_mode = "on_site_office" });
        var punch = new { latitude = 46.0, longitude = 9.0, wifi_ssid = "Guest", device_info = "Pixel" };
        using var clockIn = await member.PostAsJsonAsync($"{Base}/clock-in", punch);
        using var repeated = await member.PostAsJsonAsync($"{Base}/clock-in", punch);
        using var working = await member.GetAtAsync($"{Base}/status");
        using var breakStart = await member.PostAsJsonAsync($"{Base}/break-start", new { work_mode = "on_site_office" });
        using var onBreak = await member.GetAtAsync($"{Base}/status");
        using var breakEnd = await member.PostAsJsonAsync($"{Base}/break-end", new { channel = "mobile_app" });
        using var clockOut = await member.PostAsJsonAsync($"{Base}/clock", new { event_type = "clock_out", work_mode = "on_site_office", notes = "Done" });
        using var outAgain = await member.PostAsJsonAsync($"{Base}/clock-out", new { });
        using var outLater = await member.PostAsJsonAsync($"{Base}/clock-out", new { badge_or_device_identifier = "tag-9" });
        using var after = await member.GetAtAsync($"{Base}/status");
        using var foreign = await member.GetAtAsync($"{Base}/status?employee_id={Guid.NewGuid()}");
        using var asOwner = await owner.GetAtAsync($"{Base}/status?employee_id={memberId}");
        using var unknown = await owner.GetAtAsync($"{Base}/status?employee_id={Guid.NewGuid()}");
        using var badId = await owner.GetAtAsync($"{Base}/status?employee_id=nope");
        using var events = await member.GetAtAsync("/api/v1/hr/me/time/events");

        using var ownerClock = await owner.PostAsJsonAsync($"{Base}/clock-in", new { });
        using var ownerStatus = await owner.GetAtAsync($"{Base}/status");
        using var readerClock = await reader.PostAsJsonAsync($"{Base}/clock-in", new { });
        using var readerStatus = await reader.GetAtAsync($"{Base}/status");

        var state = (await before.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("clocked_out", state.GetProperty("state").GetString());
        Assert.Equal(["clock_in"], Texts(state.GetProperty("allowed_actions")));
        Assert.Equal("CH", state.GetProperty("profile").GetProperty("jurisdiction").GetString());
        Assert.Equal("Detailed", state.GetProperty("profile").GetProperty("recording_mode").GetString());
        Assert.True(state.GetProperty("settings").GetProperty("is_default").GetBoolean());
        Assert.Equal("Ada Rossi", state.GetProperty("employee").GetProperty("full_name").GetString());
        Assert.False(state.GetProperty("simplified_entry").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "event_type", "work_mode", "latitude", "longitude", "accuracy_meters" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, breakFirst.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, dailyNotAllowed.StatusCode);

        Assert.Equal(HttpStatusCode.Created, clockIn.StatusCode);
        var first = (await clockIn.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("In", first.GetProperty("event").GetProperty("event_type").GetString());
        Assert.Equal("on_site_office", first.GetProperty("attendance").GetProperty("work_mode").GetString());
        Assert.Equal("web", first.GetProperty("attendance").GetProperty("channel").GetString());
        Assert.False(first.GetProperty("attendance").GetProperty("is_within_geofence").GetBoolean());
        Assert.False(first.GetProperty("duplicate").GetBoolean());
        Assert.True(first.GetProperty("day").GetProperty("open").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        var again = (await repeated.ReadJsonAsync()).GetProperty("data");
        Assert.True(again.GetProperty("duplicate").GetBoolean());
        Assert.Equal(first.GetProperty("event").Id(), again.GetProperty("event").Id());

        var shift = (await working.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("working", shift.GetProperty("state").GetString());
        Assert.Equal("on_site_office", shift.GetProperty("work_mode").GetString());
        Assert.Equal(["break_start", "clock_out"], Texts(shift.GetProperty("allowed_actions")));
        Assert.Equal(1, shift.GetProperty("events").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, breakStart.StatusCode);
        Assert.Equal("on_break", (await onBreak.ReadJsonAsync()).GetProperty("data").GetProperty("state").GetString());
        Assert.Equal(HttpStatusCode.Created, breakEnd.StatusCode);
        Assert.Equal("mobile_app", (await breakEnd.ReadJsonAsync()).GetProperty("data").GetProperty("attendance").GetProperty("channel").GetString());
        Assert.Equal(HttpStatusCode.Created, clockOut.StatusCode);
        var closed = (await clockOut.ReadJsonAsync()).GetProperty("data");
        Assert.False(closed.GetProperty("day").GetProperty("open").GetBoolean());
        Assert.Equal("clocked_out", closed.GetProperty("day").GetProperty("state").GetString());
        Assert.Equal("Done", closed.GetProperty("event").GetProperty("note").GetString());
        Assert.Equal(HttpStatusCode.OK, outAgain.StatusCode);
        Assert.True((await outAgain.ReadJsonAsync()).GetProperty("data").GetProperty("duplicate").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outLater.StatusCode);
        var finished = (await after.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("clocked_out", finished.GetProperty("state").GetString());
        Assert.Equal(4, finished.GetProperty("events").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, finished.GetProperty("shift_started_at").ValueKind);

        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.OK, asOwner.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);
        Assert.Equal(4, (await events.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        Assert.Equal(HttpStatusCode.Forbidden, ownerClock.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ownerStatus.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerClock.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStatus.StatusCode);
    }

    /// <summary>The strict geofence refuses a punch outside the zone, the Italian consent is needed first, and remote work reads no position.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Geofence_BlocksOutsideZone_AndNeedsConsentInItaly()
    {
        await WaitForSafeSecondAsync();
        var world = await factory.SeedPurchasesWorldAsync("AttGeofence");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-geo@example.test");
        var site = await owner.CreateAsync($"{Base}/geofence-sites", new { name = "Zurich", code = "ZRH", country_code = "CH", latitude = 47.0, longitude = 8.0, radius_meters = 200, allowed_wifi_ssids = new[] { "Guest" } });
        using var strict = await owner.PutAsJsonAsync($"{Base}/settings", new { geofence_enforcement_mode = "strict_block" });

        using var outside = await member.PostAsJsonAsync($"{Base}/clock-in", new { latitude = 46.0, longitude = 9.0 });
        using var noInput = await member.PostAsJsonAsync($"{Base}/clock-in", new { });
        using var byWifi = await member.PostAsJsonAsync($"{Base}/clock-in", new { wifi_ssid = "guest" });
        using var leaving = await member.PostAsJsonAsync($"{Base}/clock-out", new { latitude = 47.0, longitude = 8.0 });

        var profile = new TimeProfile { UserId = memberId, Jurisdiction = "IT" };
        profile.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(profile);
            return await db.SaveChangesAsync();
        });
        // Another device, so the swipe is not taken for a retry of the clock-in of the same minute
        using var withoutConsent = await member.PostAsJsonAsync($"{Base}/clock-in", new { latitude = 47.0, longitude = 8.0, badge_or_device_identifier = "tag-1" });
        using var notAccepted = await member.PostAsJsonAsync($"{Base}/gps-consent", new { accepted = false });
        using var missing = await member.PostAsJsonAsync($"{Base}/gps-consent", new { });
        using var accepted = await member.PostAsJsonAsync($"{Base}/gps-consent", new { accepted = true });
        using var inside = await member.PostAsJsonAsync($"{Base}/clock", new { event_type = "clock_in", work_mode = "on_site_office", latitude = 47.0, longitude = 8.0, accuracy_meters = 12, virtual_geofence_site_id = site.Id(), badge_or_device_identifier = "tag-2" });
        using var remote = await member.PostAsJsonAsync($"{Base}/clock-out", new { work_mode = "remote_smart_working", latitude = 46.0, longitude = 9.0, badge_or_device_identifier = "tag-3" });
        using var sites = await member.GetAtAsync($"{Base}/sites");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noInput.StatusCode);
        Assert.Equal(HttpStatusCode.Created, byWifi.StatusCode);
        var wifi = (await byWifi.ReadJsonAsync()).GetProperty("data").GetProperty("attendance");
        Assert.True(wifi.GetProperty("wifi_ssid_matched").GetBoolean());
        Assert.False(wifi.GetProperty("is_within_geofence").GetBoolean());
        Assert.Equal(site.Id(), wifi.GetProperty("site_id").GetString());
        Assert.Equal(HttpStatusCode.Created, leaving.StatusCode);
        Assert.True((await leaving.ReadJsonAsync()).GetProperty("data").GetProperty("attendance").GetProperty("is_within_geofence").GetBoolean());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutConsent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAccepted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        var consent = (await accepted.ReadJsonAsync()).GetProperty("data");
        Assert.True(consent.GetProperty("geolocation_enabled").GetBoolean());
        Assert.True(consent.GetProperty("privacy_notice_acknowledged").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, inside.StatusCode);
        var entry = (await inside.ReadJsonAsync()).GetProperty("data");
        Assert.True(entry.GetProperty("attendance").GetProperty("is_within_geofence").GetBoolean());
        Assert.Equal(12, entry.GetProperty("attendance").GetProperty("accuracy_meters").GetInt32());
        Assert.True(entry.GetProperty("event").GetProperty("has_gps").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, remote.StatusCode);
        var home = (await remote.ReadJsonAsync()).GetProperty("data");
        Assert.False(home.GetProperty("event").GetProperty("has_gps").GetBoolean());
        Assert.Equal(JsonValueKind.Null, home.GetProperty("attendance").GetProperty("site_id").ValueKind);
        Assert.Equal(["ZRH"], (await sites.ReadJsonAsync()).Strings("code"));
    }

    /// <summary>An employee on the simplified recording enters the duration of a day and cannot punch.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SimplifiedDaily_RecordsTheDuration_AndRefusesPunches()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttSimplified");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-simple@example.test");
        var profile = new TimeProfile { UserId = memberId, Jurisdiction = "CH", Mode = "Simplified" };
        profile.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(profile);
            return await db.SaveChangesAsync();
        });

        using var punch = await member.PostAsJsonAsync($"{Base}/clock-in", new { });
        using var status = await member.GetAtAsync($"{Base}/status");
        using var empty = await member.PostAsJsonAsync($"{Base}/simplified-daily", new { });
        using var tooLong = await member.PostAsJsonAsync($"{Base}/simplified-daily", new { work_date = "2020-06-02", duration_minutes = 1500, work_mode = "on_site_office" });
        using var future = await member.PostAsJsonAsync($"{Base}/simplified-daily", new { work_date = "2999-01-01", duration_minutes = 60, work_mode = "on_site_office" });
        using var created = await member.PostAsJsonAsync($"{Base}/simplified-daily", new { work_date = "2020-06-02", duration_minutes = 450, work_mode = "remote_smart_working" });
        using var changed = await member.PostAsJsonAsync($"{Base}/simplified-daily", new { work_date = "2020-06-02", duration_minutes = 400, work_mode = "on_site_office" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, punch.StatusCode);
        var widget = (await status.ReadJsonAsync()).GetProperty("data");
        Assert.True(widget.GetProperty("simplified_entry").GetBoolean());
        Assert.Equal(["simplified_daily_entry"], Texts(widget.GetProperty("allowed_actions")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("duration_minutes"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var day = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(450, day.GetProperty("worked_minutes").GetInt32());
        Assert.Equal("smart_working", day.GetProperty("work_location").GetString());
        Assert.Equal(HttpStatusCode.Created, changed.StatusCode);
        Assert.Equal(400, (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("worked_minutes").GetInt32());
    }

    /// <summary>The personnel office keeps the settings and the sites, the employees only read them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SettingsAndSites_AreKeptByThePersonnelOffice()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttSites");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var defaults = await member.GetAtAsync($"{Base}/settings");
        using var memberSave = await member.PutAsJsonAsync($"{Base}/settings", new { standard_daily_minutes = 480 });
        using var badSave = await owner.PutAsJsonAsync($"{Base}/settings", new { retention_lock_years = 4, geofence_enforcement_mode = "x", default_country_regime = "DE", standard_daily_minutes = 10 });
        using var saved = await owner.PutAsJsonAsync($"{Base}/settings", new { standard_daily_minutes = 480, retention_lock_years = 7, default_country_regime = "IT" });
        using var partial = await owner.PutAsJsonAsync($"{Base}/settings", new { geofence_enforcement_mode = "disabled" });
        using var reread = await member.GetAtAsync($"{Base}/settings");

        var initial = (await defaults.ReadJsonAsync()).GetProperty("data");
        Assert.True(initial.GetProperty("is_default").GetBoolean());
        Assert.Equal("warn_only", initial.GetProperty("geofence_enforcement_mode").GetString());
        Assert.Equal(5, initial.GetProperty("retention_lock_years").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, memberSave.StatusCode);
        var errors = await badSave.ReadJsonAsync();
        foreach (var key in new[] { "retention_lock_years", "geofence_enforcement_mode", "default_country_regime", "standard_daily_minutes" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.False((await saved.ReadJsonAsync()).GetProperty("data").GetProperty("is_default").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, partial.StatusCode);
        var current = (await reread.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(480, current.GetProperty("standard_daily_minutes").GetInt32());
        Assert.Equal(7, current.GetProperty("retention_lock_years").GetInt32());
        Assert.Equal("IT", current.GetProperty("default_country_regime").GetString());
        Assert.Equal("disabled", current.GetProperty("geofence_enforcement_mode").GetString());

        using var memberList = await member.GetAtAsync($"{Base}/geofence-sites");
        using var invalid = await owner.PostAsJsonAsync($"{Base}/geofence-sites", new { code = "bad code", country_radius = 1, latitude = 100, radius_meters = 5, allowed_wifi_ssids = new[] { "ok" } });
        var main = await owner.CreateAsync($"{Base}/geofence-sites", new { name = "Main office", code = "MAIN-1", address = "Via Roma 1", country_code = "IT", latitude = 45.46, longitude = 9.19, allowed_wifi_ssids = new[] { " Corp ", "Corp", "Guest" } });
        using var taken = await owner.PostAsJsonAsync($"{Base}/geofence-sites", new { name = "Other", code = "MAIN-1", country_code = "CH", latitude = 46.0, longitude = 8.0 });
        var depot = await owner.CreateAsync($"{Base}/geofence-sites", new { name = "Depot", code = "DEP", country_code = "CH", latitude = 46.0, longitude = 8.0, radius_meters = 500, is_active = false });
        using var all = await owner.GetAtAsync($"{Base}/geofence-sites");
        using var active = await owner.GetAtAsync($"{Base}/geofence-sites?is_active=true");
        using var inactive = await owner.GetAtAsync($"{Base}/geofence-sites?is_active=0");
        using var swiss = await owner.GetAtAsync($"{Base}/geofence-sites?country_code=ch");
        using var search = await owner.GetAtAsync($"{Base}/geofence-sites?q=MAIN");
        using var badFlag = await owner.GetAtAsync($"{Base}/geofence-sites?is_active=maybe");
        using var show = await owner.GetAtAsync($"{Base}/geofence-sites/{main.Id()}");
        using var missing = await owner.GetAtAsync($"{Base}/geofence-sites/{Guid.NewGuid()}");
        using var memberShow = await member.GetAtAsync($"{Base}/geofence-sites/{main.Id()}");
        using var update = await owner.PutAsJsonAsync($"{Base}/geofence-sites/{main.Id()}", new { radius_meters = 400, is_active = false, address = (string?)null });
        using var clash = await owner.PutAsJsonAsync($"{Base}/geofence-sites/{main.Id()}", new { code = "DEP" });
        using var keep = await owner.PutAsJsonAsync($"{Base}/geofence-sites/{main.Id()}", new { code = "MAIN-1", allowed_wifi_ssids = Array.Empty<string>() });
        using var unknown = await owner.PutAsJsonAsync($"{Base}/geofence-sites/{Guid.NewGuid()}", new { name = "Nobody" });
        using var activeForEmployees = await member.GetAtAsync($"{Base}/sites");
        using var memberCreate = await member.PostAsJsonAsync($"{Base}/geofence-sites", new { name = "x" });

        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        var problems = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "name", "code", "country_code", "latitude", "longitude", "radius_meters" })
        {
            Assert.True(problems.HasError(key), key);
        }

        Assert.Equal(["Corp", "Guest"], Texts(main.GetProperty("allowed_wifi_ssids")));
        Assert.Equal(150, main.GetProperty("radius_meters").GetInt32());
        Assert.False(main.GetProperty("has_kiosk_token").GetBoolean());
        Assert.False(depot.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).HasError("code"));
        Assert.Equal(["Depot", "Main office"], (await all.ReadJsonAsync()).Strings("name"));
        Assert.Equal(["Main office"], (await active.ReadJsonAsync()).Strings("name"));
        Assert.Equal(["Depot"], (await inactive.ReadJsonAsync()).Strings("name"));
        Assert.Equal(["Depot"], (await swiss.ReadJsonAsync()).Strings("name"));
        Assert.Equal(["Main office"], (await search.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
        Assert.Equal("Via Roma 1", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("address").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberShow.StatusCode);
        var changed = (await update.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(400, changed.GetProperty("radius_meters").GetInt32());
        Assert.False(changed.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("address").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        Assert.Equal(0, (await keep.ReadJsonAsync()).GetProperty("data").GetProperty("allowed_wifi_ssids").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(0, (await activeForEmployees.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, memberCreate.StatusCode);
    }

    /// <summary>The clocked hours of the time clock reach the reconciliation of the project hours.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ClockedHours_ReachTheProjectReconciliation()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttHours");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-hours@example.test");
        var clockIn = new ClockEvent { UserId = memberId, EventType = ClockEventTypes.In, OccurredAt = new DateTime(2027, 3, 2, 7, 0, 0, DateTimeKind.Utc) };
        var clockOut = new ClockEvent { UserId = memberId, EventType = ClockEventTypes.Out, OccurredAt = new DateTime(2027, 3, 2, 15, 30, 0, DateTimeKind.Utc) };
        clockIn.AssignTenant(world.Tenant);
        clockOut.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.AddRange(clockIn, clockOut);
            return await db.SaveChangesAsync();
        });

        using var response = await owner.GetAtAsync($"/api/v1/projects/timesheets/reconciliation?from=2027-03-01&to=2027-03-07&employee_id={memberId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var days = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("days");
        var tuesday = days.EnumerateArray().Single(d => string.Equals(d.GetProperty("date").GetString(), "2027-03-02", StringComparison.Ordinal));
        Assert.Equal(8.5m, tuesday.GetProperty("attendance_hours").AsDecimal());
    }

    private static string[] Texts(JsonElement array) => [.. array.EnumerateArray().Select(a => a.GetString()!)];

    private static async Task<string> HireAsync(HttpClient client, Guid userId, string email)
    {
        var hired = await client.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = email, base_annual_salary = 52000, weekly_hours = 40, hire_date = "2026-01-01", user_id = userId });
        return hired.Id();
    }

    private static async Task WaitForSafeSecondAsync()
    {
        // The punches of one minute are the same punch: stay clear of the minute boundary while a test repeats one.
        if (DateTime.UtcNow.Second > 45)
        {
            await Task.Delay(TimeSpan.FromSeconds(61 - DateTime.UtcNow.Second));
        }
    }

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);
}
