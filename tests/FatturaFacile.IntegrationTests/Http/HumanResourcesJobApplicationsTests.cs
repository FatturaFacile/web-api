// <copyright file="HumanResourcesJobApplicationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The job applications over HTTP: recording, listing, the pipeline, notes, consent, rejection, erasure and hiring.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesJobApplicationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Postings = Hr + "/job-postings";
    private const string Applications = Hr + "/job-applications";

    /// <summary>Applications are validated, recorded in the first stage with the personal data protected, and listed and shown.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Applications_AreValidated_Recorded_Listed_AndShown()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrApplications");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var open = await owner.CreateAsync(Postings, new { title = "Open role", status = "open" });
        var draft = await owner.CreateAsync(Postings, new { title = "Draft role" });
        var other = await owner.CreateAsync(Postings, new { title = "Other role", status = "open" });

        using var empty = await owner.PostAsJsonAsync(Applications, new { });
        using var invalid = await owner.PostAsJsonAsync(Applications, new
        {
            job_posting_id = Guid.NewGuid(),
            first_name = new string('f', 101),
            last_name = new string('l', 101),
            email = "not-an-email",
            phone = new string('9', 51),
            cover_note = new string('c', 20_001),
            source = new string('s', 61),
            consent_until = "2000-01-01",
        });
        using var noDomain = await owner.PostAsJsonAsync(Applications, new { job_posting_id = open.Id(), first_name = "A", last_name = "B", email = "ada@localhost" });
        using var wrongTypes = await owner.PostAsJsonAsync(Applications, new { job_posting_id = "x", first_name = 5, last_name = 6, email = 7, phone = 8, cover_note = 9, source = 1, consent_until = "tomorrow" });
        using var notOpen = await owner.PostAsJsonAsync(Applications, new { job_posting_id = draft.Id(), first_name = "Ada", last_name = "Lovelace", email = "ada@example.test" });
        using var denied = await reader.PostAsJsonAsync(Applications, new { job_posting_id = open.Id(), first_name = "Ada", last_name = "Lovelace", email = "ada@example.test" });
        using var deniedList = await reader.GetAtAsync(Applications);
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "job_posting_id", "first_name", "last_name", "email" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "job_posting_id", "first_name", "last_name", "email", "phone", "cover_note", "source", "consent_until" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        Assert.True((await noDomain.ReadJsonAsync()).HasError("email"));
        var typeErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "job_posting_id", "first_name", "last_name", "email", "phone", "cover_note", "source", "consent_until" })
        {
            Assert.True(typeErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notOpen.StatusCode);
        Assert.True((await notOpen.ReadJsonAsync()).HasError("job_posting_id"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);

        var consent = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var created = await owner.CreateAsync(Applications, new
        {
            job_posting_id = open.Id(),
            first_name = "  Ada ",
            last_name = "Lovelace",
            email = "ada@example.test",
            phone = "+41 79 000 00 00",
            cover_note = "Hello",
            source = "careers",
            consent_until = consent,
        });
        var plain = await owner.CreateAsync(Applications, new { job_posting_id = other.Id(), first_name = "Bob", last_name = "Babbage", email = "bob@example.test" });
        Assert.Equal("Ada", created.GetProperty("first_name").GetString());
        Assert.Equal("ada@example.test", created.GetProperty("email").GetString());
        Assert.Equal("+41 79 000 00 00", created.GetProperty("phone").GetString());
        Assert.Equal("Hello", created.GetProperty("cover_note").GetString());
        Assert.Equal("active", created.GetProperty("status").GetString());
        Assert.Equal(consent, created.GetProperty("consent_until").GetString());
        Assert.Equal("Ricevuta", created.GetProperty("stage").GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, created.GetProperty("retention_until").ValueKind);
        Assert.False(created.TryGetProperty("stage_events", out _));
        Assert.Equal(JsonValueKind.Null, plain.GetProperty("phone").ValueKind);

        var stored = await StoredAsync(Guid.Parse(created.Id()));
        Assert.NotEqual("Ada", stored.Application.FirstName);
        Assert.NotEqual("ada@example.test", stored.Application.Email);
        Assert.NotEqual("Hello", stored.Application.CoverNote);
        Assert.Single(stored.Events);

        using var listed = await owner.GetAtAsync(Applications);
        using var ofOther = await owner.GetAtAsync($"{Applications}?job_posting_id={other.Id()}");
        using var badFilter = await owner.GetAtAsync($"{Applications}?job_posting_id=xyz");
        var listedBody = await listed.ReadJsonAsync();
        Assert.Equal(["bob@example.test", "ada@example.test"], listedBody.Strings("email"));
        Assert.Equal("Ricevuta", listedBody.GetProperty("data")[0].GetProperty("stage").GetProperty("name").GetString());
        Assert.Equal([plain.Id()], (await ofOther.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.True((await badFilter.ReadJsonAsync()).HasError("job_posting_id"));

        using var shown = await owner.GetAtAsync($"{Applications}/{created.Id()}");
        using var missing = await owner.GetAtAsync($"{Applications}/{Guid.NewGuid()}");
        using var deniedShow = await reader.GetAtAsync($"{Applications}/{created.Id()}");
        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, shownData.GetProperty("stage_events").GetArrayLength());
        Assert.Equal(0, shownData.GetProperty("interview_notes").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);
    }

    /// <summary>An application moves between the stages that do not end it, collects notes and cannot move once it is decided.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Pipeline_MovesTheApplication_AndCollectsNotes()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrPipeline");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var posting = await owner.CreateAsync(Postings, new { title = "Pipeline role", status = "open" });
        var application = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Ada", last_name = "Lovelace", email = "ada@example.test" });
        using var stages = await owner.GetAtAsync(Hr + "/pipeline-stages");
        var stageRows = (await stages.ReadJsonAsync()).GetProperty("data");
        var interview = stageRows[1].Id();
        var hired = stageRows[3].Id();
        var path = $"{Applications}/{application.Id()}";

        using var emptyMove = await owner.PostAsJsonAsync(path + "/move", new { });
        using var unknownStage = await owner.PostAsJsonAsync(path + "/move", new { pipeline_stage_id = Guid.NewGuid() });
        using var wrongType = await owner.PostAsJsonAsync(path + "/move", new { pipeline_stage_id = "x" });
        using var closing = await owner.PostAsJsonAsync(path + "/move", new { pipeline_stage_id = hired });
        using var missing = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/move", new { pipeline_stage_id = interview });
        using var denied = await reader.PostAsJsonAsync(path + "/move", new { pipeline_stage_id = interview });
        Assert.True((await emptyMove.ReadJsonAsync()).HasError("pipeline_stage_id"));
        Assert.True((await unknownStage.ReadJsonAsync()).HasError("pipeline_stage_id"));
        Assert.True((await wrongType.ReadJsonAsync()).HasError("pipeline_stage_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closing.StatusCode);
        Assert.True((await closing.ReadJsonAsync()).HasError("pipeline_stage_id"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var moved = await owner.PostAsJsonAsync(path + "/move", new { pipeline_stage_id = interview });
        var movedData = (await moved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(interview, movedData.GetProperty("pipeline_stage_id").GetString());
        Assert.Equal("Colloquio", movedData.GetProperty("stage").GetProperty("name").GetString());
        Assert.Equal(2, (await StoredAsync(Guid.Parse(application.Id()))).Events.Count);

        using var emptyNote = await owner.PostAsJsonAsync(path + "/notes", new { });
        using var badNote = await owner.PostAsJsonAsync(path + "/notes", new { rating = 6, note = new string('n', 20_001) });
        using var lowRating = await owner.PostAsJsonAsync(path + "/notes", new { rating = 0, note = "x" });
        using var typeNote = await owner.PostAsJsonAsync(path + "/notes", new { interviewed_at = "later", rating = "five", note = 5 });
        using var missingNote = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/notes", new { note = "x" });
        using var deniedNote = await reader.PostAsJsonAsync(path + "/notes", new { note = "x" });
        Assert.True((await emptyNote.ReadJsonAsync()).HasError("note"));
        var badNoteErrors = await badNote.ReadJsonAsync();
        Assert.True(badNoteErrors.HasError("rating"));
        Assert.True(badNoteErrors.HasError("note"));
        Assert.True((await lowRating.ReadJsonAsync()).HasError("rating"));
        var typeErrors = await typeNote.ReadJsonAsync();
        foreach (var key in new[] { "interviewed_at", "rating", "note" })
        {
            Assert.True(typeErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, missingNote.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedNote.StatusCode);

        var note = await owner.CreateAsync(path + "/notes", new { interviewed_at = "2027-04-02T10:30:00Z", rating = 4, note = "Strong candidate" });
        var plainNote = await owner.CreateAsync(path + "/notes", new { note = "Second look" });
        Assert.Equal("Strong candidate", note.GetProperty("note").GetString());
        Assert.Equal(4, note.GetProperty("rating").GetInt32());
        Assert.Equal(world.Owner.ToString(), note.GetProperty("interviewer_id").GetString());
        Assert.Equal(JsonValueKind.Null, plainNote.GetProperty("rating").ValueKind);
        Assert.Equal(JsonValueKind.Null, plainNote.GetProperty("interviewed_at").ValueKind);
        var storedNotes = (await StoredAsync(Guid.Parse(application.Id()))).Notes;
        Assert.Equal(2, storedNotes.Count);
        Assert.DoesNotContain(storedNotes, x => string.Equals(x.Note, "Strong candidate", StringComparison.Ordinal));

        using var shown = await owner.GetAtAsync(path);
        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(["Strong candidate", "Second look"], shownData.GetProperty("interview_notes").EnumerateArray().Select(x => x.GetProperty("note").GetString()));
        Assert.Equal(2, shownData.GetProperty("stage_events").GetArrayLength());
    }

    /// <summary>A rejected application takes the rejected stage and a retention date, and cannot be decided again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reject_EndsTheApplication_OnlyOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrReject");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var posting = await owner.CreateAsync(Postings, new { title = "Reject role", status = "open" });
        var application = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Ada", last_name = "Lovelace", email = "ada@example.test" });
        var consenting = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Bob", last_name = "Babbage", email = "bob@example.test", consent_until = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(500).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        var path = $"{Applications}/{application.Id()}";

        using var missing = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/reject", new { });
        using var denied = await reader.PostAsJsonAsync(path + "/reject", new { });
        using var rejected = await owner.PostAsJsonAsync(path + "/reject", new { });
        using var again = await owner.PostAsJsonAsync(path + "/reject", new { });
        using var stages = await owner.GetAtAsync(Hr + "/pipeline-stages");
        using var movedAfter = await owner.PostAsJsonAsync(path + "/move", new { pipeline_stage_id = (await stages.ReadJsonAsync()).GetProperty("data")[1].Id() });
        using var rejectedConsenting = await owner.PostAsJsonAsync($"{Applications}/{consenting.Id()}/reject", new { });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal("Respinta", data.GetProperty("stage").GetProperty("name").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("decided_at").ValueKind);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var retention = DateOnly.Parse(data.GetProperty("retention_until").GetString()!, CultureInfo.InvariantCulture);
        Assert.InRange(retention, today.AddDays(179), today.AddDays(181));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, movedAfter.StatusCode);
        Assert.True((await movedAfter.ReadJsonAsync()).HasError("status"));
        var consentingRetention = DateOnly.Parse((await rejectedConsenting.ReadJsonAsync()).GetProperty("data").GetProperty("retention_until").GetString()!, CultureInfo.InvariantCulture);
        Assert.InRange(consentingRetention, today.AddDays(499), today.AddDays(501));
        Assert.Equal(2, (await StoredAsync(Guid.Parse(application.Id()))).Events.Count);
    }

    /// <summary>The consent is validated and only ever keeps the application longer.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Consent_OnlyKeepsTheApplicationLonger()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrConsent");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var posting = await owner.CreateAsync(Postings, new { title = "Consent role", status = "open" });
        var application = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Ada", last_name = "Lovelace", email = "ada@example.test" });
        var path = $"{Applications}/{application.Id()}";
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        string Day(int days) => today.AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        using var empty = await owner.PostAsJsonAsync(path + "/consent", new { });
        using var past = await owner.PostAsJsonAsync(path + "/consent", new { consent_until = Day(0) });
        using var wrongType = await owner.PostAsJsonAsync(path + "/consent", new { consent_until = "soon" });
        using var missing = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/consent", new { consent_until = Day(10) });
        using var denied = await reader.PostAsJsonAsync(path + "/consent", new { consent_until = Day(10) });
        Assert.True((await empty.ReadJsonAsync()).HasError("consent_until"));
        Assert.True((await past.ReadJsonAsync()).HasError("consent_until"));
        Assert.True((await wrongType.ReadJsonAsync()).HasError("consent_until"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var first = await owner.PostAsJsonAsync(path + "/consent", new { consent_until = Day(60) });
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(Day(60), firstData.GetProperty("consent_until").GetString());
        Assert.Equal(Day(60), firstData.GetProperty("retention_until").GetString());

        using var shorter = await owner.PostAsJsonAsync(path + "/consent", new { consent_until = Day(20) });
        var shorterData = (await shorter.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(Day(20), shorterData.GetProperty("consent_until").GetString());
        Assert.Equal(Day(60), shorterData.GetProperty("retention_until").GetString());

        using var longer = await owner.PostAsJsonAsync(path + "/consent", new { consent_until = Day(90) });
        Assert.Equal(Day(90), (await longer.ReadJsonAsync()).GetProperty("data").GetProperty("retention_until").GetString());
    }

    /// <summary>An application is erased at once with its history and its notes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Erase_RemovesTheApplication_WithItsHistoryAndNotes()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrErase");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var posting = await owner.CreateAsync(Postings, new { title = "Erase role", status = "open" });
        var application = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Ada", last_name = "Lovelace", email = "ada@example.test", phone = "123", cover_note = "Hi" });
        _ = await owner.CreateAsync($"{Applications}/{application.Id()}/notes", new { note = "Private" });
        var path = $"{Applications}/{application.Id()}";

        using var missing = await owner.DeleteAtAsync($"{Applications}/{Guid.NewGuid()}");
        using var denied = await reader.DeleteAtAsync(path);
        using var erased = await owner.DeleteAtAsync(path);
        using var shown = await owner.GetAtAsync(path);
        using var listed = await owner.GetAtAsync(Applications);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, erased.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Empty((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        var stored = await StoredAsync(Guid.Parse(application.Id()));
        Assert.NotNull(stored.Application.DeletedAt);
        Assert.Equal(string.Empty, stored.Application.FirstName);
        Assert.Equal(string.Empty, stored.Application.Email);
        Assert.Null(stored.Application.Phone);
        Assert.Null(stored.Application.CoverNote);
        Assert.All(stored.Events, x => Assert.NotNull(x.DeletedAt));
        Assert.All(stored.Notes, x => Assert.NotNull(x.DeletedAt));
        Assert.All(stored.Notes, x => Assert.Equal(string.Empty, x.Note));
    }

    /// <summary>The candidate is hired through the ordinary hire and the onboarding starts from the template.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Hire_CreatesTheEmployee_ClosesTheApplication_AndStartsTheOnboarding()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrHire");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        var posting = await owner.CreateAsync(Postings, new { title = "Hire role", status = "open", department_id = refs.Department, position_id = refs.Position, employment_type = "part_time" });
        var application = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Ada", last_name = "Lovelace", email = "ada.hire@example.test" });
        var overridden = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Bob", last_name = "Babbage", email = "bob.hire@example.test" });
        var template = await owner.CreateAsync(Hr + "/onboarding-templates", new { name = "Welcome", tasks = new object[] { new { title = "Laptop", due_after_days = 2 }, new { title = "Badge", due_after_days = 0 } } });
        var path = $"{Applications}/{application.Id()}";

        using var empty = await owner.PostAsJsonAsync(path + "/hire", new { });
        using var invalid = await owner.PostAsJsonAsync(path + "/hire", new
        {
            base_annual_salary = -1,
            hire_date = "2027-03-01",
            work_email = "bad",
            employment_type = new string('e', 41),
            contract_type = new string('c', 41),
            weekly_hours = 61,
            probation_months = 13,
            department_id = Guid.NewGuid(),
            position_id = Guid.NewGuid(),
            onboarding_template_id = Guid.NewGuid(),
        });
        using var wrongTypes = await owner.PostAsJsonAsync(path + "/hire", new { base_annual_salary = "lots", hire_date = "soon", work_email = 5, department_id = "x", weekly_hours = "full", probation_months = "few", onboarding_template_id = "t" });
        using var missing = await owner.PostAsJsonAsync($"{Applications}/{Guid.NewGuid()}/hire", new { base_annual_salary = 70000, hire_date = "2027-03-01" });
        using var denied = await reader.PostAsJsonAsync(path + "/hire", new { base_annual_salary = 70000, hire_date = "2027-03-01" });
        var emptyErrors = await empty.ReadJsonAsync();
        Assert.True(emptyErrors.HasError("base_annual_salary"));
        Assert.True(emptyErrors.HasError("hire_date"));
        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "base_annual_salary", "work_email", "employment_type", "contract_type", "weekly_hours", "probation_months", "department_id", "position_id", "onboarding_template_id" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        var typeErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "base_annual_salary", "hire_date", "work_email", "department_id", "weekly_hours", "probation_months", "onboarding_template_id" })
        {
            Assert.True(typeErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var hired = await owner.PostAsJsonAsync(path + "/hire", new { base_annual_salary = 78000, hire_date = "2027-03-01", onboarding_template_id = template.Id() });
        Assert.Equal(HttpStatusCode.Created, hired.StatusCode);
        var hiredData = (await hired.ReadJsonAsync()).GetProperty("data");
        var employeeId = Guid.Parse(hiredData.GetProperty("employee_id").GetString()!);
        Assert.StartsWith("EMP-", hiredData.GetProperty("employee_number").GetString(), StringComparison.Ordinal);

        var staff = await StoredStaffAsync(employeeId);
        Assert.Equal("Ada", staff.Employee.FirstName);
        Assert.Equal("ada.hire@example.test", staff.Employee.WorkEmail);
        Assert.Equal(refs.Department, staff.Employee.DepartmentId);
        Assert.Equal(refs.Position, staff.Employee.PositionId);
        Assert.Equal("part_time", staff.Employee.EmploymentType);
        Assert.Equal(78000m, staff.Employee.BaseAnnualSalary);
        Assert.Equal(new DateOnly(2027, 3, 1), staff.Employee.HireDate);
        Assert.Equal(EmploymentStatuses.Probation, staff.Employee.EmploymentStatus);
        var checklist = Assert.Single(staff.Checklists);
        Assert.Equal(new DateOnly(2027, 3, 1), checklist.ReferenceDate);
        Assert.Equal(OnboardingKinds.Onboarding, checklist.Kind);
        Assert.Equal([new DateOnly(2027, 3, 3), new DateOnly(2027, 3, 1)], staff.Tasks.OrderBy(x => x.SortOrder).Select(x => x.DueOn));

        using var shown = await owner.GetAtAsync(path);
        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("hired", shownData.GetProperty("status").GetString());
        Assert.Equal(employeeId.ToString(), shownData.GetProperty("employee_id").GetString());
        Assert.Equal("Assunta", shownData.GetProperty("stage").GetProperty("name").GetString());
        Assert.NotEqual(JsonValueKind.Null, shownData.GetProperty("retention_until").ValueKind);
        using var again = await owner.PostAsJsonAsync(path + "/hire", new { base_annual_salary = 78000, hire_date = "2027-03-01" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("status"));

        using var other = await owner.PostAsJsonAsync(
            $"{Applications}/{overridden.Id()}/hire",
            new
            {
                base_annual_salary = 90000,
                hire_date = "2027-04-01",
                work_email = "bob@company.test",
                department_id = refs.Department,
                position_id = refs.Position,
                employment_type = "full_time",
                contract_type = "fixed_term",
                weekly_hours = 32,
                probation_months = 0,
            });
        Assert.Equal(HttpStatusCode.Created, other.StatusCode);
        var otherStaff = await StoredStaffAsync(Guid.Parse((await other.ReadJsonAsync()).GetProperty("data").GetProperty("employee_id").GetString()!));
        Assert.Equal("bob@company.test", otherStaff.Employee.WorkEmail);
        Assert.Equal("full_time", otherStaff.Employee.EmploymentType);
        Assert.Equal(EmploymentStatuses.Onboarding, otherStaff.Employee.EmploymentStatus);
        Assert.Empty(otherStaff.Checklists);
    }

    private async Task<Stored> StoredAsync(Guid application) =>
        await factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<JobApplication>().IgnoreQueryFilters().SingleAsync(x => x.Id == application);
            var events = await db.Set<ApplicationStageEvent>().IgnoreQueryFilters().Where(x => x.JobApplicationId == application).ToListAsync();
            var notes = await db.Set<InterviewNote>().IgnoreQueryFilters().Where(x => x.JobApplicationId == application).ToListAsync();
            return new Stored(row, events, notes);
        });

    private Task<Staff> StoredStaffAsync(Guid employee) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<Employee>().IgnoreQueryFilters().SingleAsync(x => x.Id == employee);
            var checklists = await db.Set<OnboardingChecklist>().IgnoreQueryFilters().Where(x => x.EmployeeId == employee).ToListAsync();
            var ids = checklists.ConvertAll(x => x.Id);
            var tasks = await db.Set<OnboardingTask>().IgnoreQueryFilters().Where(x => ids.Contains(x.OnboardingChecklistId)).ToListAsync();
            return new Staff(row, checklists, tasks);
        });

    private Task<References> SeedReferencesAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var department = new Department { Code = "HIR", Name = "Hiring" };
            var position = new Position { Code = "POS-H", Title = "Hire position", HeadcountBudget = 3, DepartmentId = department.Id };
            department.AssignTenant(tenant);
            position.AssignTenant(tenant);
            db.AddRange(department, position);
            await db.SaveChangesAsync();
            return new References(department.Id, position.Id);
        });

    private sealed record References(Guid Department, Guid Position);

    private sealed record Stored(JobApplication Application, IReadOnlyList<ApplicationStageEvent> Events, IReadOnlyList<InterviewNote> Notes);

    private sealed record Staff(Employee Employee, IReadOnlyList<OnboardingChecklist> Checklists, IReadOnlyList<OnboardingTask> Tasks);
}
