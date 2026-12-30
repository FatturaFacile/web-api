// <copyright file="HumanResourcesTalentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Teams, performance reviews, training courses and records and certifications over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesTalentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Reviews = Hr + "/performance-reviews";
    private const string Courses = Hr + "/training-courses";
    private const string Records = Hr + "/training-records";
    private const string Certifications = Hr + "/certifications";

    /// <summary>The teams are listed by name for those who may read the module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Teams_AreListedByName()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTeams");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await SeedAsync(world.Tenant);

        using var listed = await owner.GetAtAsync($"{Hr}/teams");
        using var denied = await reader.GetAtAsync($"{Hr}/teams");
        var body = await listed.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(["Core", "Platform"], body.Strings("name"));
        Assert.Equal(["CORE", "PLAT"], body.Strings("code"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>A review is submitted with a weighted rating, validated, listed and completed once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reviews_AreSubmitted_Validated_Listed_AndCompleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrReviews");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var staff = await SeedAsync(world.Tenant);

        var plain = await owner.CreateAsync(Reviews, new { employee_id = staff.Employee, review_period = "2027", goals_score = 4, competencies_score = 3.5 });
        Assert.StartsWith("PRV-", plain.GetProperty("review_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(3.8m, plain.GetProperty("overall_rating").AsDecimal());
        Assert.Equal("submitted", plain.GetProperty("status").GetString());
        Assert.Equal("annual", plain.GetProperty("review_type").GetString());
        Assert.Equal(staff.Manager.ToString(), plain.GetProperty("reviewer_employee_id").GetString());
        Assert.False(plain.GetProperty("promotion_recommended").GetBoolean());
        Assert.Equal(JsonValueKind.Array, plain.GetProperty("goals").ValueKind);
        Assert.Equal(0, plain.GetProperty("goals").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, plain.GetProperty("completed_at").ValueKind);

        var full = await owner.CreateAsync(Reviews, new
        {
            employee_id = staff.Employee,
            reviewer_employee_id = staff.Other,
            review_period = "2027-H1",
            review_type = "promotion_readiness",
            goals_score = 5,
            competencies_score = 4,
            promotion_recommended = true,
            recommended_salary_increase_percent = 7.5,
            successor_readiness = "ready_now",
            goals = new object[] { new { title = "Ship", rating = 5 } },
            competencies = new { leadership = 4 },
            strengths = "Delivery",
            improvement_areas = "Delegation",
            career_path_notes = "Team lead track",
        });
        Assert.Equal(4.6m, full.GetProperty("overall_rating").AsDecimal());
        Assert.Equal(staff.Other.ToString(), full.GetProperty("reviewer_employee_id").GetString());
        Assert.True(full.GetProperty("promotion_recommended").GetBoolean());
        Assert.Equal(7.5m, full.GetProperty("recommended_salary_increase_percent").AsDecimal());
        Assert.Equal("ready_now", full.GetProperty("successor_readiness").GetString());
        Assert.Equal("Ship", full.GetProperty("goals")[0].GetProperty("title").GetString());
        Assert.Equal(4, full.GetProperty("competencies").GetProperty("leadership").GetInt32());
        Assert.Equal("Delegation", full.GetProperty("improvement_areas").GetString());

        using var empty = await owner.PostAsJsonAsync(Reviews, new { });
        using var outOfRange = await owner.PostAsJsonAsync(Reviews, new { employee_id = staff.Employee, review_period = new string('p', 31), goals_score = 0, competencies_score = 6 });
        using var badChoices = await owner.PostAsJsonAsync(Reviews, new { employee_id = staff.Employee, review_period = "2027", goals_score = 3, competencies_score = 3, review_type = "weekly", successor_readiness = "soon", recommended_salary_increase_percent = 101 });
        using var unknown = await owner.PostAsJsonAsync(Reviews, new { employee_id = Guid.NewGuid(), reviewer_employee_id = Guid.NewGuid(), recommended_job_grade_id = Guid.NewGuid(), review_period = "2027", goals_score = 3, competencies_score = 3 });
        using var wrongTypes = await owner.PostAsJsonAsync(Reviews, new { employee_id = "nobody", review_period = 2027, goals_score = "high", competencies_score = 3, promotion_recommended = "maybe", goals = "none" });
        using var denied = await reader.PostAsJsonAsync(Reviews, new { employee_id = staff.Employee, review_period = "2027", goals_score = 3, competencies_score = 3 });
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "review_period", "goals_score", "competencies_score" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var rangeErrors = await outOfRange.ReadJsonAsync();
        foreach (var key in new[] { "review_period", "goals_score", "competencies_score" })
        {
            Assert.True(rangeErrors.HasError(key), key);
        }

        var choiceErrors = await badChoices.ReadJsonAsync();
        foreach (var key in new[] { "review_type", "successor_readiness", "recommended_salary_increase_percent" })
        {
            Assert.True(choiceErrors.HasError(key), key);
        }

        var unknownErrors = await unknown.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "reviewer_employee_id", "recommended_job_grade_id" })
        {
            Assert.True(unknownErrors.HasError(key), key);
        }

        var typeErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "review_period", "goals_score", "promotion_recommended", "goals" })
        {
            Assert.True(typeErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var listed = await owner.GetAtAsync(Reviews);
        using var deniedList = await reader.GetAtAsync(Reviews);
        Assert.Equal(2, (await listed.ReadJsonAsync()).Strings("review_number").Length);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);

        using var deniedComplete = await reader.PostAsync($"{Reviews}/{plain.Id()}/complete", content: null);
        using var unknownComplete = await owner.PostAsync($"{Reviews}/{Guid.NewGuid()}/complete", content: null);
        using var completed = await owner.PostAsync($"{Reviews}/{plain.Id()}/complete", content: null);
        using var completedAgain = await owner.PostAsync($"{Reviews}/{plain.Id()}/complete", content: null);
        var done = (await completed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Forbidden, deniedComplete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownComplete.StatusCode);
        Assert.Equal("completed", done.GetProperty("status").GetString());
        Assert.False(done.GetProperty("is_locked").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, done.GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, completedAgain.StatusCode);
    }

    /// <summary>Courses are created and validated, assigned and completed, which issues a certification.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Training_IsCreated_Assigned_Completed_AndCertified()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTraining");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var staff = await SeedAsync(world.Tenant);

        var safety = await owner.CreateAsync(Courses, new { course_code = " FIRE-1 ", title = "Fire safety" });
        var leadership = await owner.CreateAsync(Courses, new
        {
            course_code = "LEAD-1",
            title = "Leadership",
            category = "leadership",
            provider = "Academy",
            duration_hours = 16,
            cost_per_participant = 250.5,
            validity_months = 12,
            is_mandatory_compliance = true,
        });
        Assert.Equal("FIRE-1", safety.GetProperty("course_code").GetString());
        Assert.Equal("safety", safety.GetProperty("category").GetString());
        Assert.Equal(8m, safety.GetProperty("duration_hours").AsDecimal());
        Assert.Equal(24, safety.GetProperty("validity_months").GetInt32());
        Assert.True(safety.GetProperty("is_active").GetBoolean());
        Assert.False(safety.GetProperty("is_mandatory_compliance").GetBoolean());
        Assert.Equal("leadership", leadership.GetProperty("category").GetString());
        Assert.Equal(250.5m, leadership.GetProperty("cost_per_participant").AsDecimal());
        Assert.True(leadership.GetProperty("is_mandatory_compliance").GetBoolean());

        using var duplicate = await owner.PostAsJsonAsync(Courses, new { course_code = "FIRE-1", title = "Again" });
        using var emptyCourse = await owner.PostAsJsonAsync(Courses, new { });
        using var longCourse = await owner.PostAsJsonAsync(Courses, new { course_code = new string('c', 61), title = new string('t', 201), category = new string('c', 61), provider = new string('p', 151), duration_hours = -1, cost_per_participant = -1, validity_months = 0 });
        using var wrongCourse = await owner.PostAsJsonAsync(Courses, new { course_code = 5, title = "T", duration_hours = "long", validity_months = "x", is_mandatory_compliance = "yes" });
        using var deniedCourse = await reader.PostAsJsonAsync(Courses, new { course_code = "NOPE", title = "Nope" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("course_code"));
        var emptyErrors = await emptyCourse.ReadJsonAsync();
        Assert.True(emptyErrors.HasError("course_code"));
        Assert.True(emptyErrors.HasError("title"));
        var longErrors = await longCourse.ReadJsonAsync();
        foreach (var key in new[] { "course_code", "title", "category", "provider", "duration_hours", "cost_per_participant", "validity_months" })
        {
            Assert.True(longErrors.HasError(key), key);
        }

        var wrongErrors = await wrongCourse.ReadJsonAsync();
        foreach (var key in new[] { "course_code", "duration_hours", "validity_months", "is_mandatory_compliance" })
        {
            Assert.True(wrongErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, deniedCourse.StatusCode);
        using var courses = await owner.GetAtAsync(Courses);
        using var deniedCourses = await reader.GetAtAsync(Courses);
        Assert.Equal(["FIRE-1", "LEAD-1", "NOEXP", "OLD-1"], (await courses.ReadJsonAsync()).Strings("course_code"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedCourses.StatusCode);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var plain = await owner.CreateAsync(Records, new { employee_id = staff.Employee, course_id = safety.Id() });
        Assert.StartsWith("TRN-", plain.GetProperty("enrollment_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("assigned", plain.GetProperty("status").GetString());
        Assert.Equal(0m, plain.GetProperty("cost_amount").AsDecimal());
        Assert.Equal("EUR", plain.GetProperty("currency").GetString());
        Assert.InRange(Day(plain, "scheduled_date").DayNumber - today.DayNumber, 13, 14);
        Assert.False(plain.GetProperty("certificate_issued").GetBoolean());

        var priced = await owner.CreateAsync(Records, new { employee_id = staff.Employee, course_id = leadership.Id(), scheduled_date = "2030-05-01", notes = "Before the promotion" });
        var overridden = await owner.CreateAsync(Records, new { employee_id = staff.Other, course_id = leadership.Id(), override_cost = 0 });
        Assert.Equal(250.5m, priced.GetProperty("cost_amount").AsDecimal());
        Assert.Equal("2030-05-01", priced.GetProperty("scheduled_date").GetString());
        Assert.Equal("Before the promotion", priced.GetProperty("notes").GetString());
        Assert.Equal(0m, overridden.GetProperty("cost_amount").AsDecimal());

        using var emptyRecord = await owner.PostAsJsonAsync(Records, new { });
        using var unknownRecord = await owner.PostAsJsonAsync(Records, new { employee_id = Guid.NewGuid(), course_id = Guid.NewGuid() });
        using var inactiveRecord = await owner.PostAsJsonAsync(Records, new { employee_id = staff.Employee, course_id = staff.InactiveCourse });
        using var badRecord = await owner.PostAsJsonAsync(Records, new { employee_id = staff.Employee, course_id = safety.Id(), override_cost = -1, notes = new string('n', 1001), scheduled_date = "someday" });
        using var deniedRecord = await reader.PostAsJsonAsync(Records, new { employee_id = staff.Employee, course_id = safety.Id() });
        var emptyRecordErrors = await emptyRecord.ReadJsonAsync();
        Assert.True(emptyRecordErrors.HasError("employee_id"));
        Assert.True(emptyRecordErrors.HasError("course_id"));
        var unknownRecordErrors = await unknownRecord.ReadJsonAsync();
        Assert.True(unknownRecordErrors.HasError("employee_id"));
        Assert.True(unknownRecordErrors.HasError("course_id"));
        Assert.True((await inactiveRecord.ReadJsonAsync()).HasError("course_id"));
        var badRecordErrors = await badRecord.ReadJsonAsync();
        foreach (var key in new[] { "override_cost", "notes", "scheduled_date" })
        {
            Assert.True(badRecordErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, deniedRecord.StatusCode);
        using var records = await owner.GetAtAsync(Records);
        using var deniedRecords = await reader.GetAtAsync(Records);
        Assert.Equal(3, (await records.ReadJsonAsync()).Strings("enrollment_number").Length);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRecords.StatusCode);

        using var tooHigh = await owner.PostAsJsonAsync($"{Records}/{plain.Id()}/complete", new { score = 101 });
        using var wrongScore = await owner.PostAsJsonAsync($"{Records}/{plain.Id()}/complete", new { score = "top" });
        using var deniedComplete = await reader.PostAsync($"{Records}/{plain.Id()}/complete", content: null);
        using var unknownComplete = await owner.PostAsync($"{Records}/{Guid.NewGuid()}/complete", content: null);
        using var orphanComplete = await owner.PostAsync($"{Records}/{staff.OrphanRecord}/complete", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooHigh.StatusCode);
        Assert.True((await tooHigh.ReadJsonAsync()).HasError("score"));
        Assert.True((await wrongScore.ReadJsonAsync()).HasError("score"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedComplete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownComplete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, orphanComplete.StatusCode);

        using var withoutBody = await owner.PostAsync($"{Records}/{plain.Id()}/complete", content: null);
        using var withScore = await owner.PostAsJsonAsync($"{Records}/{priced.Id()}/complete", new { score = 82.5 });
        using var again = await owner.PostAsync($"{Records}/{plain.Id()}/complete", content: null);
        var perfect = (await withoutBody.ReadJsonAsync()).GetProperty("data");
        var scored = (await withScore.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("completed", perfect.GetProperty("status").GetString());
        Assert.Equal(100m, perfect.GetProperty("score").AsDecimal());
        Assert.Equal(82.5m, scored.GetProperty("score").AsDecimal());
        Assert.True(scored.GetProperty("certificate_issued").GetBoolean());
        Assert.Equal(today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), perfect.GetProperty("completed_date").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        using var certificates = await owner.GetAtAsync(Certifications);
        var issued = await certificates.ReadJsonAsync();
        Assert.Equal(["CERT-LEAD-1", "CERT-FIRE-1"], [.. issued.Strings("code").Where(x => x.StartsWith("CERT-L", StringComparison.Ordinal) || x.StartsWith("CERT-F", StringComparison.Ordinal))]);
        var fire = issued.GetProperty("data").EnumerateArray().Single(x => string.Equals(x.GetProperty("code").GetString(), "CERT-FIRE-1", StringComparison.Ordinal));
        Assert.Equal("Fire safety Certificate", fire.GetProperty("name").GetString());
        Assert.Equal("active", fire.GetProperty("status").GetString());
        Assert.True(fire.GetProperty("is_mandatory").GetBoolean());
        Assert.StartsWith("CRT-", fire.GetProperty("certificate_number").GetString(), StringComparison.Ordinal);
        Assert.InRange(Day(fire, "expiry_date").DayNumber - today.AddMonths(24).DayNumber, -1, 1);
        var lead = issued.GetProperty("data").EnumerateArray().Single(x => string.Equals(x.GetProperty("code").GetString(), "CERT-LEAD-1", StringComparison.Ordinal));
        Assert.InRange(Day(lead, "expiry_date").DayNumber - today.AddMonths(12).DayNumber, -1, 1);
        using var deniedCertificates = await reader.GetAtAsync(Certifications);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCertificates.StatusCode);

        var undated = await owner.CreateAsync(Records, new { employee_id = staff.Employee, course_id = staff.UndatedCourse });
        using var undatedDone = await owner.PostAsync($"{Records}/{undated.Id()}/complete", content: null);
        Assert.Equal(HttpStatusCode.OK, undatedDone.StatusCode);
        using var afterUndated = await owner.GetAtAsync(Certifications);
        var certified = (await afterUndated.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(x => string.Equals(x.GetProperty("code").GetString(), "CERT-NOEXP", StringComparison.Ordinal));
        Assert.InRange(Day(certified, "expiry_date").DayNumber - today.AddMonths(24).DayNumber, -1, 1);
    }

    /// <summary>The scan marks certifications expiring or expired once per change of status.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Scan_FlagsExpiringCertifications_OncePerChange()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrScan");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var staff = await SeedAsync(world.Tenant);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        await SeedCertificationsAsync(world.Tenant, staff.Employee, today);

        using var denied = await reader.PostAsync($"{Certifications}/scan-expiring", content: null);
        using var negative = await owner.PostAsJsonAsync($"{Certifications}/scan-expiring", new { within_days = -1 });
        using var wrong = await owner.PostAsJsonAsync($"{Certifications}/scan-expiring", new { within_days = "soon" });
        using var tooLong = await owner.PostAsJsonAsync($"{Certifications}/scan-expiring", new { within_days = 5000 });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.True((await negative.ReadJsonAsync()).HasError("within_days"));
        Assert.True((await wrong.ReadJsonAsync()).HasError("within_days"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("within_days"));

        using var first = await owner.PostAsync($"{Certifications}/scan-expiring", content: null);
        using var second = await owner.PostAsync($"{Certifications}/scan-expiring", content: null);
        Assert.Equal(2, (await first.ReadJsonAsync()).GetProperty("data").GetProperty("expiring_certifications_alerted").GetInt32());
        Assert.Equal(0, (await second.ReadJsonAsync()).GetProperty("data").GetProperty("expiring_certifications_alerted").GetInt32());
        Assert.Equal("expiring_soon", await StatusOfAsync(owner, "SOON"));
        Assert.Equal("expired", await StatusOfAsync(owner, "PAST"));
        Assert.Equal("active", await StatusOfAsync(owner, "FAR"));
        Assert.Equal("active", await StatusOfAsync(owner, "CATALOG"));
        Assert.Equal("expiring_soon", await StatusOfAsync(owner, "DONE"));

        using var wider = await owner.PostAsJsonAsync($"{Certifications}/scan-expiring", new { within_days = 400 });
        Assert.Equal(1, (await wider.ReadJsonAsync()).GetProperty("data").GetProperty("expiring_certifications_alerted").GetInt32());
        Assert.Equal("expiring_soon", await StatusOfAsync(owner, "FAR"));
    }

    private static DateOnly Day(JsonElement row, string property) =>
        DateOnly.Parse(row.GetProperty(property).GetString()!, CultureInfo.InvariantCulture);

    private static async Task<string> StatusOfAsync(HttpClient client, string code)
    {
        using var response = await client.GetAtAsync(Certifications);
        var body = await response.ReadJsonAsync();
        return body.GetProperty("data").EnumerateArray().Single(x => string.Equals(x.GetProperty("code").GetString(), code, StringComparison.Ordinal)).GetProperty("status").GetString()!;
    }

    private static Certification Certificate(string code, Guid? employee, DateOnly expiry, string status, bool alerted) => new()
    {
        EmployeeId = employee,
        Code = code,
        Name = code + " certificate",
        ExpiryDate = expiry,
        Status = status,
        RenewalAlertSentAt = alerted ? DateTime.UtcNow : null,
    };

    private Task SeedCertificationsAsync(Guid tenant, Guid employee, DateOnly today) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var rows = new[]
            {
                Certificate("SOON", employee, today.AddDays(10), CertificationStatuses.Active, alerted: false),
                Certificate("PAST", employee, today.AddDays(-5), CertificationStatuses.Active, alerted: false),
                Certificate("FAR", employee, today.AddDays(200), CertificationStatuses.Active, alerted: false),
                Certificate("CATALOG", null, today.AddDays(1), CertificationStatuses.Active, alerted: false),
                Certificate("DONE", employee, today.AddDays(3), CertificationStatuses.ExpiringSoon, alerted: true),
            };
            foreach (var row in rows)
            {
                row.AssignTenant(tenant);
            }

            db.AddRange(rows);
            await db.SaveChangesAsync();
            return 0;
        });

    private Task<Staff> SeedAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var plain = new Team { Code = "PLAT", Name = "Platform" };
            plain.AssignTenant(tenant);
            var core = new Team { Code = "CORE", Name = "Core" };
            core.AssignTenant(tenant);
            var manager = new Employee { EmployeeNumber = "TL-0", FirstName = "Mia", LastName = "Boss", FullName = "Mia Boss", WorkEmail = "mia.boss@example.test", HireDate = new DateOnly(2018, 1, 1) };
            manager.AssignTenant(tenant);
            var employee = new Employee { EmployeeNumber = "TL-1", FirstName = "Ada", LastName = "Rossi", FullName = "Ada Rossi", WorkEmail = "ada.rossi@example.test", HireDate = new DateOnly(2019, 1, 1), ManagerId = manager.Id };
            employee.AssignTenant(tenant);
            var other = new Employee { EmployeeNumber = "TL-2", FirstName = "Bob", LastName = "Verdi", FullName = "Bob Verdi", WorkEmail = "bob.verdi@example.test", HireDate = new DateOnly(2019, 1, 1) };
            other.AssignTenant(tenant);
            var inactive = new TrainingCourse { CourseCode = "OLD-1", Title = "Retired", IsActive = false };
            inactive.AssignTenant(tenant);
            var undated = new TrainingCourse { CourseCode = "NOEXP", Title = "Never expires", ValidityMonths = null };
            undated.AssignTenant(tenant);
            var orphan = new TrainingRecord { EmployeeId = employee.Id, CourseId = Guid.NewGuid(), EnrollmentNumber = "TRN-ORPHAN", AssignedDate = new DateOnly(2027, 1, 1) };
            orphan.AssignTenant(tenant);
            db.AddRange(plain, core, manager, employee, other, inactive, undated, orphan);
            await db.SaveChangesAsync();
            return new Staff(employee.Id, other.Id, manager.Id, inactive.Id, undated.Id, orphan.Id);
        });

    private sealed record Staff(Guid Employee, Guid Other, Guid Manager, Guid InactiveCourse, Guid UndatedCourse, Guid OrphanRecord);
}
