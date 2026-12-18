// <copyright file="HumanResourcesWorkingTimeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The employee self-service for leave, training and the clock, and the working time records over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesWorkingTimeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Me = "/api/v1/hr/me";
    private const string Time = "/api/v1/hr/time";
    private const string Events = Time + "/events";
    private const string Employees = "/api/v1/hr/employees";
    private const string LeaveTypes = "/api/v1/hr/leave-types";

    /// <summary>An employee lists the leave types, asks for leave and withdraws it, and reads the own training.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OwnLeave_IsRequested_Listed_AndWithdrawn()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOwnLeave");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var ada = await HireAsync(owner, world.MemberEmail, "ada-leave@example.test", "Ada");
        var bob = (await owner.CreateAsync(Employees, new { first_name = "Bob", last_name = "Verdi", work_email = "bob-leave@example.test", base_annual_salary = 50000, weekly_hours = 40 })).Id();
        var vacation = (await owner.CreateAsync(LeaveTypes, new { code = "VAC", name = "Vacation", category = "vacation", annual_entitlement_hours = 40 })).Id();
        _ = await owner.CreateAsync(LeaveTypes, new { code = "SICK", name = "Sick", category = "sick", annual_entitlement_hours = 0, accrual_frequency = "none", requires_approval = false });
        var others = (await owner.CreateAsync("/api/v1/hr/leave-requests", new { employee_id = bob, leave_type_id = vacation, start_date = "2099-03-01", end_date = "2099-03-01", total_hours = 8 })).Id();

        using var types = await member.GetAtAsync($"{Me}/leave-types");
        var first = await member.CreateAsync($"{Me}/leave-requests", new { leave_type_id = vacation, start_date = "2099-06-01", end_date = "2099-06-02", total_hours = 16, reason = "Trip" });
        using var empty = await member.PostAsJsonAsync($"{Me}/leave-requests", new { });
        using var invalid = await member.PostAsJsonAsync($"{Me}/leave-requests", new { leave_type_id = vacation, start_date = "2099-07-05", end_date = "2099-07-01", total_hours = 0.25 });
        using var overlap = await member.PostAsJsonAsync($"{Me}/leave-requests", new { leave_type_id = vacation, start_date = "2099-06-02", end_date = "2099-06-03", total_hours = 8 });
        using var tooMany = await member.PostAsJsonAsync($"{Me}/leave-requests", new { leave_type_id = vacation, start_date = "2099-08-01", end_date = "2099-08-09", total_hours = 30 });
        using var balances = await member.GetAtAsync($"{Me}/leave-balances?year=2099");
        using var otherYear = await member.GetAtAsync($"{Me}/leave-balances?year=2098");
        using var allYears = await member.GetAtAsync($"{Me}/leave-balances?year=0");
        using var requests = await member.GetAtAsync($"{Me}/leave-requests");

        using var shortReason = await member.PostAsJsonAsync($"{Me}/leave-requests/{first.Id()}/cancel", new { reason = "x" });
        using var foreign = await member.PostAsJsonAsync($"{Me}/leave-requests/{others}/cancel", new { reason = "Not mine" });
        using var missing = await member.PostAsJsonAsync($"{Me}/leave-requests/{Guid.NewGuid()}/cancel", new { reason = "Nothing" });
        using var cancelled = await member.PostAsJsonAsync($"{Me}/leave-requests/{first.Id()}/cancel", new { reason = "Plans changed" });
        using var again = await member.PostAsJsonAsync($"{Me}/leave-requests/{first.Id()}/cancel", new { reason = "Plans changed" });
        using var afterCancel = await member.GetAtAsync($"{Me}/leave-balances");

        using var noTypes = await reader.GetAtAsync($"{Me}/leave-types");
        using var noBalances = await reader.GetAtAsync($"{Me}/leave-balances");
        using var noRequests = await reader.GetAtAsync($"{Me}/leave-requests");
        using var noSubmit = await reader.PostAsJsonAsync($"{Me}/leave-requests", new { leave_type_id = vacation, start_date = "2099-09-01", end_date = "2099-09-01", total_hours = 8 });
        using var noCancel = await reader.PostAsJsonAsync($"{Me}/leave-requests/{first.Id()}/cancel", new { reason = "Nope" });
        using var noTraining = await reader.GetAtAsync($"{Me}/training");

        Assert.Equal(["SICK", "VAC"], (await types.ReadJsonAsync()).Strings("code"));
        Assert.Equal("pending_approval", first.GetProperty("status").GetString());
        Assert.Equal("Ada Rossi", first.GetProperty("employee_name").GetString());
        Assert.Equal(ada, first.GetProperty("employee_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("end_date"));
        Assert.True(errors.HasError("total_hours"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlap.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(16m, (await balances.ReadJsonAsync()).GetProperty("data")[0].GetProperty("pending_hours").AsDecimal());
        Assert.Equal(0, (await otherYear.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await allYears.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal([first.Id()], (await requests.ReadJsonAsync()).Strings("id"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortReason.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(0m, (await afterCancel.ReadJsonAsync()).GetProperty("data")[0].GetProperty("pending_hours").AsDecimal());

        foreach (var response in new[] { noTypes, noBalances, noRequests, noSubmit, noCancel, noTraining })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    /// <summary>The own training lists the enrollments with their course, and the certifications by expiry.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OwnTraining_ListsEnrollmentsAndCertifications()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOwnTraining");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var ada = Guid.Parse(await HireAsync(owner, world.MemberEmail, "ada-training@example.test", "Ada"));
        var course = new TrainingCourse { CourseCode = "SAF-1", Title = "Fire safety", Category = "safety" };
        course.AssignTenant(world.Tenant);
        var older = new TrainingRecord { EmployeeId = ada, CourseId = course.Id, EnrollmentNumber = "ENR-1", Status = "completed", AssignedDate = new DateOnly(2026, 1, 10), CompletedDate = new DateOnly(2026, 2, 1) };
        var newer = new TrainingRecord { EmployeeId = ada, CourseId = Guid.NewGuid(), EnrollmentNumber = "ENR-2", Status = "assigned", AssignedDate = new DateOnly(2026, 6, 10), ScheduledDate = new DateOnly(2026, 7, 1) };
        var late = new Certification { EmployeeId = ada, Code = "FIRE", Name = "Fire warden", ExpiryDate = new DateOnly(2030, 1, 1), IssueDate = new DateOnly(2025, 1, 1) };
        var soon = new Certification { EmployeeId = ada, Code = "AID", Name = "First aid", ExpiryDate = new DateOnly(2027, 1, 1) };
        var open = new Certification { EmployeeId = ada, Code = "DRV", Name = "Forklift" };
        var foreign = new Certification { EmployeeId = Guid.NewGuid(), Code = "OTHER", Name = "Somebody else" };
        newer.AssignTenant(world.Tenant);
        older.AssignTenant(world.Tenant);
        late.AssignTenant(world.Tenant);
        soon.AssignTenant(world.Tenant);
        open.AssignTenant(world.Tenant);
        foreign.AssignTenant(world.Tenant);

        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.AddRange(course, older, newer, late, soon, open, foreign);
            return await db.SaveChangesAsync();
        });

        using var response = await member.GetAtAsync($"{Me}/training");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var records = data.GetProperty("training_records");
        var certifications = data.GetProperty("certifications");

        Assert.Equal(2, records.GetArrayLength());
        Assert.Equal("assigned", records[0].GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, records[0].GetProperty("course_code").ValueKind);
        Assert.Equal("SAF-1", records[1].GetProperty("course_code").GetString());
        Assert.Equal("Fire safety", records[1].GetProperty("course_title").GetString());
        Assert.Equal("2026-02-01", records[1].GetProperty("completed_date").GetString());
        Assert.Equal(["AID", "FIRE", "DRV"], [.. certifications.EnumerateArray().Select(x => x.GetProperty("code").GetString()!)]);
    }

    /// <summary>The clock follows entry, break and exit, keeps a position only with consent, and lists the own events.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OwnClock_FollowsTheSequence_AndKeepsConsentedPositions()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOwnClock");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await HireAsync(owner, world.MemberEmail, "ada-clock@example.test", "Ada");
        var memberId = await UserIdAsync(world.MemberEmail);

        using var settingsBefore = await member.GetAtAsync($"{Me}/clock-settings");
        using var outFirst = await member.PostAsJsonAsync($"{Me}/clock", new { event_type = "Out" });
        using var invalid = await member.PostAsJsonAsync($"{Me}/clock", new { event_type = "Lunch", source = "pigeon", gps_lat = 91, gps_lng = -181, work_location = "moon" });
        using var empty = await member.PostAsJsonAsync($"{Me}/clock", new { });
        var withoutConsent = await member.CreateAsync($"{Me}/clock", new { event_type = "In", gps_lat = 46.0, gps_lng = 8.9, note = "Morning" });
        using var secondIn = await member.PostAsJsonAsync($"{Me}/clock", new { event_type = "In" });
        using var breakEndFirst = await member.PostAsJsonAsync($"{Me}/clock", new { event_type = "BreakEnd" });

        var profile = new TimeProfile { UserId = memberId, GeolocationEnabled = true, PrivacyNoticeAcknowledgedAt = DateTime.UtcNow };
        profile.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(profile);
            return await db.SaveChangesAsync();
        });
        using var settingsAfter = await member.GetAtAsync($"{Me}/clock-settings");
        var breakAtHome = await member.CreateAsync($"{Me}/clock", new { event_type = "BreakStart", source = "mobile", gps_lat = 46.0, gps_lng = 8.9, work_location = "remote", work_location_note = "Kitchen" });
        using var inOnBreak = await member.PostAsJsonAsync($"{Me}/clock", new { event_type = "In" });
        var breakEnd = await member.CreateAsync($"{Me}/clock", new { event_type = "BreakEnd", gps_lat = 46.0, gps_lng = 8.9 });
        var leaving = await member.CreateAsync($"{Me}/clock", new { event_type = "Out" });
        var back = await member.CreateAsync($"{Me}/clock", new { event_type = "In" });

        using var all = await member.GetAtAsync($"{Me}/time/events");
        using var today = await member.GetAtAsync($"{Me}/time/events?from=2020-01-01&to=2020-01-31");
        using var page = await member.GetAtAsync($"{Me}/time/events?per_page=2&page=2");
        using var badFrom = await member.GetAtAsync($"{Me}/time/events?from=yesterday");
        using var ownerEvents = await owner.GetAtAsync($"{Me}/time/events");
        using var readerClock = await reader.PostAsJsonAsync($"{Me}/clock", new { event_type = "In" });
        using var readerSettings = await reader.GetAtAsync($"{Me}/clock-settings");
        using var readerEvents = await reader.GetAtAsync($"{Me}/time/events");

        var before = (await settingsBefore.ReadJsonAsync()).GetProperty("data");
        Assert.False(before.GetProperty("geolocation_enabled").GetBoolean());
        Assert.False(before.GetProperty("privacy_notice_acknowledged").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outFirst.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "event_type", "source", "gps_lat", "gps_lng", "work_location" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.False(withoutConsent.GetProperty("has_gps").GetBoolean());
        Assert.Equal("web", withoutConsent.GetProperty("source").GetString());
        Assert.Equal(memberId.ToString(), withoutConsent.GetProperty("employee_id").GetString());
        Assert.Matches(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:00\+0[12]:00$", withoutConsent.GetProperty("occurred_at").GetString());
        Assert.Equal(memberId.ToString(), withoutConsent.GetProperty("created_by").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, secondIn.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, breakEndFirst.StatusCode);
        var after = (await settingsAfter.ReadJsonAsync()).GetProperty("data");
        Assert.True(after.GetProperty("geolocation_enabled").GetBoolean());
        Assert.True(after.GetProperty("privacy_notice_acknowledged").GetBoolean());
        Assert.False(breakAtHome.GetProperty("has_gps").GetBoolean());
        Assert.Equal("remote", breakAtHome.GetProperty("work_location").GetString());
        Assert.Equal("Kitchen", breakAtHome.GetProperty("work_location_note").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inOnBreak.StatusCode);
        Assert.True(breakEnd.GetProperty("has_gps").GetBoolean());
        Assert.Equal("Out", leaving.GetProperty("event_type").GetString());
        Assert.Equal("In", back.GetProperty("event_type").GetString());

        var listed = await all.ReadJsonAsync();
        Assert.Equal(["In", "BreakStart", "BreakEnd", "Out", "In"], listed.Strings("event_type"));
        Assert.Equal(0, (await today.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await page.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFrom.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ownerEvents.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerClock.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSettings.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerEvents.StatusCode);
    }

    /// <summary>A manager records, corrects and deletes events; nothing is removed and the history chain stays whole.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Events_AreRecorded_Corrected_AndDeleted_WithAChainedHistory()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeEvents");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);

        var entry = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-06-02 08:00", reason = "Forgot to clock", work_location = "office" });
        var exit = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "Out", occurred_at = "2020-06-02T17:30:00+02:00", reason = "Forgot to clock", source = "paper", note = "From the sheet" });
        using var noReason = await owner.PostAsJsonAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-06-03 08:00" });
        using var otherNoReason = await owner.PostAsJsonAsync(Events, new { employee_id = memberId, event_type = "In" });
        using var future = await owner.PostAsJsonAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2999-01-01 08:00", reason = "Plan ahead" });
        using var garbage = await owner.PostAsJsonAsync(Events, new { employee_id = memberId, event_type = "Nap", occurred_at = "soon", reason = "x", source = "pigeon" });
        using var stranger = await owner.PostAsJsonAsync(Events, new { employee_id = Guid.NewGuid(), event_type = "In", occurred_at = "2020-06-03 08:00", reason = "Who is this" });
        using var memberForOther = await member.PostAsJsonAsync(Events, new { employee_id = world.Owner, event_type = "In", reason = "Helping out" });
        using var memberInThePast = await member.PostAsJsonAsync(Events, new { event_type = "In", occurred_at = "2020-06-03 08:00", reason = "Forgot to clock" });
        var ownClock = await member.CreateAsync(Events, new { event_type = "In" });

        using var listed = await owner.GetAtAsync($"{Events}?employee_id={memberId}&from=2020-06-01&to=2020-06-30");
        using var memberList = await member.GetAtAsync($"{Events}?from=2020-06-01&to=2020-06-02");
        using var memberOthers = await member.GetAtAsync($"{Events}?employee_id={world.Owner}");
        using var badId = await owner.GetAtAsync($"{Events}?employee_id=nonsense");
        using var reversed = await owner.GetAtAsync($"{Events}?from=2020-06-30&to=2020-06-01");
        using var badFlag = await owner.GetAtAsync($"{Events}?include_deleted=maybe");

        using var moved = await owner.PatchAsJsonAsync($"{Events}/{entry.Id()}", new { occurred_at = "2020-06-02 08:15", note = "Late bus", work_location = "remote", work_location_note = "Home", reason = "Wrong time" });
        var replacement = (await ReadAsync(moved)).GetProperty("data").Clone();
        using var movedAgain = await owner.PatchAsJsonAsync($"{Events}/{entry.Id()}", new { note = "Again", reason = "Wrong event" });
        using var noPatchReason = await owner.PatchAsJsonAsync($"{Events}/{exit.Id()}", new { note = "Fine" });
        using var emptyKind = await owner.PatchAsJsonAsync($"{Events}/{exit.Id()}", new { event_type = (string?)null, reason = "Wrong event" });
        using var futurePatch = await owner.PatchAsJsonAsync($"{Events}/{exit.Id()}", new { occurred_at = "2999-01-01 08:00", reason = "Wrong event" });
        using var memberPatch = await member.PatchAsJsonAsync($"{Events}/{exit.Id()}", new { note = "Mine", reason = "Wrong event" });
        using var missingPatch = await owner.PatchAsJsonAsync($"{Events}/{Guid.NewGuid()}", new { note = "None", reason = "Wrong event" });
        using var kindPatch = await owner.PatchAsJsonAsync($"{Events}/{exit.Id()}", new { event_type = "BreakStart", reason = "Wrong event" });

        using var withVoided = await owner.GetAtAsync($"{Events}?employee_id={memberId}&from=2020-06-01&to=2020-06-30&include_deleted=true");
        using var withoutVoided = await owner.GetAtAsync($"{Events}?employee_id={memberId}&from=2020-06-01&to=2020-06-30");

        using var memberDelete = await DeleteWithAsync(member, $"{Events}/{exit.Id()}", new { reason = "Entered twice" });
        using var noDeleteReason = await owner.DeleteAtAsync($"{Events}/{exit.Id()}");
        using var deleted = await DeleteWithAsync(owner, $"{Events}/{replacement.Id()}", new { reason = "Entered twice" });
        using var deletedAgain = await DeleteWithAsync(owner, $"{Events}/{replacement.Id()}", new { reason = "Entered twice" });
        using var deleteMissing = await DeleteWithAsync(owner, $"{Events}/{Guid.NewGuid()}", new { reason = "Entered twice" });

        Assert.Equal("2020-06-02T08:00:00+02:00", entry.GetProperty("occurred_at").GetString());
        Assert.Equal("manual", entry.GetProperty("source").GetString());
        Assert.Equal("office", entry.GetProperty("work_location").GetString());
        Assert.Equal(world.Owner.ToString(), entry.GetProperty("created_by").GetString());
        Assert.Equal("2020-06-02T17:30:00+02:00", exit.GetProperty("occurred_at").GetString());
        Assert.Equal("paper", exit.GetProperty("source").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherNoReason.StatusCode);
        Assert.True((await future.ReadJsonAsync()).HasError("occurred_at"));
        var errors = await garbage.ReadJsonAsync();
        foreach (var key in new[] { "event_type", "occurred_at", "source" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberForOther.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberInThePast.StatusCode);
        Assert.Equal("web", ownClock.GetProperty("source").GetString());

        Assert.Equal(["In", "Out"], (await listed.ReadJsonAsync()).Strings("event_type"));
        Assert.Equal(2, (await memberList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, memberOthers.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);

        Assert.NotEqual(entry.Id(), replacement.Id());
        Assert.Equal(entry.Id(), replacement.GetProperty("amended_from_id").GetString());
        Assert.Equal("2020-06-02T08:15:00+02:00", replacement.GetProperty("occurred_at").GetString());
        Assert.Equal("Late bus", replacement.GetProperty("note").GetString());
        Assert.Equal("remote", replacement.GetProperty("work_location").GetString());
        Assert.Equal("Home", replacement.GetProperty("work_location_note").GetString());
        Assert.Equal("In", replacement.GetProperty("event_type").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, movedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noPatchReason.StatusCode);
        Assert.True((await emptyKind.ReadJsonAsync()).HasError("event_type"));
        Assert.True((await futurePatch.ReadJsonAsync()).HasError("occurred_at"));
        Assert.Equal(HttpStatusCode.Forbidden, memberPatch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPatch.StatusCode);
        var retyped = (await kindPatch.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("BreakStart", retyped.GetProperty("event_type").GetString());
        Assert.Equal("From the sheet", retyped.GetProperty("note").GetString());

        var voided = (await withVoided.ReadJsonAsync()).GetProperty("data").EnumerateArray().Where(x => x.GetProperty("deleted_at").ValueKind == JsonValueKind.String).ToArray();
        Assert.Equal(2, voided.Length);
        Assert.All(voided, x => Assert.Equal("amended", x.GetProperty("deletion_reason").GetString()));
        Assert.Equal(world.Owner.ToString(), voided[0].GetProperty("deleted_by").GetString());
        Assert.Equal(2, (await withoutVoided.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        Assert.Equal(HttpStatusCode.Forbidden, memberDelete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDeleteReason.StatusCode);
        var gone = (await deleted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Entered twice", gone.GetProperty("deletion_reason").GetString());
        Assert.Equal(JsonValueKind.String, gone.GetProperty("deleted_at").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteMissing.StatusCode);

        var history = await factory.InGlobalScopeAsync(db => db.Set<TimeAuditRecord>().IgnoreQueryFilters().Where(x => x.TenantId == world.Tenant).OrderBy(x => x.OccurredAt).ThenBy(x => x.Id).ToListAsync());
        Assert.Equal(["Created", "Created", "Created", "Amended", "Amended", "Deleted"], history.Select(x => x.Action));
        Assert.Null(history[0].PrevHash);
        for (var index = 1; index < history.Count; index++)
        {
            Assert.Equal(history[index - 1].RecordHash, history[index].PrevHash);
            Assert.Equal(64, history[index].RecordHash!.Length);
        }

        Assert.Contains("\"event_type\":\"In\"", history[0].AfterValues, StringComparison.Ordinal);
        Assert.Null(history[0].BeforeValues);
        Assert.Equal("Forgot to clock", history[0].Reason);
    }

    /// <summary>A closed month accepts no record: events and days are refused with a conflict.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ClosedMonths_RefuseNewAndChangedRecords()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeClosed");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var open = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-03-02 08:00", reason = "Forgot to clock" });
        var moving = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-04-02 08:00", reason = "Forgot to clock" });
        var closing = new TimePeriodClosing { Year = 2020, Month = 3, ClosedAt = DateTime.UtcNow };
        closing.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(closing);
            return await db.SaveChangesAsync();
        });

        using var record = await owner.PostAsJsonAsync(Events, new { employee_id = memberId, event_type = "Out", occurred_at = "2020-03-02 17:00", reason = "Forgot to clock" });
        using var correct = await owner.PatchAsJsonAsync($"{Events}/{open.Id()}", new { note = "Late", reason = "Wrong note" });
        using var moveInto = await owner.PatchAsJsonAsync($"{Events}/{moving.Id()}", new { occurred_at = "2020-03-05 08:00", reason = "Wrong month" });
        using var delete = await DeleteWithAsync(owner, $"{Events}/{open.Id()}", new { reason = "Entered twice" });
        using var day = await owner.PutAsJsonAsync($"{Time}/daily-records", new { employee_id = memberId, date = "2020-03-03", worked_minutes = 480 });
        using var nextMonth = await owner.PostAsJsonAsync(Events, new { employee_id = memberId, event_type = "Out", occurred_at = "2020-04-02 17:00", reason = "Forgot to clock" });

        Assert.Equal(HttpStatusCode.Conflict, record.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, correct.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, moveInto.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, day.StatusCode);
        Assert.Equal(HttpStatusCode.Created, nextMonth.StatusCode);
    }

    /// <summary>A day is recorded once, corrected only with a reason, and only by its employee or a manager.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DailyRecords_AreCreated_AndCorrectedWithAReason()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeDays");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var path = $"{Time}/daily-records";

        using var created = await member.PutAsJsonAsync(path, new { date = "2020-06-02", worked_minutes = 480, start_time = "2020-06-02 08:00", end_time = "2020-06-02 16:30", note = "Office" });
        using var withoutReason = await member.PutAsJsonAsync(path, new { date = "2020-06-02", worked_minutes = 470 });
        using var corrected = await member.PutAsJsonAsync(path, new { date = "2020-06-02", worked_minutes = 450, work_location = "remote", work_location_note = "Home", reason = "Left earlier" });
        using var kept = await member.PutAsJsonAsync(path, new { date = "2020-06-02", worked_minutes = 460, reason = "Added a bit" });
        using var byManager = await owner.PutAsJsonAsync(path, new { employee_id = memberId, date = "2020-06-03", worked_minutes = 400 });
        using var memberForOwner = await member.PutAsJsonAsync(path, new { employee_id = world.Owner, date = "2020-06-03", worked_minutes = 400 });
        using var stranger = await owner.PutAsJsonAsync(path, new { employee_id = Guid.NewGuid(), date = "2020-06-03", worked_minutes = 400 });
        using var empty = await member.PutAsJsonAsync(path, new { });
        using var invalid = await member.PutAsJsonAsync(path, new { date = "2999-01-01", worked_minutes = 2000, start_time = "2020-06-04 17:00", end_time = "2020-06-04 08:00", work_location = "moon", reason = "x" });
        using var futureDay = await member.PutAsJsonAsync(path, new { date = "2999-01-01", worked_minutes = 480 });

        var first = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal("2020-06-02", first.GetProperty("work_date").GetString());
        Assert.Equal(480, first.GetProperty("worked_minutes").GetInt32());
        Assert.Equal("2020-06-02T08:00:00+02:00", first.GetProperty("start_time").GetString());
        Assert.Equal("2020-06-02T16:30:00+02:00", first.GetProperty("end_time").GetString());
        Assert.Equal(memberId.ToString(), first.GetProperty("employee_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutReason.StatusCode);
        var second = (await corrected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(first.Id(), second.Id());
        Assert.Equal(450, second.GetProperty("worked_minutes").GetInt32());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("start_time").ValueKind);
        Assert.Equal("remote", second.GetProperty("work_location").GetString());
        Assert.Equal("remote", (await kept.ReadJsonAsync()).GetProperty("data").GetProperty("work_location").GetString());
        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberForOwner.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "date", "worked_minutes", "end_time", "work_location", "reason" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, futureDay.StatusCode);
    }

    /// <summary>The holidays of a canton are corrected by the rows of the company and the shared ones.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Holidays_FollowTheCanton_AndTheStoredRows()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeHolidays");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var shared = new TimeHoliday { HolidayDate = new DateOnly(2027, 12, 24), Name = "Christmas Eve", DayFraction = 0.5m };
        var company = new TimeHoliday { HolidayDate = new DateOnly(2027, 8, 1), Name = "Company day", Canton = "TI" };
        var otherCanton = new TimeHoliday { HolidayDate = new DateOnly(2027, 8, 2), Name = "Not for Ticino", Canton = "ZH" };
        var otherYear = new TimeHoliday { HolidayDate = new DateOnly(2028, 1, 3), Name = "Next year" };
        company.AssignTenant(world.Tenant);
        shared.AssignTenant(tenantId: null);
        otherCanton.AssignTenant(tenantId: null);
        otherYear.AssignTenant(tenantId: null);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.AddRange(shared, company, otherCanton, otherYear);
            return await db.SaveChangesAsync();
        });

        using var ticino = await member.GetAtAsync($"{Time}/holidays?canton=ti&year=2027");
        using var zurich = await member.GetAtAsync($"{Time}/holidays?canton=ZH&year=2027");
        using var fallback = await member.GetAtAsync($"{Time}/holidays?year=2027");
        using var thisYear = await member.GetAtAsync($"{Time}/holidays");

        var profile = new TimeProfile { UserId = memberId, Canton = "ZH" };
        profile.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(profile);
            return await db.SaveChangesAsync();
        });
        using var profiled = await member.GetAtAsync($"{Time}/holidays?year=2027");
        using var badCanton = await member.GetAtAsync($"{Time}/holidays?canton=XX");
        using var badYear = await member.GetAtAsync($"{Time}/holidays?year=1800");
        using var textYear = await member.GetAtAsync($"{Time}/holidays?year=abc");

        var ticinoDays = (await ticino.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(x => x.GetProperty("date").GetString()!, x => x);
        Assert.Equal("Company day", ticinoDays["2027-08-01"].GetProperty("name").GetString());
        Assert.Equal("SS. Pietro e Paolo", ticinoDays["2027-06-29"].GetProperty("name").GetString());
        Assert.Equal(0.5m, ticinoDays["2027-12-24"].GetProperty("day_fraction").AsDecimal());
        Assert.Equal(1m, ticinoDays["2027-06-29"].GetProperty("day_fraction").AsDecimal());
        Assert.False(ticinoDays.ContainsKey("2027-08-02"));
        Assert.False(ticinoDays.ContainsKey("2028-01-03"));
        Assert.Equal(ticinoDays.Keys.Order(StringComparer.Ordinal), ticinoDays.Keys);

        var zurichDays = (await zurich.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(x => x.GetProperty("date").GetString()!, x => x.GetProperty("name").GetString());
        Assert.Equal("Not for Ticino", zurichDays["2027-08-02"]);
        Assert.Equal("Festa nazionale", zurichDays["2027-08-01"]);
        Assert.False(zurichDays.ContainsKey("2027-06-29"));
        Assert.Contains("2027-06-29", await DatesAsync(fallback));
        Assert.Equal(HttpStatusCode.OK, thisYear.StatusCode);
        Assert.DoesNotContain("2027-06-29", await DatesAsync(profiled));
        Assert.True((await badCanton.ReadJsonAsync()).HasError("canton"));
        Assert.True((await badYear.ReadJsonAsync()).HasError("year"));
        Assert.True((await textYear.ReadJsonAsync()).HasError("year"));
    }

    private static async Task<string[]> DatesAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).Strings("date");

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.ReadJsonAsync();
    }

    private static async Task<HttpResponseMessage> DeleteWithAsync(HttpClient client, string path, object body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, path) { Content = JsonContent.Create(body) };
        return await client.SendAsync(request);
    }

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);

    private async Task<string> HireAsync(HttpClient client, string userEmail, string email, string firstName)
    {
        var userId = await UserIdAsync(userEmail);
        var hired = await client.CreateAsync(Employees, new { first_name = firstName, last_name = "Rossi", work_email = email, base_annual_salary = 52000, weekly_hours = 40, hire_date = "2026-01-01", user_id = userId });
        return hired.Id();
    }
}
