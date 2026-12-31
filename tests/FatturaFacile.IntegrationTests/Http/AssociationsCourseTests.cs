// <copyright file="AssociationsCourseTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of courses, participants, attendance and ticket check-in (T2-11).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsCourseTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Admin = "/api/v1/associations";

    /// <summary>Every route needs a user, writes need the write level and stay inside the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndTenant()
    {
        var seed = await factory.SeedCoursesAsync();
        var other = await factory.SeedCoursesAsync();
        using var anonymous = factory.CreateHttpsClient();
        foreach (var path in new[] { "courses", $"courses/{seed.CourseId}", $"courses/{seed.CourseId}/calendar", $"courses/{seed.CourseId}/attendance" })
        {
            using var response = await anonymous.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var reader = await factory.CreateBearerClientAsync(seed.Base.World.ReaderEmail);
        using var write = await reader.PostAsJsonAsync($"{Admin}/courses", new { title = "Yoga", starts_on = Day(0) });
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        using var remove = await reader.DeleteAsync($"{Admin}/course-schedules/{seed.ScheduleId}");
        Assert.Equal(HttpStatusCode.Forbidden, remove.StatusCode);

        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        foreach (var path in new[] { $"courses/{other.CourseId}", $"courses/{other.CourseId}/calendar", $"courses/{other.CourseId}/attendance" })
        {
            using var response = await owner.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        foreach (var path in new[] { $"courses/{other.CourseId}", $"course-instructors/{other.InstructorId}", $"course-schedules/{other.ScheduleId}", $"course-suspensions/{other.SuspensionId}" })
        {
            using var response = await owner.DeleteAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        using var foreignEnrol = await owner.PostAsJsonAsync($"{Admin}/courses/{seed.CourseId}/enrolments", new { member_id = other.Base.AdultId });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignEnrol.StatusCode);
        using var foreignWithdraw = await owner.PostAsync($"{Admin}/course-enrolments/{Guid.NewGuid()}/withdraw", content: null);
        Assert.Equal(HttpStatusCode.NotFound, foreignWithdraw.StatusCode);
    }

    /// <summary>A course is created, validated, partially updated, listed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Courses_RunTheirCycle()
    {
        var seed = await factory.SeedCoursesAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync($"{Admin}/courses", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var orphan = await owner.PostAsJsonAsync($"{Admin}/courses", new { title = "Yoga", starts_on = Day(0), fee_plan_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, orphan.StatusCode);
        using var backwards = await owner.PostAsJsonAsync($"{Admin}/courses", new { title = "Yoga", starts_on = Day(0), ends_on = Day(-1) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);

        using var created = await owner.PostAsJsonAsync($"{Admin}/courses", new { title = "Yoga", starts_on = Day(0), description = "Calm", capacity = 8 });
        var course = await created.DataAsync(HttpStatusCode.Created);
        var entry = $"{Admin}/courses/{course.GetProperty("id").GetString()}";
        using var updated = await owner.PutAsJsonAsync(entry, new { title = "Yoga II", starts_on = Day(0), description = (string?)null });
        var changed = await updated.DataAsync();
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("description").ValueKind);
        Assert.Equal(8, changed.GetProperty("capacity").GetInt32());

        using var shown = await owner.GetAsync($"{Admin}/courses/{seed.CourseId}");
        var detail = await shown.DataAsync();
        Assert.Equal(1, detail.GetProperty("schedules").GetArrayLength());
        Assert.Equal("Giulia Bianchi", detail.GetProperty("instructors")[0].GetProperty("name").GetString());
        using var list = await owner.GetAsync($"{Admin}/courses?kind=event");
        Assert.Equal(1, (await list.DataAsync()).GetArrayLength());

        foreach (var path in new[] { $"course-instructors/{seed.InstructorId}", $"course-suspensions/{seed.SuspensionId}", $"course-schedules/{seed.ScheduleId}" })
        {
            using var response = await owner.DeleteAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        using var deleted = await owner.DeleteAsync(entry);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var gone = await owner.GetAsync(entry);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A full course queues people, and a withdrawal promotes the first of the queue.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Participants_QueueAndArePromoted()
    {
        var seed = await factory.SeedCoursesAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        var enrolments = $"{Admin}/courses/{seed.CourseId}/enrolments";

        using var first = await owner.PostAsJsonAsync(enrolments, new { member_id = seed.Base.AdultId });
        var adult = await first.DataAsync(HttpStatusCode.Created);
        Assert.Equal("enrolled", adult.GetProperty("status").GetString());
        using var twice = await owner.PostAsJsonAsync(enrolments, new { member_id = seed.Base.AdultId });
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        using var second = await owner.PostAsJsonAsync(enrolments, new { member_id = seed.Base.MinorId });
        var minor = await second.DataAsync(HttpStatusCode.Created);
        Assert.Equal("waitlisted", minor.GetProperty("status").GetString());
        Assert.Equal(1, minor.GetProperty("waitlist_position").GetInt32());

        var withdraw = $"{Admin}/course-enrolments/{adult.GetProperty("id").GetString()}/withdraw";
        using var withdrawn = await owner.PostAsync(withdraw, content: null);
        Assert.Equal("withdrawn", (await withdrawn.DataAsync()).GetProperty("status").GetString());
        using var again = await owner.PostAsync(withdraw, content: null);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        using var promoted = await owner.PostAsJsonAsync(enrolments, new { member_id = seed.Base.MinorId });
        Assert.Equal(HttpStatusCode.Conflict, promoted.StatusCode);
    }

    /// <summary>Attendance is recorded on lesson days only, and the lessons book the resource once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AttendanceAndBookings_FollowTheCalendar()
    {
        var seed = await factory.SeedCoursesAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        var course = $"{Admin}/courses/{seed.CourseId}";
        using var enrolled = await owner.PostAsJsonAsync($"{course}/enrolments", new { member_id = seed.Base.AdultId });
        Assert.Equal(HttpStatusCode.Created, enrolled.StatusCode);
        var present = new[] { new { member_id = seed.Base.AdultId, status = "present" } };

        foreach (var offset in new[] { 1, -3, -30 })
        {
            using var refused = await owner.PostAsJsonAsync($"{course}/attendance", new { date = Day(offset), entries = present });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        }

        using var stranger = await owner.PostAsJsonAsync($"{course}/attendance", new { date = Day(0), entries = new[] { new { member_id = seed.Base.MinorId, status = "present" } } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        using var recorded = await owner.PostAsJsonAsync($"{course}/attendance", new { date = Day(0), entries = present });
        Assert.False((await recorded.DataAsync())[0].GetProperty("package_exhausted").GetBoolean());
        using var listed = await owner.GetAsync($"{course}/attendance?date={Day(0)}");
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());

        using var calendar = await owner.GetAsync($"{course}/calendar?from={Day(-4)}&to={Day(-2)}");
        var lessons = await calendar.DataAsync();
        Assert.Equal(3, lessons.GetArrayLength());

        using var invalid = await owner.PostAsJsonAsync($"{course}/book-lessons", new { from = Day(3), to = Day(1) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var booked = await owner.PostAsJsonAsync($"{course}/book-lessons", new { from = Day(1), to = Day(3) });
        Assert.Equal(3, (await booked.DataAsync(HttpStatusCode.Created)).GetProperty("bookings").GetInt32());
        using var overlapping = await owner.PostAsJsonAsync($"{course}/book-lessons", new { from = Day(3), to = Day(4) });
        Assert.Equal(HttpStatusCode.Conflict, overlapping.StatusCode);
    }

    /// <summary>A confirmed ticket enters once; other tickets are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CheckIn_AcceptsATicketOnce()
    {
        var seed = await factory.SeedCoursesAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        var checkIn = $"{Admin}/courses/{seed.EventId}/check-in";

        using var missing = await owner.PostAsJsonAsync(checkIn, new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        using var unknown = await owner.PostAsJsonAsync(checkIn, new { ticket_code = "NOPE" });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var waiting = await owner.PostAsJsonAsync(checkIn, new { ticket_code = $"WAIT{seed.EventId.ToString("N")[^16..]}" });
        Assert.Equal(HttpStatusCode.Conflict, waiting.StatusCode);
        using var entered = await owner.PostAsJsonAsync(checkIn, new { ticket_code = TicketCode(seed.EventId) });
        Assert.Equal(HttpStatusCode.OK, entered.StatusCode);
        using var reused = await owner.PostAsJsonAsync(checkIn, new { ticket_code = TicketCode(seed.EventId) });
        Assert.Equal(HttpStatusCode.Conflict, reused.StatusCode);
    }

    private static string Day(int offset) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string TicketCode(Guid eventId) => $"OK{eventId.ToString("N")[^18..]}";
}
