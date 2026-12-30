// <copyright file="ShiftPlanningPeriodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ShiftPlanning;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ShiftPlanningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The roster periods of the planner over HTTP: listing, generating, the matrix, publishing and locking.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ShiftPlanningPeriodsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Periods = Roster + "/periods";

    /// <summary>The periods are listed latest first and filtered by type and window; the query is validated and only planners may read.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Periods_AreListed_Filtered_AndProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsList");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var all = await owner.GetAtAsync(Periods);
        var rows = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(5, rows.GetArrayLength());
        Assert.Equal(seed.Locked.ToString(), rows[0].Id());
        Assert.Equal("locked", rows[0].GetProperty("status").GetString());
        Assert.Equal("weekly", rows[0].GetProperty("period_type").GetString());
        Assert.Equal("CH", rows[0].GetProperty("jurisdiction").GetString());
        Assert.Equal("2098-03-17", rows[0].GetProperty("start_date").GetString());
        Assert.Equal("2098-03-23", rows[0].GetProperty("end_date").GetString());
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("published_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("location_or_department_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("production_line_id").ValueKind);

        using var monthly = await owner.GetAtAsync($"{Periods}?period_type=monthly");
        using var window = await owner.GetAtAsync($"{Periods}?period_type=weekly&from=2098-03-10&to=2098-03-12");
        using var after = await owner.GetAtAsync($"{Periods}?from=2098-03-18");
        using var before = await owner.GetAtAsync($"{Periods}?to=2020-01-06");
        Assert.Equal(0, (await monthly.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(seed.Published.ToString(), Assert.Single((await window.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        Assert.Equal(seed.Locked.ToString(), Assert.Single((await after.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        Assert.Equal(seed.Past.ToString(), Assert.Single((await before.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());

        using var badType = await owner.GetAtAsync($"{Periods}?period_type=yearly");
        using var badWindow = await owner.GetAtAsync($"{Periods}?from=2098-03-12&to=2098-03-01");
        using var badDate = await owner.GetAtAsync($"{Periods}?from=12/03/2098");
        Assert.True((await badType.ReadJsonAsync()).HasError("period_type"));
        Assert.True((await badWindow.ReadJsonAsync()).HasError("to"));
        Assert.True((await badDate.ReadJsonAsync()).HasError("from"));
        using var byMember = await member.GetAtAsync(Periods);
        using var byReader = await reader.GetAtAsync(Periods);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
    }

    /// <summary>A 5x2 pattern lays the team over the week; the open shifts are added per day; the matrix shows hours, cost and coverage.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_FromAPattern_FillsTheWeek_AndTheMatrixShowsIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsPattern");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync($"{Periods}/generate", new
        {
            period_type = "weekly",
            start_date = "2098-02-03",
            jurisdiction = "CH",
            pattern = "5x2",
            employee_ids = new[] { seed.Ada, seed.Bob },
            shift_template_ids = new[] { seed.Early, seed.Late },
            open_slots = new Dictionary<string, int> { [seed.Early.ToString()] = 1, [Guid.NewGuid().ToString()] = 2 },
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var period = data.GetProperty("period");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(17, data.GetProperty("created").GetInt32());
        Assert.Equal(7, data.GetProperty("open").GetInt32());
        Assert.Equal(0, data.GetProperty("blocking").GetInt32());
        Assert.Equal("draft", period.GetProperty("status").GetString());
        Assert.Equal("weekly", period.GetProperty("period_type").GetString());
        Assert.Equal("CH", period.GetProperty("jurisdiction").GetString());
        Assert.Equal("2098-02-03", period.GetProperty("start_date").GetString());
        Assert.Equal("2098-02-09", period.GetProperty("end_date").GetString());
        var periodId = Guid.Parse(period.Id());
        Assert.Equal(17, await factory.CountShiftsAsync(periodId));

        using var matrixResponse = await owner.GetAtAsync($"{Periods}/{periodId}/matrix");
        var matrix = (await matrixResponse.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, matrixResponse.StatusCode);
        Assert.Equal("employee", matrix.GetProperty("group_by").GetString());
        Assert.Equal(7, matrix.GetProperty("days").GetArrayLength());
        Assert.Equal("2098-02-03", matrix.GetProperty("days")[0].GetString());
        Assert.Equal(periodId.ToString(), matrix.GetProperty("period").Id());
        var rows = matrix.GetProperty("rows");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("Ada Rossi", rows[0].GetProperty("employee_name").GetString());
        Assert.Equal(seed.Ada.ToString(), rows[0].GetProperty("employee_id").GetString());
        Assert.Equal(2250, rows[0].GetProperty("scheduled_minutes").GetInt32());
        Assert.Equal(2400, rows[0].GetProperty("contract_minutes").GetInt32());
        Assert.Equal(93.8m, rows[0].GetProperty("utilisation_percent").GetDecimal());
        Assert.Equal(750m, rows[0].GetProperty("labor_cost").GetDecimal());
        Assert.Equal(5, rows[0].GetProperty("cells").EnumerateObject().Count());
        Assert.Equal("Bob Verdi", rows[1].GetProperty("employee_name").GetString());
        Assert.Equal(7, matrix.GetProperty("open_shifts").GetArrayLength());
        Assert.True(matrix.GetProperty("open_shifts")[0].GetProperty("is_open").GetBoolean());

        var totals = matrix.GetProperty("totals");
        Assert.Equal(1500m, totals.GetProperty("labor_cost").GetDecimal());
        Assert.Equal(4500, totals.GetProperty("scheduled_minutes").GetInt32());
        Assert.Equal(7, totals.GetProperty("open_shifts").GetInt32());
        Assert.Equal(0, totals.GetProperty("blocking_issues").GetInt32());
        Assert.Equal(300m, totals.GetProperty("labor_cost_by_day").GetProperty("2098-02-03").GetDecimal());
        Assert.Equal(0m, totals.GetProperty("labor_cost_by_day").GetProperty("2098-02-08").GetDecimal());

        var coverage = matrix.GetProperty("coverage").EnumerateArray().ToList();
        Assert.Equal(12, coverage.Count);
        var weekdayEarly = coverage.First(c => string.Equals(c.GetProperty("date").GetString(), "2098-02-03", StringComparison.Ordinal) && string.Equals(c.GetProperty("shift_template_id").GetString(), seed.Early.ToString(), StringComparison.Ordinal));
        Assert.Equal(1, weekdayEarly.GetProperty("assigned").GetInt32());
        Assert.Equal(1, weekdayEarly.GetProperty("open").GetInt32());
        Assert.Equal(0.5m, weekdayEarly.GetProperty("coverage_ratio").GetDecimal());
        Assert.Equal("low", weekdayEarly.GetProperty("level").GetString());
        var weekdayLate = coverage.First(c => string.Equals(c.GetProperty("date").GetString(), "2098-02-03", StringComparison.Ordinal) && string.Equals(c.GetProperty("shift_template_id").GetString(), seed.Late.ToString(), StringComparison.Ordinal));
        Assert.Equal("ok", weekdayLate.GetProperty("level").GetString());
        var weekendEarly = coverage.First(c => string.Equals(c.GetProperty("date").GetString(), "2098-02-08", StringComparison.Ordinal));
        Assert.Equal("critical", weekendEarly.GetProperty("level").GetString());
        Assert.Equal(0m, weekendEarly.GetProperty("coverage_ratio").GetDecimal());

        using var byRoleResponse = await owner.GetAtAsync($"{Periods}/{periodId}/matrix?group_by=role");
        var byRole = (await byRoleResponse.ReadJsonAsync()).GetProperty("data");
        var roleRow = Assert.Single(byRole.GetProperty("rows").EnumerateArray());
        Assert.Equal("role", byRole.GetProperty("group_by").GetString());
        Assert.Equal("none", roleRow.GetProperty("key").GetString());
        Assert.Equal(JsonValueKind.Null, roleRow.GetProperty("role_or_skill_id").ValueKind);
        Assert.Equal(4500, roleRow.GetProperty("scheduled_minutes").GetInt32());
        Assert.Equal(1500m, roleRow.GetProperty("labor_cost").GetDecimal());
        var monday = roleRow.GetProperty("cells").GetProperty("2098-02-03").EnumerateArray().ToList();
        Assert.Equal(3, monday.Count);
        Assert.Contains(monday, c => c.TryGetProperty("employee_name", out var name) && name.ValueKind == JsonValueKind.String && string.Equals(name.GetString(), "Ada Rossi", StringComparison.Ordinal));
        Assert.Contains(monday, c => !c.TryGetProperty("employee_name", out _));
    }

    /// <summary>A 6x6 pattern, a monthly period, the default jurisdiction and the skill rows of the matrix.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_SixBySix_AndMonthly_AndTheDefaultJurisdiction()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsMonthly");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var week = await owner.PostAsJsonAsync($"{Periods}/generate", new
        {
            period_type = "weekly",
            start_date = "2098-02-03",
            pattern = "6x6",
            employee_ids = new[] { seed.Ada, seed.Cleo },
            shift_template_ids = new[] { seed.Early },
        });
        var weekData = (await week.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, week.StatusCode);
        Assert.Equal(7, weekData.GetProperty("created").GetInt32());
        Assert.Contains(weekData.GetProperty("period").GetProperty("jurisdiction").GetString(), new[] { "CH", "IT" });

        using var month = await owner.PostAsJsonAsync($"{Periods}/generate", new
        {
            period_type = "monthly",
            start_date = "2098-06-01",
            jurisdiction = "IT",
            pattern = "5x2",
            employee_ids = new[] { seed.Ada },
            shift_template_ids = new[] { seed.Early, seed.Late },
        });
        var monthData = (await month.ReadJsonAsync()).GetProperty("data");
        var weekdays = Enumerable.Range(0, 30).Count(i => new DateOnly(2098, 6, 1).AddDays(i).DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday));
        Assert.Equal(HttpStatusCode.Created, month.StatusCode);
        Assert.Equal(weekdays, monthData.GetProperty("created").GetInt32());
        Assert.Equal("2098-06-30", monthData.GetProperty("period").GetProperty("end_date").GetString());
        Assert.Equal("IT", monthData.GetProperty("period").GetProperty("jurisdiction").GetString());
        Assert.Equal("monthly", monthData.GetProperty("period").GetProperty("period_type").GetString());

        using var badMonth = await owner.PostAsJsonAsync($"{Periods}/generate", new
        {
            period_type = "monthly",
            start_date = "2098-08-02",
            pattern = "5x2",
            employee_ids = new[] { seed.Ada },
            shift_template_ids = new[] { seed.Early },
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal("roster_period_malformed", (await badMonth.ReadJsonAsync()).GetProperty("code").GetString());

        var skilled = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, seed.Bob, seed.Cook);
        using var matrix = await owner.GetAtAsync($"{Periods}/{seed.Draft}/matrix?group_by=role");
        var rows = (await matrix.ReadJsonAsync()).GetProperty("data").GetProperty("rows");
        Assert.Equal(seed.Cook.ToString(), Assert.Single(rows.EnumerateArray()).GetProperty("key").GetString());
        Assert.NotEqual(Guid.Empty, skilled);
    }

    /// <summary>Generated shifts keep their blocking findings, which are counted; publishing is refused until they are gone.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_KeepsBlockingFindings_AndPublishingIsRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsBlocking");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync($"{Periods}/generate", new
        {
            period_type = "weekly",
            start_date = "2098-02-17",
            jurisdiction = "CH",
            pattern = "5x2",
            employee_ids = new[] { seed.Dan },
            shift_template_ids = new[] { seed.Early },
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var periodId = data.GetProperty("period").Id();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(5, data.GetProperty("created").GetInt32());
        Assert.Equal(5, data.GetProperty("blocking").GetInt32());

        using var matrix = await owner.GetAtAsync($"{Periods}/{periodId}/matrix");
        var totals = (await matrix.ReadJsonAsync()).GetProperty("data").GetProperty("totals");
        Assert.Equal(5, totals.GetProperty("blocking_issues").GetInt32());

        using var publish = await owner.PostAsJsonAsync($"{Periods}/{periodId}/publish", new { });
        var problem = await publish.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, publish.StatusCode);
        Assert.Equal("roster_compliance_violation", problem.GetProperty("code").GetString());
        var issue = problem.GetProperty("issues").EnumerateArray().First();
        Assert.Equal("CONTRACT.NOT_FOUND", issue.GetProperty("rule_code").GetString());
        Assert.Equal(seed.Dan.ToString(), issue.GetProperty("params").GetProperty("employee_id").GetString());
        Assert.True(Guid.TryParse(issue.GetProperty("params").GetProperty("assignment_id").GetString(), out _));
        Assert.Equal("2098-02-17", issue.GetProperty("params").GetProperty("shift_date").GetString());
        Assert.Equal(RosterStatuses.Draft, (await factory.ReadPeriodAsync(Guid.Parse(periodId))).Status);
    }

    /// <summary>A period is copied with its shifts moved by the same number of days; shifts that fall outside the new period are dropped.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_CopiesAPeriod_MovingTheShifts()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsCopy");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday.AddDays(2), seed.Ada, seed.Cook);
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Late, DraftMonday.AddDays(4), employee: null);
        // A stray shift past the week of the source falls outside every weekly copy
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday.AddDays(9), seed.Ada);

        using var copy = await owner.PostAsJsonAsync($"{Periods}/generate", new
        {
            period_type = "weekly",
            start_date = "2098-02-24",
            jurisdiction = "CH",
            source_period_id = seed.Draft,
        });
        var data = (await copy.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, copy.StatusCode);
        Assert.Equal(2, data.GetProperty("created").GetInt32());
        Assert.Equal(1, data.GetProperty("open").GetInt32());
        Assert.Equal(1, data.GetProperty("blocking").GetInt32());
        var copyId = data.GetProperty("period").Id();
        using var matrix = await owner.GetAtAsync($"{Periods}/{copyId}/matrix");
        var shown = (await matrix.ReadJsonAsync()).GetProperty("data");
        var row = Assert.Single(shown.GetProperty("rows").EnumerateArray());
        Assert.Equal("2098-02-26", Assert.Single(row.GetProperty("cells").EnumerateObject()).Name);
        Assert.Equal(seed.Cook.ToString(), row.GetProperty("cells").GetProperty("2098-02-26")[0].GetProperty("required_role_or_skill_id").GetString());
        Assert.Equal("2098-02-28", shown.GetProperty("open_shifts")[0].GetProperty("shift_date").GetString());

        using var far = await owner.PostAsJsonAsync($"{Periods}/generate", new { period_type = "weekly", start_date = "2098-09-07", source_period_id = seed.Draft });
        var farData = (await far.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, far.StatusCode);
        // Only the two shifts of the source week move with it; the stray one is dropped again
        Assert.Equal(2, farData.GetProperty("created").GetInt32());
    }

    /// <summary>The body and the references of a generation are validated; only planners may generate.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_ValidatesTheBody_TheReferences_AndTheAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsGenerateInvalid");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var path = $"{Periods}/generate";

        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var wrongTypes = await owner.PostAsJsonAsync(path, new
        {
            location_or_department_id = "x",
            production_line_id = 3,
            period_type = true,
            start_date = "03/03/2098",
            jurisdiction = 5,
            pattern = false,
            employee_ids = "nobody",
            shift_template_ids = new[] { "x" },
            source_period_id = "x",
            open_slots = new[] { "many" },
        });
        using var invalid = await owner.PostAsJsonAsync(path, new
        {
            period_type = "yearly",
            start_date = "2098-02-03",
            jurisdiction = "FR",
            pattern = "7x7",
            employee_ids = Array.Empty<Guid>(),
            shift_template_ids = Array.Empty<Guid>(),
            open_slots = new Dictionary<string, int> { ["nope"] = 1, [seed.Early.ToString()] = 51 },
        });
        var valid = new { period_type = "weekly", start_date = "2098-02-03", pattern = "5x2" };
        using var missingLists = await owner.PostAsJsonAsync(path, valid);
        using var unknownSource = await owner.PostAsJsonAsync(path, new { period_type = "weekly", start_date = "2098-02-03", source_period_id = Guid.NewGuid() });
        using var unknownEmployee = await owner.PostAsJsonAsync(path, new { period_type = "weekly", start_date = "2098-02-03", pattern = "5x2", employee_ids = new[] { Guid.NewGuid() }, shift_template_ids = new[] { seed.Early } });
        using var unknownTemplate = await owner.PostAsJsonAsync(path, new { period_type = "weekly", start_date = "2098-02-03", pattern = "5x2", employee_ids = new[] { seed.Ada }, shift_template_ids = new[] { Guid.NewGuid() } });
        using var inactiveOnly = await owner.PostAsJsonAsync(path, new { period_type = "weekly", start_date = "2098-02-03", pattern = "5x2", employee_ids = new[] { seed.Ada }, shift_template_ids = new[] { seed.Old } });
        using var overlapping = await owner.PostAsJsonAsync(path, new { period_type = "weekly", start_date = "2098-03-05", pattern = "5x2", employee_ids = new[] { seed.Ada }, shift_template_ids = new[] { seed.Early } });
        using var byMember = await member.PostAsJsonAsync(path, new { period_type = "weekly", start_date = "2098-02-03", pattern = "5x2", employee_ids = new[] { seed.Ada }, shift_template_ids = new[] { seed.Early } });

        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "period_type", "start_date", "pattern" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var wrongErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "location_or_department_id", "production_line_id", "period_type", "start_date", "jurisdiction", "pattern", "employee_ids", "shift_template_ids.0", "source_period_id", "open_slots.0" })
        {
            Assert.True(wrongErrors.HasError(key), key);
        }

        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "period_type", "jurisdiction", "pattern", "employee_ids", "shift_template_ids", "open_slots.nope" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        Assert.True(invalidErrors.HasError($"open_slots.{seed.Early}"));
        var missing = await missingLists.ReadJsonAsync();
        Assert.True(missing.HasError("employee_ids"));
        Assert.True(missing.HasError("shift_template_ids"));
        Assert.True((await unknownSource.ReadJsonAsync()).HasError("source_period_id"));
        Assert.True((await unknownEmployee.ReadJsonAsync()).HasError("employee_ids"));
        Assert.True((await unknownTemplate.ReadJsonAsync()).HasError("shift_template_ids"));
        Assert.Equal("roster_pattern_incomplete", (await inactiveOnly.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlapping.StatusCode);
        Assert.Equal("roster_period_overlap", (await overlapping.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
    }

    /// <summary>The matrix needs a known period, a valid grouping and a planner.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Matrix_IsRefused_ForUnknownPeriods_BadQueries_AndNonPlanners()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsMatrix");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var unknown = await owner.GetAtAsync($"{Periods}/{Guid.NewGuid()}/matrix");
        using var badGroup = await owner.GetAtAsync($"{Periods}/{seed.Draft}/matrix?group_by=team");
        using var byMember = await member.GetAtAsync($"{Periods}/{seed.Draft}/matrix");
        using var empty = await owner.GetAtAsync($"{Periods}/{seed.Draft}/matrix");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.True((await badGroup.ReadJsonAsync()).HasError("group_by"));
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        var data = (await empty.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, data.GetProperty("rows").GetArrayLength());
        Assert.Equal(0, data.GetProperty("coverage").GetArrayLength());
        Assert.Equal(0m, data.GetProperty("totals").GetProperty("labor_cost").GetDecimal());
    }

    /// <summary>Publishing checks every assigned shift again and stores the baseline; the period records who published it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Publish_ChecksAgain_StoresTheBaseline_AndRecordsThePublisher()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsPublish");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var assigned = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, seed.Ada);
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Late, DraftMonday, employee: null);

        using var byMember = await member.PostAsJsonAsync($"{Periods}/{seed.Draft}/publish", new { });
        using var unknown = await owner.PostAsJsonAsync($"{Periods}/{Guid.NewGuid()}/publish", new { });
        using var published = await owner.PostAsJsonAsync($"{Periods}/{seed.Draft}/publish", new { });
        var data = (await published.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, published.StatusCode);
        Assert.Equal(1, data.GetProperty("assigned").GetInt32());
        Assert.Equal(1, data.GetProperty("open").GetInt32());
        Assert.Equal(0, data.GetProperty("warnings").GetInt32());
        Assert.Equal("published", data.GetProperty("period").GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("period").GetProperty("published_at").ValueKind);

        var stored = await factory.ReadPeriodAsync(seed.Draft);
        Assert.Equal(RosterStatuses.Published, stored.Status);
        Assert.NotNull(stored.PublishedBy);
        Assert.NotNull(stored.PublishedAt);
        var shift = await factory.ReadShiftAsync(assigned);
        Assert.Empty(RosterJson.ReadIssues(shift.ComplianceWarningsJson));
        Assert.Equal(450, RosterJson.ReadSurcharges(shift.SurchargeBreakdownJson).WorkedMinutes);
        Assert.Equal(150m, shift.EstimatedLaborCost);

        using var again = await owner.PostAsJsonAsync($"{Periods}/{seed.Draft}/publish", new { });
        using var locked = await owner.PostAsJsonAsync($"{Periods}/{seed.Locked}/publish", new { });
        Assert.Equal("roster_period_not_draft", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
    }

    /// <summary>A blocking finding stops the publication and stores nothing; warnings are counted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Publish_IsRefused_ForBlockingFindings_AndCountsWarnings()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsPublishRules");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var okShift = await factory.AddShiftAsync(seed, seed.Italy, seed.Early, DraftMonday, seed.Ada);
        _ = await factory.AddShiftAsync(seed, seed.Italy, seed.Early, DraftMonday.AddDays(1), seed.Dan);

        using var refused = await owner.PostAsJsonAsync($"{Periods}/{seed.Italy}/publish", new { });
        var problem = await refused.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("CONTRACT.NOT_FOUND", problem.GetProperty("issues")[0].GetProperty("rule_code").GetString());
        Assert.Equal(RosterStatuses.Draft, (await factory.ReadPeriodAsync(seed.Italy)).Status);
        Assert.Single(RosterJson.ReadIssues((await factory.ReadShiftAsync(okShift)).ComplianceWarningsJson));

        await factory.AddLeaveAsync(seed, seed.Ada, DraftMonday.AddDays(2), DraftMonday.AddDays(2), LeaveRequestStatuses.Pending);
        await factory.AddManagedLeaveAsync(seed, seed.Ada, DraftMonday.AddDays(2), "pending_approval");
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday.AddDays(2), seed.Ada);
        using var warned = await owner.PostAsJsonAsync($"{Periods}/{seed.Draft}/publish", new { });
        var data = (await warned.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, warned.StatusCode);
        Assert.Equal(1, data.GetProperty("assigned").GetInt32());
        Assert.Equal(2, data.GetProperty("warnings").GetInt32());
    }

    /// <summary>Only a published roster can be locked; a locked roster refuses changes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lock_FreezesAPublishedRoster()
    {
        var world = await factory.SeedPurchasesWorldAsync("PeriodsLock");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var byMember = await member.PostAsJsonAsync($"{Periods}/{seed.Published}/lock", new { });
        using var unknown = await owner.PostAsJsonAsync($"{Periods}/{Guid.NewGuid()}/lock", new { });
        using var draft = await owner.PostAsJsonAsync($"{Periods}/{seed.Draft}/lock", new { });
        using var locked = await owner.PostAsJsonAsync($"{Periods}/{seed.Published}/lock", new { });
        using var again = await owner.PostAsJsonAsync($"{Periods}/{seed.Published}/lock", new { });
        var data = (await locked.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("roster_period_not_published", (await draft.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        Assert.Equal("locked", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("locked_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var stored = await factory.ReadPeriodAsync(seed.Published);
        Assert.NotNull(stored.LockedBy);

        using var change = await owner.PostAsJsonAsync($"{Roster}/assignments", new { roster_schedule_period_id = seed.Published, shift_date = PublishedMonday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), shift_template_id = seed.Early });
        Assert.Equal("roster_period_locked", (await change.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
