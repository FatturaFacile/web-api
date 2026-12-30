// <copyright file="ChildcareDailyLifeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Attendance, notes, meals, staff hours and activities of childcare.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ChildcareDailyLifeTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Root = "/api/v1/childcare";

    /// <summary>A day is checked in and out once, to an authorised person, and every correction is kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Attendance_CheckInOutAbsenceRegisterAndCorrections()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareDayA");
        var other = await factory.SeedInvoicingWorldAsync("CareDayB");
        var (_, educatorEmail) = await factory.AddMemberAsync(world.Tenant, "CareDayEducator", "educator");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var educator = await factory.CreateBearerClientAsync(educatorEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var childId = await AddChildAsync(client, world.Tenant, "Mia");
        var parent = await AddPersonAsync(client, childId, "Anna Rossi", canPickUp: true);
        var visitor = await AddPersonAsync(client, childId, "Bob Neri", canPickUp: false);

        using var unknown = await educator.PostJsonAsync($"{Root}/attendances/check-in", new { child_id = Guid.NewGuid() });
        using var feverOutOfRange = await educator.PostJsonAsync($"{Root}/attendances/check-in", new { child_id = childId, temperature = 45 });
        using var beforeEnrolment = await educator.PostJsonAsync($"{Root}/attendances/check-in", new { child_id = childId, at = "2025-12-01T08:00:00Z" });
        using var early = await educator.PostJsonAsync($"{Root}/attendances/check-out", new { child_id = childId, at = "2026-03-02T16:00:00Z", picked_up_by = parent });
        using var arrived = await educator.PostJsonAsync($"{Root}/attendances/check-in", new { child_id = childId, at = "2026-03-02T08:00:00Z", temperature = 36.5 });
        var attendance = (await arrived.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        var id = attendance.Id();
        using var twice = await educator.PostJsonAsync($"{Root}/attendances/check-in", new { child_id = childId, at = "2026-03-02T09:00:00Z" });
        using var notAllowed = await educator.PostJsonAsync($"{Root}/attendances/check-out", new { child_id = childId, at = "2026-03-02T16:00:00Z", picked_up_by = visitor });
        using var tooEarly = await educator.PostJsonAsync($"{Root}/attendances/check-out", new { child_id = childId, at = "2026-03-02T07:00:00Z", picked_up_by = parent });
        using var left = await educator.PostJsonAsync($"{Root}/attendances/check-out", new { child_id = childId, at = "2026-03-02T16:00:00Z", picked_up_by = parent });
        using var leftTwice = await educator.PostJsonAsync($"{Root}/attendances/check-out", new { child_id = childId, at = "2026-03-02T17:00:00Z", picked_up_by = parent });
        using var absentPresent = await educator.PostJsonAsync($"{Root}/attendances/absence", new { child_id = childId, date = "2026-03-02", reason = "sick" });
        using var absent = await educator.PostJsonAsync($"{Root}/attendances/absence", new { child_id = childId, date = "2026-03-03", reason = "sick" });

        Assert.Equal(36.5m, attendance.GetProperty("temperature").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, feverOutOfRange.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, beforeEnrolment.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAllowed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, left.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, leftTwice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, absentPresent.StatusCode);
        Assert.Equal(HttpStatusCode.OK, absent.StatusCode);

        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ChildcareAttendances.IgnoreQueryFilters().SingleAsync(a => a.Id == Guid.Parse(id)));
        Assert.DoesNotContain("36.5", stored.TemperatureProtected, StringComparison.Ordinal);

        using var register = await educator.GetAtAsync($"{Root}/attendances/register?month=2026-03");
        var row = (await register.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("children")[0];
        Assert.Equal(1, row.GetProperty("present_days").GetInt32());
        Assert.Equal("08:00", row.GetProperty("days").GetProperty("2026-03-02").GetProperty("check_in_at").GetString());
        using var badMonth = await educator.GetAtAsync($"{Root}/attendances/register?month=2026-13");
        using var badGroup = await educator.GetAtAsync($"{Root}/attendances/register?month=2026-03&group_id={Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badGroup.StatusCode);

        using var educatorCorrects = await educator.PutJsonAsync($"{Root}/attendances/{id}", new { reason = "Wrong time", temperature = 37 });
        using var noReason = await client.PutJsonAsync($"{Root}/attendances/{id}", new { temperature = 37 });
        using var reversed = await client.PutJsonAsync($"{Root}/attendances/{id}", new { reason = "Wrong time", check_out_at = "2026-03-02T07:00:00Z" });
        using var foreign = await stranger.PutJsonAsync($"{Root}/attendances/{id}", new { reason = "Wrong time" });
        using var corrected = await client.PutJsonAsync($"{Root}/attendances/{id}", new { reason = "Wrong time", temperature = 37, check_out_at = "2026-03-02T17:00:00Z" });
        Assert.Equal(HttpStatusCode.Forbidden, educatorCorrects.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(37m, (await corrected.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("temperature").GetDecimal());

        using var history = await client.GetAtAsync($"{Root}/attendances/{id}/corrections");
        using var foreignHistory = await stranger.GetAtAsync($"{Root}/attendances/{id}/corrections");
        var changes = (await history.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, changes.Count);
        Assert.Contains(changes, c => string.Equals(c.GetProperty("field").GetString(), "temperature", StringComparison.Ordinal)
            && string.Equals(c.GetProperty("old_value").GetString(), "36.5", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.NotFound, foreignHistory.StatusCode);
    }

    /// <summary>Notes reach the family report only when visible; meals count the children expected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task NotesDailyReportAndMeals()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareNotes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var childId = await AddChildAsync(client, world.Tenant, "Mia", allergies: "Nuts");
        using var plan = await client.PostJsonAsync($"{Root}/children/{childId}/weekly-plans", new { valid_from = "2026-01-01", days = new { mon = new { from = "08:00", to = "17:00", meals = new[] { "lunch" } } } });
        Assert.Equal(HttpStatusCode.Created, plan.StatusCode);

        using var shown = await client.PostJsonAsync($"{Root}/notes", new { child_id = childId, date = "2026-03-02", category = "meal", body = "Ate well", visible_to_family = true });
        using var hidden = await client.PostJsonAsync($"{Root}/notes", new { child_id = childId, date = "2026-03-02", category = "general", body = "Internal" });
        using var invalid = await client.PostJsonAsync($"{Root}/notes", new { child_id = childId, date = "2026-03-02", category = "gossip", body = "x" });
        Assert.Equal("Ate well", (await shown.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("body").GetString());
        Assert.Equal(HttpStatusCode.Created, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        using var list = await client.GetAtAsync($"{Root}/notes?child_id={childId}&date=2026-03-02");
        var notes = (await list.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(2, notes.GetArrayLength());
        Assert.StartsWith("Mia", notes[0].GetProperty("child_name").GetString(), StringComparison.Ordinal);
        using var unknown = await client.GetAtAsync($"{Root}/notes?child_id={Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);

        using var report = await client.GetAtAsync($"{Root}/children/{childId}/daily-report?date=2026-03-02");
        var data = (await report.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, data.GetProperty("status").ValueKind);
        Assert.Equal("lunch", data.GetProperty("meals")[0].GetString());
        Assert.Equal(1, data.GetProperty("notes").GetArrayLength());
        using var missing = await client.GetAtAsync($"{Root}/children/{Guid.NewGuid()}/daily-report");
        using var badDate = await client.GetAtAsync($"{Root}/children/{childId}/daily-report?date=tomorrow");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);

        using var meals = await client.GetAtAsync($"{Root}/meals?date=2026-03-02");
        var counts = (await meals.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(1, counts.GetProperty("meals").GetProperty("lunch").GetInt32());
        Assert.Equal("Nuts", counts.GetProperty("dietary_requirements")[0].GetProperty("allergies").GetString());
        using var absence = await client.PostJsonAsync($"{Root}/attendances/absence", new { child_id = childId, date = "2026-03-02", reason = "holiday" });
        using var afterAbsence = await client.GetAtAsync($"{Root}/meals?date=2026-03-02");
        using var noDate = await client.GetAtAsync($"{Root}/meals");
        Assert.Equal(0, (await afterAbsence.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("meals").GetProperty("lunch").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDate.StatusCode);
    }

    /// <summary>Educators record their own hours; activities respect their capacity.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task StaffHoursAndActivities()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareStaff");
        var (educatorId, educatorEmail) = await factory.AddMemberAsync(world.Tenant, "CareStaffEducator", "educator");
        var (colleagueId, _) = await factory.AddMemberAsync(world.Tenant, "CareStaffColleague", "educator");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var educator = await factory.CreateBearerClientAsync(educatorEmail);

        using var own = await educator.PostJsonAsync($"{Root}/staff-shifts", new { user_id = educatorId, date = "2026-03-02", starts_at = "08:00", ends_at = "12:30", break_minutes = 30 });
        using var others = await educator.PostJsonAsync($"{Root}/staff-shifts", new { user_id = colleagueId, date = "2026-03-02", starts_at = "08:00", ends_at = "12:00" });
        using var reversed = await client.PostJsonAsync($"{Root}/staff-shifts", new { user_id = colleagueId, date = "2026-03-02", starts_at = "12:00", ends_at = "08:00" });
        using var outsider = await client.PostJsonAsync($"{Root}/staff-shifts", new { user_id = Guid.NewGuid(), date = "2026-03-02", starts_at = "08:00", ends_at = "12:00" });
        using var educatorHours = await educator.GetAtAsync($"{Root}/staff-hours?month=2026-03");
        using var hours = await client.GetAtAsync($"{Root}/staff-hours?month=2026-03");
        Assert.Equal("08:00", (await own.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("starts_at").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, others.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outsider.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, educatorHours.StatusCode);
        Assert.Equal(240, (await hours.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data")[0].GetProperty("minutes").GetInt32());

        var first = await AddChildAsync(client, world.Tenant, "Leo");
        var second = await AddChildAsync(client, world.Tenant, "Ada");
        var body = new { name = "Swimming", weekday = 3, starts_at = "14:00", ends_at = "15:00", capacity = 1, monthly_fee = 40.5 };
        using var educatorCreates = await educator.PostJsonAsync($"{Root}/activities", body);
        using var created = await client.PostJsonAsync($"{Root}/activities", body);
        var activityId = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var enrolled = await client.PostJsonAsync($"{Root}/activities/{activityId}/enrolments", new { child_id = first, valid_from = "2026-01-01" });
        using var full = await client.PostJsonAsync($"{Root}/activities/{activityId}/enrolments", new { child_id = second, valid_from = "2026-02-01" });
        using var missing = await client.PostJsonAsync($"{Root}/activities/{Guid.NewGuid()}/enrolments", new { child_id = second, valid_from = "2026-02-01" });
        using var listed = await educator.GetAtAsync($"{Root}/activities");
        Assert.Equal(HttpStatusCode.Forbidden, educatorCreates.StatusCode);
        Assert.Equal(HttpStatusCode.Created, enrolled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, full.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var activity = (await listed.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data")[0];
        Assert.Equal(1, activity.GetProperty("enrolments").GetArrayLength());
    }

    private static async Task<string> AddPersonAsync(HttpClient client, string childId, string name, bool canPickUp)
    {
        using var response = await client.PostJsonAsync($"{Root}/children/{childId}/reference-persons", new { full_name = name, phone = "123", relationship = "other", is_guardian = false, can_pick_up = canPickUp });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }

    private async Task<string> AddChildAsync(HttpClient client, Guid tenant, string firstName, string? allergies = null)
    {
        var contact = await factory.AddContactAsync(tenant, $"Family {firstName}");
        using var response = await client.PostJsonAsync($"{Root}/children", new { billing_contact_id = contact, first_name = firstName, last_name = "Rossi", allergies, enrolled_on = "2026-01-01" });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }
}
