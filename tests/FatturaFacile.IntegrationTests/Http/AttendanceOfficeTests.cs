// <copyright file="AttendanceOfficeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The kiosk tokens, the profiles, the presence, the approvals, the audit log, the exports and the terminals of the attendance over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AttendanceOfficeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/attendance";
    private const string Employees = "/api/v1/hr/employees";
    private const string TokenHeader = "X-Terminal-Token";
    private static readonly object Probe = new { events = new[] { new { badge_identifier = "B", event_type = "clock_in", occurred_at = "2026-03-03T07:00:00Z" } } };

    /// <summary>The kiosk token is issued, rotated and revoked, and the site can be deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task KioskTokens_AreIssuedRotatedRevoked_AndTheSiteCanBeDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttToken");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var site = await owner.CreateAsync($"{Base}/geofence-sites", new { name = "Gate", code = "GATE-1", country_code = "CH", latitude = 47.0, longitude = 8.0 });
        var id = site.Id();

        using var byMember = await member.PostAsync(new Uri($"{Base}/geofence-sites/{id}/kiosk-token", UriKind.Relative), content: null);
        using var missing = await owner.PostAsync(new Uri($"{Base}/geofence-sites/{Guid.NewGuid()}/kiosk-token", UriKind.Relative), content: null);
        using var first = await owner.PostAsync(new Uri($"{Base}/geofence-sites/{id}/kiosk-token", UriKind.Relative), content: null);
        using var second = await owner.PostAsync(new Uri($"{Base}/geofence-sites/{id}/kiosk-token", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.StartsWith(id + ".", firstData.GetProperty("kiosk_token").GetString(), StringComparison.Ordinal);
        Assert.NotEqual(firstData.GetProperty("kiosk_token").GetString(), secondData.GetProperty("kiosk_token").GetString());
        Assert.True(secondData.GetProperty("site").GetProperty("has_kiosk_token").GetBoolean());

        using var revoke = await owner.DeleteAtAsync($"{Base}/geofence-sites/{id}/kiosk-token");
        using var revokeAgain = await owner.DeleteAtAsync($"{Base}/geofence-sites/{id}/kiosk-token");
        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        Assert.False((await revoke.ReadJsonAsync()).GetProperty("data").GetProperty("has_kiosk_token").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, revokeAgain.StatusCode);

        using var revoked = await TerminalAsync(firstData.GetProperty("kiosk_token").GetString(), new { events = new[] { new { badge_identifier = "B", event_type = "clock_in", occurred_at = "2026-03-03T07:00:00Z" } } });
        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);

        using var deleteByMember = await member.DeleteAtAsync($"{Base}/geofence-sites/{id}");
        using var delete = await owner.DeleteAtAsync($"{Base}/geofence-sites/{id}");
        using var deleteAgain = await owner.DeleteAtAsync($"{Base}/geofence-sites/{id}");
        Assert.Equal(HttpStatusCode.Forbidden, deleteByMember.StatusCode);
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteAgain.StatusCode);
    }

    /// <summary>The profile is saved, shown and listed, and its rules are checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profiles_AreSavedShownAndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttProfile");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-profile@example.test");

        using var show = await owner.GetAtAsync($"{Base}/profiles/{memberId}");
        using var own = await member.GetAtAsync($"{Base}/profiles/{memberId}");
        using var foreign = await member.GetAtAsync($"{Base}/profiles/{Guid.NewGuid()}");
        using var unknown = await owner.GetAtAsync($"{Base}/profiles/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        // The profiles belong to the office: a member reads neither their own nor another one
        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        using var invalid = await owner.PutAtAsync($"{Base}/profiles/{memberId}", new { jurisdiction = "DE", tracking_mode = "maybe", badge_identifier = new string('b', 100), weekly_contractual_minutes = 1 });
        using var byMember = await member.PutAtAsync($"{Base}/profiles/{memberId}", new { jurisdiction = "CH" });
        using var waiver = await owner.PutAtAsync($"{Base}/profiles/{memberId}", new { jurisdiction = "CH", tracking_mode = "exempt_waiver", individual_waiver_signed = false });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, waiver.StatusCode);

        using var saved = await owner.PutAtAsync($"{Base}/profiles/{memberId}", new { country_regime = "CH", tracking_mode = "standard_detailed", contractual_weekly_minutes = 2400, badge_identifier = "BADGE-PROFILE-1", gps_consent_accepted_at = "2026-03-01T08:00:00Z" });
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("CH", data.GetProperty("jurisdiction").GetString());
        Assert.Equal(2400, data.GetProperty("weekly_contractual_minutes").GetInt32());

        using var italy = await owner.PutAtAsync($"{Base}/profiles/{memberId}", new { jurisdiction = "IT", tracking_mode = "standard_detailed" });
        Assert.Equal(HttpStatusCode.OK, italy.StatusCode);

        using var list = await owner.GetAtAsync($"{Base}/profiles?per_page=10");
        using var filtered = await owner.GetAtAsync($"{Base}/profiles?jurisdiction=IT&search=ada");
        using var listByMember = await member.GetAtAsync($"{Base}/profiles");
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, filtered.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listByMember.StatusCode);
    }

    /// <summary>The terminals authenticate with the token of the site and record the swipes of the employee.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Terminals_RecordSwipes_AndFeedPresenceApprovalsAuditAndExports()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttTerminal");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-terminal@example.test");
        using var profile = await owner.PutAtAsync($"{Base}/profiles/{memberId}", new { jurisdiction = "CH", tracking_mode = "standard_detailed", badge_identifier = "BADGE-TERM-1" });
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        var site = await owner.CreateAsync($"{Base}/geofence-sites", new { name = "Dock", code = "DOCK-1", country_code = "CH", latitude = 47.0, longitude = 8.0 });
        using var issued = await owner.PostAsync(new Uri($"{Base}/geofence-sites/{site.Id()}/kiosk-token", UriKind.Relative), content: null);
        var token = (await issued.ReadJsonAsync()).GetProperty("data").GetProperty("kiosk_token").GetString();

        using var anonymous = await TerminalAsync(null, Probe);
        using var wrong = await TerminalAsync(site.Id() + ".wrong", Probe);
        using var malformed = await TerminalAsync("garbage", Probe);
        using var invalid = await TerminalAsync(token, new { });
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        var events = new object[]
        {
            new { external_id = "e1", badge_identifier = "BADGE-TERM-1", event_type = "clock_in", occurred_at = "2026-03-03T07:00:00Z" },
            new { external_id = "e1-again", badge_identifier = "BADGE-TERM-1", event_type = "clock_in", occurred_at = "2026-03-03T07:00:00Z" },
            new { external_id = "e2", badge_identifier = "BADGE-TERM-1", event_type = "break_end", occurred_at = "2026-03-03T08:00:00Z" },
            new { external_id = "e3", badge_identifier = "NOBODY", event_type = "clock_in", occurred_at = "2026-03-03T08:30:00Z" },
            new { external_id = "e4", badge_identifier = "BADGE-TERM-1", event_type = "clock_out", occurred_at = "2026-03-03T16:00:00Z" },
        };
        using var batch = await TerminalAsync(token, new { events });
        Assert.Equal(HttpStatusCode.OK, batch.StatusCode);
        var body = await batch.ReadJsonAsync();
        var results = body.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("status").GetString()).ToArray();
        Assert.Contains("accepted", results);
        Assert.Contains("rejected", results);
        Assert.Equal(5, results.Length);
        Assert.True(body.GetProperty("meta").GetProperty("rejected").GetInt32() >= 2);

        using var kioskUnknown = await TerminalAsync(token, new { badge_identifier = "NOBODY" }, "kiosk/clock");
        using var kioskInvalid = await TerminalAsync(token, new { }, "kiosk/clock");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kioskUnknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kioskInvalid.StatusCode);
        using var kiosk = await TerminalAsync(token, new { badge_identifier = "BADGE-TERM-1" }, "kiosk/clock");
        Assert.Equal(HttpStatusCode.OK, kiosk.StatusCode);

        using var presence = await owner.GetAtAsync($"{Base}/presence");
        using var presenceFiltered = await owner.GetAtAsync($"{Base}/presence?state=working");
        using var presenceBad = await owner.GetAtAsync($"{Base}/presence?state=nope");
        using var presenceByMember = await member.GetAtAsync($"{Base}/presence");
        Assert.Equal(HttpStatusCode.OK, presence.StatusCode);
        Assert.Equal(HttpStatusCode.OK, presenceFiltered.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, presenceBad.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, presenceByMember.StatusCode);

        using var approvals = await owner.GetAtAsync($"{Base}/approvals?year=2026&month=3");
        using var approvalsBad = await owner.GetAtAsync($"{Base}/approvals?year=abc&month=13");
        using var approvalsByMember = await member.GetAtAsync($"{Base}/approvals");
        Assert.Equal(HttpStatusCode.OK, approvals.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, approvalsBad.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, approvalsByMember.StatusCode);

        using var audit = await owner.GetAtAsync($"{Base}/audit-logs?employee_id={memberId}");
        using var auditOwn = await member.GetAtAsync($"{Base}/audit-logs");
        using var auditBad = await owner.GetAtAsync($"{Base}/audit-logs?action=nope&from=x&to=y");
        Assert.Equal(HttpStatusCode.OK, audit.StatusCode);
        Assert.NotEqual(0, (await audit.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, auditOwn.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, auditBad.StatusCode);

        foreach (var format in new[] { "csv", "xlsx", "pdf", "json" })
        {
            using var auditExport = await owner.GetAtAsync($"{Base}/audit-export?format={format}&jurisdiction=CH&from=2026-03-01&to=2026-03-31");
            using var seco = await owner.GetAtAsync($"{Base}/exports/seco?format={format}&from=2026-03-01&to=2026-03-31&employee_id={memberId}");
            using var lul = await owner.GetAtAsync($"{Base}/exports/lul?format={format}&month=2026-03");
            Assert.Equal(HttpStatusCode.OK, auditExport.StatusCode);
            Assert.Equal(HttpStatusCode.OK, seco.StatusCode);
            Assert.Equal(HttpStatusCode.OK, lul.StatusCode);
            Assert.NotEmpty(await auditExport.Content.ReadAsByteArrayAsync());
        }

        using var exportBad = await owner.GetAtAsync($"{Base}/audit-export?format=docx&jurisdiction=CH&from=2026-03-31&to=2026-03-01");
        using var exportLong = await owner.GetAtAsync($"{Base}/audit-export?jurisdiction=CH&from=2020-01-01&to=2026-03-01");
        using var exportByMember = await member.GetAtAsync($"{Base}/exports/seco?from=2026-03-01&to=2026-03-31");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exportBad.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exportLong.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, exportByMember.StatusCode);
    }

    private static async Task<string> HireAsync(HttpClient client, Guid userId, string email)
    {
        var hired = await client.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = email, base_annual_salary = 52000, weekly_hours = 40, hire_date = "2026-01-01", user_id = userId });
        return hired.Id();
    }

    private async Task<HttpResponseMessage> TerminalAsync(string? token, object body, string path = "terminals/events")
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"{Base}/{path}", UriKind.Relative)) { Content = JsonContent.Create(body) };
        if (token is not null)
        {
            request.Headers.Add(TokenHeader, token);
        }

        return await client.SendAsync(request);
    }

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);
}
