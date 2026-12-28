// <copyright file="HumanResourcesTimeReportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The time profiles, reports, history, exports, presence, meals, punch import and timesheets over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesTimeReportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Time = "/api/v1/hr/time";
    private const string Events = Time + "/events";
    private const string Employees = "/api/v1/hr/employees";
    private const string Timesheets = "/api/v1/hr/timesheets";
    private const string Week = "from=2020-06-01&to=2020-06-07";

    /// <summary>Everyone reads the own profile, managers save any profile, and the agreement is required for the other recordings.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profiles_AreReadByTheirOwner_AndSavedByManagers()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeProfiles");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var path = $"{Time}/profiles/{memberId}";

        using var own = await member.GetAtAsync(path);
        using var byOwner = await owner.GetAtAsync(path);
        using var foreign = await member.GetAtAsync($"{Time}/profiles/{world.Owner}");
        using var stranger = await owner.GetAtAsync($"{Time}/profiles/{Guid.NewGuid()}");
        using var memberSave = await member.PutAsJsonAsync(path, new { mode = "Detailed", legal_max_weekly_hours = 45, weekly_hours = 40, work_days_per_week = 5 });
        using var empty = await owner.PutAsJsonAsync(path, new { });
        using var unknown = await owner.PutAsJsonAsync($"{Time}/profiles/{Guid.NewGuid()}", new { mode = "Detailed", legal_max_weekly_hours = 45, weekly_hours = 40, work_days_per_week = 5 });
        using var noAgreement = await owner.PutAsJsonAsync(path, new { mode = "Simplified", legal_max_weekly_hours = 45, weekly_hours = 40, work_days_per_week = 5 });
        using var lowSalary = await owner.PutAsJsonAsync(path, new { mode = "Waived", agreement_date = "2027-01-01", agreement_valid_from = "2027-01-01", collective_agreement_reference = "CCL", annual_gross_salary = 100000, legal_max_weekly_hours = 45, weekly_hours = 40, work_days_per_week = 5 });

        var defaults = (await own.ReadJsonAsync()).GetProperty("data");
        Assert.False(defaults.GetProperty("is_configured").GetBoolean());
        Assert.Equal("Detailed", defaults.GetProperty("mode").GetString());
        Assert.Equal(45, defaults.GetProperty("legal_max_weekly_hours").GetInt32());
        Assert.Equal(42m, defaults.GetProperty("weekly_hours").AsDecimal());
        Assert.Equal(memberId.ToString(), defaults.GetProperty("employee_id").GetString());
        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberSave.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "mode", "legal_max_weekly_hours", "weekly_hours", "work_days_per_week" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var agreement = await noAgreement.ReadJsonAsync();
        foreach (var key in new[] { "agreement_date", "agreement_valid_from", "agreement_basis", "autonomy_percent" })
        {
            Assert.True(agreement.HasError(key), key);
        }

        Assert.True((await lowSalary.ReadJsonAsync()).HasError("annual_gross_salary"));

        var detailed = await SaveProfileAsync(owner, path, new { mode = "Detailed", legal_max_weekly_hours = 45, weekly_hours = 40, work_days_per_week = 5, canton = "ti", jurisdiction = "it", hire_date = "2020-01-01", reason = "First setup" });
        var simplified = await SaveProfileAsync(owner, path, new { mode = "Simplified", agreement_date = "2027-01-01", agreement_valid_from = "2027-01-01", agreement_valid_to = "2027-12-31", agreement_basis = "individual", autonomy_percent = 30, legal_max_weekly_hours = 50, weekly_hours = 38.5, work_days_per_week = 4, reason = "Agreement signed" });
        var waived = await SaveProfileAsync(owner, path, new { mode = "Waived", agreement_date = "2027-01-01", agreement_valid_from = "2027-01-01", collective_agreement_reference = "CCL 2027", annual_gross_salary = 150000.5, legal_max_weekly_hours = 45, weekly_hours = 40, work_days_per_week = 5 });
        using var reread = await member.GetAtAsync(path);

        Assert.True(detailed.GetProperty("is_configured").GetBoolean());
        Assert.Equal("TI", detailed.GetProperty("canton").GetString());
        Assert.Equal("IT", detailed.GetProperty("jurisdiction").GetString());
        Assert.Equal(40m, detailed.GetProperty("weekly_hours").AsDecimal());
        Assert.Equal("2020-01-01", detailed.GetProperty("hire_date").GetString());
        Assert.Equal("Simplified", simplified.GetProperty("mode").GetString());
        Assert.Equal("individual", simplified.GetProperty("agreement_basis").GetString());
        Assert.Equal(30, simplified.GetProperty("autonomy_percent").GetInt32());
        Assert.Equal(38.5m, simplified.GetProperty("weekly_hours").AsDecimal());
        Assert.Equal("TI", simplified.GetProperty("canton").GetString());
        Assert.True(waived.GetProperty("salary_threshold_met").GetBoolean());
        Assert.False(waived.TryGetProperty("annual_gross_salary", out _));
        Assert.Equal("CCL 2027", (await reread.ReadJsonAsync()).GetProperty("data").GetProperty("collective_agreement_reference").GetString());

        var history = await factory.InGlobalScopeAsync(db => db.Set<TimeAuditRecord>().IgnoreQueryFilters().Where(x => x.TenantId == world.Tenant && x.EntityType == "TimeRecordingProfile").OrderBy(x => x.OccurredAt).ThenBy(x => x.Id).ToListAsync());
        Assert.Equal(["Created", "Modified", "Modified"], history.Select(x => x.Action));
        Assert.Contains("\"mode\":\"Waived\"", history[2].AfterValues, StringComparison.Ordinal);
        Assert.DoesNotContain("150000", history[2].AfterValues, StringComparison.Ordinal);
        Assert.Contains("\"salary_threshold_met\":true", history[2].AfterValues, StringComparison.Ordinal);
        Assert.Equal("First setup", history[0].Reason);
        Assert.Null(history[0].BeforeValues);

        var stored = await factory.InGlobalScopeAsync(db => db.Set<TimeProfile>().IgnoreQueryFilters().SingleAsync(x => x.TenantId == world.Tenant && x.UserId == memberId));
        Assert.NotNull(stored.AnnualGrossSalaryProtected);
        Assert.DoesNotContain("150000", stored.AnnualGrossSalaryProtected, StringComparison.Ordinal);

        await SeedEmployeesAsync(world.Tenant, 50);
        using var large = await owner.PutAsJsonAsync(path, new { mode = "Simplified", agreement_date = "2027-01-01", agreement_valid_from = "2027-01-01", agreement_basis = "individual", autonomy_percent = 30, legal_max_weekly_hours = 45, weekly_hours = 40, work_days_per_week = 5 });
        using var collective = await owner.PutAsJsonAsync(path, new { mode = "Simplified", agreement_date = "2027-01-01", agreement_valid_from = "2027-01-01", agreement_basis = "collective", autonomy_percent = 30, legal_max_weekly_hours = 45, weekly_hours = 40, work_days_per_week = 5 });
        Assert.True((await large.ReadJsonAsync()).HasError("agreement_basis"));
        Assert.Equal(HttpStatusCode.OK, collective.StatusCode);
    }

    /// <summary>The report evaluates the days, the weeks and the holidays of a user, for the user or a manager.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Report_EvaluatesTheRecords()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeReport");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        await RecordWorkDayAsync(owner, memberId);
        _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-06-04 08:00", reason = "Forgot to clock", work_location = "remote" });
        _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "Out", occurred_at = "2020-06-04 16:00", reason = "Forgot to clock" });
        using var record = await member.PutAsJsonAsync($"{Time}/daily-records", new { date = "2020-06-05", worked_minutes = 300, work_location = "office" });

        using var byOwner = await owner.GetAtAsync($"{Time}/report?employee_id={memberId}&{Week}");
        using var own = await member.GetAtAsync($"{Time}/report?{Week}");
        using var foreign = await member.GetAtAsync($"{Time}/report?employee_id={world.Owner}&{Week}");
        using var stranger = await owner.GetAtAsync($"{Time}/report?employee_id={Guid.NewGuid()}&{Week}");
        using var missing = await member.GetAtAsync($"{Time}/report");
        using var tooLong = await member.GetAtAsync($"{Time}/report?from=2019-01-01&to=2020-06-07");
        using var badDate = await member.GetAtAsync($"{Time}/report?from=yesterday&to=2020-06-07");
        using var reversed = await member.GetAtAsync($"{Time}/report?from=2020-06-07&to=2020-06-01");

        Assert.Equal(HttpStatusCode.OK, record.StatusCode);
        var report = (await byOwner.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(memberId.ToString(), report.GetProperty("employee_id").GetString());
        Assert.Equal("Detailed", report.GetProperty("recording_mode").GetString());
        Assert.Equal("2020-06-01", report.GetProperty("from").GetString());
        var days = report.GetProperty("days");
        Assert.Equal(7, days.GetArrayLength());
        Assert.Equal("2020-06-01", days[0].GetProperty("date").GetString());
        Assert.Equal("Lunedì di Pentecoste", days[0].GetProperty("absence").GetString());
        Assert.Equal(0, days[0].GetProperty("target_minutes").GetInt32());
        Assert.Equal(510, days[1].GetProperty("worked_minutes").GetInt32());
        Assert.Equal(60, days[1].GetProperty("break_minutes").GetInt32());
        Assert.Equal(504, days[1].GetProperty("target_minutes").GetInt32());
        Assert.Equal("2020-06-02T08:00:00+02:00", days[1].GetProperty("first_in").GetString());
        Assert.Equal("2020-06-02T17:30:00+02:00", days[1].GetProperty("last_out").GetString());
        Assert.Equal(480, days[3].GetProperty("worked_minutes").GetInt32());
        Assert.Equal(1, report.GetProperty("weeks").GetArrayLength());
        Assert.Equal("2020-06-01", report.GetProperty("weeks")[0].GetProperty("week_start").GetString());
        Assert.Equal(990, report.GetProperty("worked_minutes").GetInt32());
        Assert.Equal(report.GetProperty("balance_minutes").GetInt32(), report.GetProperty("worked_minutes").GetInt32() + report.GetProperty("credited_minutes").GetInt32() - report.GetProperty("target_minutes").GetInt32());
        Assert.False(string.IsNullOrEmpty(report.GetProperty("balance").GetString()));
        var locations = report.GetProperty("work_location_days");
        Assert.Equal(3, locations.GetProperty("total_days").GetInt32());
        Assert.Equal(1, locations.GetProperty("remote").GetInt32());
        Assert.Equal(1, locations.GetProperty("office").GetInt32());
        Assert.Equal(1, locations.GetProperty("unspecified").GetInt32());
        Assert.Equal(1, locations.GetProperty("remote_work_days").GetInt32());
        Assert.Equal(990, (await own.ReadJsonAsync()).GetProperty("data").GetProperty("worked_minutes").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        var errors = await missing.ReadJsonAsync();
        Assert.True(errors.HasError("from"));
        Assert.True(errors.HasError("to"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("to"));
        Assert.True((await badDate.ReadJsonAsync()).HasError("from"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));

        var profile = new TimeProfile { UserId = memberId, Mode = "Simplified", WeeklyHours = 40m, WorkDaysPerWeek = 5, Canton = "ZH", HireDate = new DateOnly(2020, 6, 3), AgreementDate = new DateOnly(2020, 1, 1) };
        profile.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(profile);
            return await db.SaveChangesAsync();
        });
        using var simplified = await owner.GetAtAsync($"{Time}/report?employee_id={memberId}&{Week}");
        var days2 = (await simplified.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Simplified", days2.GetProperty("recording_mode").GetString());
        Assert.Equal(300, days2.GetProperty("days")[4].GetProperty("worked_minutes").GetInt32());
        Assert.Equal(0, days2.GetProperty("days")[1].GetProperty("target_minutes").GetInt32());
        Assert.Equal(480, days2.GetProperty("days")[3].GetProperty("target_minutes").GetInt32());
    }

    /// <summary>The history is listed for its owner and managers, and the hash chain is verified until a record is tampered with.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Audit_IsListed_AndTheChainIsVerified()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeAudit");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);

        using var emptyChain = await owner.GetAtAsync($"{Time}/verify-integrity");
        await RecordWorkDayAsync(owner, memberId);
        var ownEvent = await member.CreateAsync(Events, new { event_type = "In" });
        using var all = await owner.GetAtAsync($"{Time}/audit");
        using var ofMember = await owner.GetAtAsync($"{Time}/audit?employee_id={memberId}&per_page=2");
        using var own = await member.GetAtAsync($"{Time}/audit");
        using var foreign = await member.GetAtAsync($"{Time}/audit?employee_id={world.Owner}");
        using var future = await owner.GetAtAsync($"{Time}/audit?from=2999-01-01&to=2999-01-31");
        using var today = await owner.GetAtAsync($"{Time}/audit?from={Today()}&to={Today()}");
        using var badId = await owner.GetAtAsync($"{Time}/audit?employee_id=nonsense");
        using var reversed = await owner.GetAtAsync($"{Time}/audit?from=2020-06-02&to=2020-06-01");
        using var verified = await owner.GetAtAsync($"{Time}/verify-integrity");
        using var memberVerify = await member.GetAtAsync($"{Time}/verify-integrity");

        Assert.Equal(0, (await emptyChain.ReadJsonAsync()).GetProperty("data").GetProperty("entries_checked").GetInt32());
        var everything = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5, everything.GetArrayLength());
        Assert.Equal(ownEvent.Id(), everything[0].GetProperty("entity_id").GetString());
        Assert.Equal("TimeClockEvent", everything[0].GetProperty("entity_type").GetString());
        Assert.Equal("Created", everything[0].GetProperty("action").GetString());
        Assert.Equal(JsonValueKind.Null, everything[0].GetProperty("before").ValueKind);
        Assert.Equal("In", everything[0].GetProperty("after").GetProperty("event_type").GetString());
        Assert.Equal(64, everything[0].GetProperty("record_hash").GetString()!.Length);
        Assert.Matches(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\+0[12]:00$", everything[0].GetProperty("occurred_at").GetString());
        Assert.Equal(world.Owner.ToString(), everything[1].GetProperty("actor_id").GetString());
        Assert.Equal("Forgot to clock", everything[1].GetProperty("reason").GetString());
        Assert.Equal(2, (await ofMember.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(5, (await own.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(0, (await future.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(5, (await today.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        var result = (await verified.ReadJsonAsync()).GetProperty("data");
        Assert.True(result.GetProperty("verified").GetBoolean());
        Assert.Equal(5, result.GetProperty("entries_checked").GetInt32());
        Assert.Equal(JsonValueKind.Null, result.GetProperty("broken_at_id").ValueKind);
        Assert.Equal(HttpStatusCode.Forbidden, memberVerify.StatusCode);

        var chain = await factory.InGlobalScopeAsync(db => db.Set<TimeAuditRecord>().IgnoreQueryFilters().Where(x => x.TenantId == world.Tenant).OrderBy(x => x.OccurredAt).ThenBy(x => x.Id).ToListAsync());
        var tampered = chain[2].Id;
        _ = await factory.InGlobalScopeAsync(db => db.Set<TimeAuditRecord>().IgnoreQueryFilters().Where(x => x.Id == tampered).ExecuteUpdateAsync(s => s.SetProperty(x => x.AfterValues, /*lang=json,strict*/ "{\"event_type\":\"Out\"}")));
        using var broken = await owner.GetAtAsync($"{Time}/verify-integrity");
        var failure = (await broken.ReadJsonAsync()).GetProperty("data");
        Assert.False(failure.GetProperty("verified").GetBoolean());
        Assert.Equal(2, failure.GetProperty("entries_checked").GetInt32());
        Assert.Equal(tampered.ToString(), failure.GetProperty("broken_at_id").GetString());
    }

    /// <summary>The alerts follow the Italian and the Swiss rules, and the exports carry the daily records of the period.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ComplianceAlerts_AndExports_FollowTheJurisdiction()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeCompliance");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-06-02 08:00", reason = "Forgot to clock" });
        _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "Out", occurred_at = "2020-06-02 22:00", reason = "Forgot to clock" });
        _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-06-03 06:00", reason = "Forgot to clock" });
        _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "Out", occurred_at = "2020-06-03 15:00", reason = "Forgot to clock" });
        var heavy = new DailyTimeRecord { UserId = memberId, WorkDate = new DateOnly(2020, 6, 2), WorkedMinutes = 600, BreakMinutes = 10, QualifyingBreakMinutes = 0, StartTime = new DateTime(2020, 6, 2, 6, 0, 0, DateTimeKind.Utc), EndTime = new DateTime(2020, 6, 2, 16, 30, 0, DateTimeKind.Utc), Note = "=1+1", WorkLocation = "office" };
        var outside = new DailyTimeRecord { UserId = memberId, WorkDate = new DateOnly(2020, 7, 1), WorkedMinutes = 480 };
        var ownerDay = new DailyTimeRecord { UserId = world.Owner, WorkDate = new DateOnly(2020, 6, 3), WorkedMinutes = 90 };
        foreach (var row in new[] { heavy, outside, ownerDay })
        {
            row.AssignTenant(world.Tenant);
        }

        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.AddRange(heavy, outside, ownerDay);
            return await db.SaveChangesAsync();
        });

        using var italy = await owner.GetAtAsync($"{Time}/compliance-alerts?employee_id={memberId}&{Week}&jurisdiction=it");
        using var switzerland = await owner.GetAtAsync($"{Time}/compliance-alerts?employee_id={memberId}&{Week}");
        using var quiet = await owner.GetAtAsync($"{Time}/compliance-alerts?{Week}");
        using var denied = await member.GetAtAsync($"{Time}/compliance-alerts?{Week}");
        using var missing = await owner.GetAtAsync($"{Time}/compliance-alerts");
        using var wrong = await owner.GetAtAsync($"{Time}/compliance-alerts?{Week}&jurisdiction=FR");

        var rest = (await italy.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, rest.GetArrayLength());
        Assert.Equal("rest_11h", rest[0].GetProperty("type").GetString());
        Assert.Equal("2020-06-03", rest[0].GetProperty("date").GetString());
        Assert.Equal(8m, rest[0].GetProperty("actual_hours").AsDecimal());
        Assert.Equal(11m, rest[0].GetProperty("limit_hours").AsDecimal());
        Assert.Equal(memberId.ToString(), rest[0].GetProperty("user_id").GetString());
        Assert.Equal(["break_missing", "qualifying_break_missing"], (await switzerland.ReadJsonAsync()).Strings("type"));
        Assert.Equal(0, (await quiet.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("from"));
        Assert.True((await wrong.ReadJsonAsync()).HasError("jurisdiction"));

        using var lul = await owner.GetAtAsync($"{Time}/export?{Week}&format=lul_csv&jurisdiction=IT");
        using var seco = await owner.GetAtAsync($"{Time}/export?employee_id={memberId}&{Week}&format=seco_csv&jurisdiction=CH");
        var lulBytes = await lul.Content.ReadAsByteArrayAsync();
        var secoBytes = await seco.Content.ReadAsByteArrayAsync();
        var lulText = Encoding.UTF8.GetString(lulBytes);
        var secoText = Encoding.UTF8.GetString(secoBytes);

        Assert.Equal(HttpStatusCode.OK, lul.StatusCode);
        Assert.Equal("text/csv", lul.Content.Headers.ContentType!.MediaType);
        Assert.Equal("lul_2020-06-01_2020-06-07.csv", lul.Content.Headers.ContentDisposition!.FileName!.Trim('"'));
        Assert.NotEqual(0xEF, lulBytes[0]);
        Assert.StartsWith("MATRICOLA;COGNOME_NOME;DATA;ORA_INIZIO;ORA_FINE;ORE_LAVORATE;TIPO;NOTE;LUOGO_LAVORO\r\n", lulText, StringComparison.Ordinal);
        Assert.Contains(";02/06/2020;08:00;18:30;10,00;ORD;'=1+1;office\r\n", lulText, StringComparison.Ordinal);
        Assert.Contains(";03/06/2020;;;1,50;ORD;;\r\n", lulText, StringComparison.Ordinal);
        Assert.DoesNotContain("01/07/2020", lulText, StringComparison.Ordinal);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, secoBytes[..3]);
        Assert.Equal("seco_2020-06-01_2020-06-07.csv", seco.Content.Headers.ContentDisposition!.FileName!.Trim('"'));
        Assert.Contains("Mitarbeiter-Nr;Name;Datum;Arbeitsbeginn;Arbeitsende;Pausen-Min;Arbeitszeit-Min;Nachtarbeit;Bemerkung;Arbeitsort", secoText, StringComparison.Ordinal);
        Assert.Contains($"{memberId};", secoText, StringComparison.Ordinal);
        Assert.DoesNotContain(world.Owner.ToString(), secoText, StringComparison.Ordinal);
        Assert.Contains(";02.06.2020;08:00;18:30;30;600;N;'=1+1;office\r\n", secoText, StringComparison.Ordinal);

        var profile = new TimeProfile { UserId = memberId, IsRegularNightWorker = true };
        profile.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(profile);
            return await db.SaveChangesAsync();
        });
        using var night = await owner.GetAtAsync($"{Time}/export?employee_id={memberId}&{Week}&format=seco_csv&jurisdiction=CH");
        Assert.Contains(";600;J;", await night.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        using var memberExport = await member.GetAtAsync($"{Time}/export?{Week}&format=lul_csv&jurisdiction=IT");
        using var badFormat = await owner.GetAtAsync($"{Time}/export?{Week}&format=pdf&jurisdiction=FR");
        using var noFormat = await owner.GetAtAsync($"{Time}/export?{Week}");
        using var stranger = await owner.GetAtAsync($"{Time}/export?employee_id={Guid.NewGuid()}&{Week}&format=lul_csv&jurisdiction=IT");
        Assert.Equal(HttpStatusCode.Forbidden, memberExport.StatusCode);
        var invalid = await badFormat.ReadJsonAsync();
        Assert.True(invalid.HasError("format"));
        Assert.True(invalid.HasError("jurisdiction"));
        Assert.True((await noFormat.ReadJsonAsync()).HasError("format"));
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
    }

    /// <summary>Presence shows who is in, and the payroll view keeps the recorded minutes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Presence_AndPayrollView_ReadTheRecords()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimePresence");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);

        using var nobody = await owner.GetAtAsync($"{Time}/presence");
        _ = await member.CreateAsync(Events, new { event_type = "In" });
        using var working = await owner.GetAtAsync($"{Time}/presence");
        _ = await member.CreateAsync(Events, new { event_type = "BreakStart" });
        using var onBreak = await owner.GetAtAsync($"{Time}/presence");
        using var denied = await member.GetAtAsync($"{Time}/presence");
        _ = await member.CreateAsync(Events, new { event_type = "BreakEnd" });
        _ = await member.CreateAsync(Events, new { event_type = "Out" });
        using var gone = await owner.GetAtAsync($"{Time}/presence");

        Assert.Equal(0, (await nobody.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var present = (await working.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, present.GetArrayLength());
        Assert.Equal(memberId.ToString(), present[0].GetProperty("employee_id").GetString());
        Assert.Equal("working", present[0].GetProperty("state").GetString());
        Assert.Equal("web", present[0].GetProperty("source").GetString());
        Assert.Matches(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\+0[12]:00$", present[0].GetProperty("since").GetString());
        Assert.False(string.IsNullOrEmpty(present[0].GetProperty("employee_name").GetString()));
        Assert.Equal("on_break", (await onBreak.ReadJsonAsync()).GetProperty("data")[0].GetProperty("state").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(0, (await gone.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        await RecordWorkDayAsync(owner, memberId);
        var profile = new TimeProfile { UserId = memberId, IsRegularNightWorker = true };
        profile.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(profile);
            return await db.SaveChangesAsync();
        });
        using var view = await owner.GetAtAsync($"{Time}/payroll-view?employee_id={memberId}&{Week}");
        using var own = await member.GetAtAsync($"{Time}/payroll-view?{Week}");
        using var foreign = await member.GetAtAsync($"{Time}/payroll-view?employee_id={world.Owner}&{Week}");
        using var stranger = await owner.GetAtAsync($"{Time}/payroll-view?employee_id={Guid.NewGuid()}&{Week}");
        using var missing = await owner.GetAtAsync($"{Time}/payroll-view");

        var payroll = (await view.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(7, payroll.GetProperty("days").GetArrayLength());
        Assert.Equal("2020-06-02", payroll.GetProperty("days")[1].GetProperty("date").GetString());
        Assert.Equal(510, payroll.GetProperty("days")[1].GetProperty("recorded_minutes").GetInt32());
        Assert.Equal(510, payroll.GetProperty("days")[1].GetProperty("payroll_minutes").GetInt32());
        Assert.Equal(0, payroll.GetProperty("days")[1].GetProperty("adjustment_minutes").GetInt32());
        Assert.Equal("0", payroll.GetProperty("days")[1].GetProperty("daily_allowance_amount").GetString());
        var totals = payroll.GetProperty("totals");
        Assert.Equal(510, totals.GetProperty("recorded_minutes").GetInt32());
        Assert.Equal(510, totals.GetProperty("payroll_minutes").GetInt32());
        Assert.True(totals.GetProperty("is_regular_night_worker").GetBoolean());
        Assert.Equal("none", totals.GetProperty("night_compensation_mode").GetString());
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("from"));
    }

    /// <summary>A meal is booked once per user, day and kind; booking for others or in the past is for managers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MealBookings_AreBookedOnce_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimeMeals");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var path = $"{Time}/meal-bookings";

        var lunch = await member.CreateAsync(path, new { meal_type = "lunch", note = "Vegetarian" });
        var again = await member.CreateAsync(path, new { meal_type = "lunch", note = "Other note" });
        var dinner = await owner.CreateAsync(path, new { employee_id = memberId, meal_type = "dinner", occurred_at = "2020-06-02 19:00", source = "manual" });
        using var memberForOwner = await member.PostAsJsonAsync(path, new { employee_id = world.Owner, meal_type = "lunch" });
        using var memberInThePast = await member.PostAsJsonAsync(path, new { meal_type = "lunch", occurred_at = "2020-06-02 12:00" });
        using var stranger = await owner.PostAsJsonAsync(path, new { employee_id = Guid.NewGuid(), meal_type = "lunch" });
        using var empty = await member.PostAsJsonAsync(path, new { });
        using var invalid = await owner.PostAsJsonAsync(path, new { meal_type = "lunch", occurred_at = "2999-01-01 12:00", source = "pigeon", note = new string('n', 1001) });

        using var june = await member.GetAtAsync($"{path}?{Week}");
        using var recent = await member.GetAtAsync($"{path}?from={Yesterday()}&to={Today()}");
        using var ofMember = await owner.GetAtAsync($"{path}?employee_id={memberId}&from=2020-06-01&to=2020-06-30");
        using var foreign = await member.GetAtAsync($"{path}?employee_id={world.Owner}&{Week}");
        using var missing = await member.GetAtAsync(path);

        Assert.Equal("lunch", lunch.GetProperty("meal_type").GetString());
        Assert.Equal("web", lunch.GetProperty("source").GetString());
        Assert.Equal("Vegetarian", lunch.GetProperty("note").GetString());
        Assert.Equal(memberId.ToString(), lunch.GetProperty("employee_id").GetString());
        Assert.Equal(lunch.Id(), again.Id());
        Assert.Equal("Vegetarian", again.GetProperty("note").GetString());
        Assert.Equal("2020-06-02", dinner.GetProperty("meal_date").GetString());
        Assert.Equal("manual", dinner.GetProperty("source").GetString());
        Assert.Equal("2020-06-02T19:00:00+02:00", dinner.GetProperty("occurred_at").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, memberForOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberInThePast.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("meal_type"));
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "occurred_at", "source", "note" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal([dinner.Id()], (await june.ReadJsonAsync()).Strings("id"));
        Assert.Equal([lunch.Id()], (await recent.ReadJsonAsync()).Strings("id"));
        Assert.Equal([dinner.Id()], (await ofMember.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("from"));
        var stored = await factory.InGlobalScopeAsync(db => db.Set<MealBooking>().IgnoreQueryFilters().CountAsync(x => x.TenantId == world.Tenant));
        Assert.Equal(2, stored);
    }

    /// <summary>Punches from a reader become clock events and meals once, and the unknown or invalid ones are rejected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Punches_AreImportedOnce_AndRejectedWhenInvalid()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimePunches");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var badge = new TimeBadge { UserId = memberId, BadgeCode = "BADGE-1" };
        var retired = new TimeBadge { UserId = memberId, BadgeCode = "OLD", IsActive = false };
        var closed = new TimePeriodClosing { Year = 2020, Month = 3, ClosedAt = DateTime.UtcNow };
        badge.AssignTenant(world.Tenant);
        retired.AssignTenant(world.Tenant);
        closed.AssignTenant(world.Tenant);

        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.AddRange(badge, retired, closed);
            return await db.SaveChangesAsync();
        });
        var punches = new object[]
        {
            new { external_id = "p1", badge_code = "BADGE-1", occurred_at = "2020-06-02 08:00", punch_type = "In" },
            new { external_id = "p2", employee_id = memberId, occurred_at = "2020-06-02 12:00", punch_type = "Out" },
            new { external_id = "p3", badge_code = "NOPE", occurred_at = "2020-06-02 08:00", punch_type = "In" },
            new { external_id = "p4", badge_code = "OLD", occurred_at = "2020-06-02 08:00", punch_type = "In" },
            new { external_id = "p5", employee_id = Guid.NewGuid(), occurred_at = "2020-06-02 08:00", punch_type = "In" },
            new { external_id = "p6", badge_code = "BADGE-1", occurred_at = "2999-01-01 08:00", punch_type = "In" },
            new { external_id = "p7", badge_code = "BADGE-1", occurred_at = "2020-06-02 12:30", punch_type = "Meal", meal_type = "lunch" },
            new { external_id = "p8", badge_code = "BADGE-1", occurred_at = "2020-06-02 13:00", punch_type = "Meal" },
            new { external_id = "p9", badge_code = "BADGE-1", occurred_at = "2020-03-02 08:00", punch_type = "In" },
            new { external_id = "p1", badge_code = "BADGE-1", occurred_at = "2020-06-02 08:00", punch_type = "In" },
        };

        using var first = await owner.PostAsJsonAsync($"{Time}/punches/import", new { reader_id = "door-1", source = "badge", punches });
        using var second = await owner.PostAsJsonAsync($"{Time}/punches/import", new { reader_id = "door-1", punches });
        using var otherReader = await owner.PostAsJsonAsync($"{Time}/punches/import", new { reader_id = "door-2", punches = new object[] { new { external_id = "p1", badge_code = "BADGE-1", occurred_at = "2020-06-02 14:00", punch_type = "In" } } });
        using var denied = await member.PostAsJsonAsync($"{Time}/punches/import", new { reader_id = "door-1", punches });
        using var empty = await owner.PostAsJsonAsync($"{Time}/punches/import", new { });
        using var none = await owner.PostAsJsonAsync($"{Time}/punches/import", new { reader_id = "door-1", punches = Array.Empty<object>() });
        using var notAnArray = await owner.PostAsJsonAsync($"{Time}/punches/import", new { reader_id = "door-1", punches = "all" });
        using var broken = await owner.PostAsJsonAsync($"{Time}/punches/import", new { reader_id = "door-1", source = "web", punches = new object[] { new { external_id = "ok", badge_code = "BADGE-1", occurred_at = "2020-06-02 08:00", punch_type = "In" }, new { occurred_at = "soon", punch_type = "Nap", employee_id = "nope" }, "text" } });
        using var events = await owner.GetAtAsync($"{Events}?employee_id={memberId}&from=2020-06-01&to=2020-06-30");
        using var meals = await owner.GetAtAsync($"{Time}/meal-bookings?employee_id={memberId}&from=2020-06-01&to=2020-06-30");

        var result = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(4, result.GetProperty("accepted").GetInt32());
        Assert.Equal(1, result.GetProperty("duplicates").GetInt32());
        var rejected = result.GetProperty("rejected").EnumerateArray().ToDictionary(x => x.GetProperty("external_id").GetString()!, x => x.GetProperty("reason").GetString()!);
        Assert.Equal(["p3", "p4", "p5", "p6", "p9"], rejected.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("Unknown badge or employee.", rejected["p3"]);
        Assert.Equal("Punch in the future.", rejected["p6"]);
        Assert.Contains("closed", rejected["p9"], StringComparison.Ordinal);
        var again = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, again.GetProperty("accepted").GetInt32());
        Assert.Equal(5, again.GetProperty("duplicates").GetInt32());
        Assert.Equal(5, again.GetProperty("rejected").GetArrayLength());
        Assert.Equal(1, (await otherReader.ReadJsonAsync()).GetProperty("data").GetProperty("accepted").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var errors = await empty.ReadJsonAsync();
        Assert.True(errors.HasError("reader_id"));
        Assert.True(errors.HasError("punches"));
        Assert.True((await none.ReadJsonAsync()).HasError("punches"));
        Assert.True((await notAnArray.ReadJsonAsync()).HasError("punches"));
        var fields = await broken.ReadJsonAsync();
        foreach (var key in new[] { "source", "punches.1.external_id", "punches.1.employee_id", "punches.1.occurred_at", "punches.1.punch_type", "punches.2.external_id" })
        {
            Assert.True(fields.HasError(key), key);
        }

        var listed = (await events.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(["In", "Out", "In"], listed.Select(x => x.GetProperty("event_type").GetString()));
        Assert.Equal(["badge", "badge", "terminal"], listed.Select(x => x.GetProperty("source").GetString()));
        Assert.Equal(1, (await meals.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var imports = await factory.InGlobalScopeAsync(db => db.Set<PunchImport>().IgnoreQueryFilters().CountAsync(x => x.TenantId == world.Tenant));
        Assert.Equal(5, imports);
    }

    /// <summary>A timesheet costs its hours at the hourly cost of the employee, and is approved once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Timesheets_AreSubmittedCostedAndApproved()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTimesheets");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var hired = await owner.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = "ada-timesheet@example.test", base_annual_salary = 52000, weekly_hours = 40, hire_date = "2026-01-01" });
        var rate = hired.GetProperty("hourly_cost_rate").AsDecimal();
        var project = Guid.NewGuid();
        var free = new Employee { EmployeeNumber = "T-2", FirstName = "Bob", LastName = "Verdi", FullName = "Bob Verdi", WorkEmail = "bob-timesheet@example.test" };
        var contract = new EmploymentContract { EmployeeId = free.Id, ContractNumber = "C-T2", ContractType = "permanent", JobTitle = "Engineer", Currency = "CHF", Status = "active", StartDate = new DateOnly(2020, 1, 1), LoadedHourlyCost = 50m, HourlyRate = 30m };
        var lapsed = new EmploymentContract { EmployeeId = free.Id, ContractNumber = "C-T2-OLD", ContractType = "permanent", JobTitle = "Engineer", Currency = "CHF", Status = "active", StartDate = new DateOnly(2010, 1, 1), EndDate = new DateOnly(2019, 12, 31), LoadedHourlyCost = 99m };
        var cheap = new Employee { EmployeeNumber = "T-3", FirstName = "Cy", LastName = "Neri", FullName = "Cy Neri", WorkEmail = "cy-timesheet@example.test" };
        var plain = new EmploymentContract { EmployeeId = cheap.Id, ContractNumber = "C-T3", ContractType = "permanent", JobTitle = "Engineer", Currency = "CHF", Status = "active", StartDate = new DateOnly(2020, 1, 1), HourlyRate = 30m };
        var nobody = new Employee { EmployeeNumber = "T-4", FirstName = "Di", LastName = "Gialli", FullName = "Di Gialli", WorkEmail = "di-timesheet@example.test" };
        foreach (var employee in new[] { free, cheap, nobody })
        {
            employee.AssignTenant(world.Tenant);
        }

        foreach (var agreement in new[] { contract, lapsed, plain })
        {
            agreement.AssignTenant(world.Tenant);
        }

        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.AddRange(free, contract, lapsed, cheap, plain, nobody);
            return await db.SaveChangesAsync();
        });

        var first = await owner.CreateAsync(Timesheets, new { employee_id = hired.Id(), work_date = "2027-03-09", regular_hours = 8, overtime_hours = 2, project_id = project, description = "Sprint" });
        var billable = await owner.CreateAsync(Timesheets, new { employee_id = hired.Id(), work_date = "2027-03-10", regular_hours = 8, billable_hours = 6 });
        var viaContract = await owner.CreateAsync(Timesheets, new { employee_id = free.Id, work_date = "2027-03-10", regular_hours = 4, overtime_hours = 1.5 });
        var viaRate = await owner.CreateAsync(Timesheets, new { employee_id = cheap.Id, work_date = "2027-03-10", regular_hours = 1 });
        var unpaid = await owner.CreateAsync(Timesheets, new { employee_id = nobody.Id, work_date = "2027-03-10", regular_hours = 1 });
        using var empty = await owner.PostAsJsonAsync(Timesheets, new { });
        using var invalid = await owner.PostAsJsonAsync(Timesheets, new { employee_id = hired.Id(), work_date = "2027-03-10", regular_hours = 25, overtime_hours = -1, billable_hours = 30, description = new string('d', 1001) });
        using var unknown = await owner.PostAsJsonAsync(Timesheets, new { employee_id = Guid.NewGuid(), work_date = "2027-03-10", regular_hours = 1 });
        using var denied = await reader.PostAsJsonAsync(Timesheets, new { employee_id = hired.Id(), work_date = "2027-03-10", regular_hours = 1 });
        using var listed = await owner.GetAtAsync(Timesheets);
        using var readable = await reader.GetAtAsync(Timesheets);

        Assert.StartsWith(string.Create(CultureInfo.InvariantCulture, $"TS-{DateTime.UtcNow:yyyyMMdd}-"), first.GetProperty("timesheet_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("submitted", first.GetProperty("status").GetString());
        Assert.Equal(10m, first.GetProperty("total_hours").AsDecimal());
        Assert.Equal(10m, first.GetProperty("billable_hours").AsDecimal());
        Assert.Equal(rate, first.GetProperty("hourly_cost_rate").AsDecimal());
        Assert.Equal(Math.Round(10m * rate, 2, MidpointRounding.AwayFromZero), first.GetProperty("total_labor_cost").AsDecimal());
        Assert.Equal("Ada Rossi", first.GetProperty("employee_name").GetString());
        Assert.Equal(project.ToString(), first.GetProperty("project_id").GetString());
        Assert.Equal("2027-03-09", first.GetProperty("work_date").GetString());
        Assert.Equal(6m, billable.GetProperty("billable_hours").AsDecimal());
        Assert.Equal(50m, viaContract.GetProperty("hourly_cost_rate").AsDecimal());
        Assert.Equal(275m, viaContract.GetProperty("total_labor_cost").AsDecimal());
        Assert.Equal(30m, viaRate.GetProperty("hourly_cost_rate").AsDecimal());
        Assert.Equal(0m, unpaid.GetProperty("hourly_cost_rate").AsDecimal());
        Assert.Equal(0m, unpaid.GetProperty("total_labor_cost").AsDecimal());
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "work_date", "regular_hours" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "regular_hours", "overtime_hours", "billable_hours", "description" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(5, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, readable.StatusCode);

        using var approved = await owner.PostAtAsync($"{Timesheets}/{first.Id()}/approve");
        using var approvedAgain = await owner.PostAtAsync($"{Timesheets}/{first.Id()}/approve");
        using var missing = await owner.PostAtAsync($"{Timesheets}/{Guid.NewGuid()}/approve");
        using var readerApprove = await reader.PostAtAsync($"{Timesheets}/{billable.Id()}/approve");
        var done = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", done.GetProperty("status").GetString());
        Assert.Equal("approved", (await approvedAgain.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerApprove.StatusCode);
        var stored = await factory.InGlobalScopeAsync(db => db.Set<Timesheet>().IgnoreQueryFilters().SingleAsync(x => x.Id == Guid.Parse(first.Id())));
        Assert.Equal(world.Owner, stored.ApprovedByUserId);
        Assert.NotNull(stored.ApprovedAt);
        Assert.False(stored.IsLocked);
    }

    private static string Today() => LocalNow().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Yesterday() => LocalNow().AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static DateTime LocalNow() => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Europe/Zurich");

    private static async Task<JsonElement> SaveProfileAsync(HttpClient client, string path, object body)
    {
        using var response = await client.PutAsJsonAsync(path, body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task RecordWorkDayAsync(HttpClient owner, Guid memberId)
    {
        foreach (var (type, at) in new[] { ("In", "2020-06-02 08:00"), ("BreakStart", "2020-06-02 12:00"), ("BreakEnd", "2020-06-02 13:00"), ("Out", "2020-06-02 17:30") })
        {
            _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = type, occurred_at = at, reason = "Forgot to clock" });
        }
    }

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);

    private async Task SeedEmployeesAsync(Guid tenant, int count)
    {
        var rows = Enumerable.Range(1, count)
            .Select(index => new Employee { EmployeeNumber = $"BULK-{index.ToString(CultureInfo.InvariantCulture)}", FirstName = "Bulk", LastName = $"Worker{index.ToString(CultureInfo.InvariantCulture)}", FullName = $"Bulk Worker{index.ToString(CultureInfo.InvariantCulture)}", WorkEmail = $"bulk{index.ToString(CultureInfo.InvariantCulture)}@example.test" })
            .ToList();
        foreach (var row in rows)
        {
            row.AssignTenant(tenant);
        }

        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.AddRange(rows);
            return await db.SaveChangesAsync();
        });
    }
}
