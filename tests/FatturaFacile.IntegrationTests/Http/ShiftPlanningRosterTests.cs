// <copyright file="ShiftPlanningRosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ShiftPlanningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The planner side of shift planning over HTTP: creating, assigning and moving shifts against the labour rules.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ShiftPlanningRosterTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Assignments = Roster + "/assignments";

    /// <summary>A shift is stored with its times in UTC, priced and checked; an open shift has no employee and no cost.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_StoresPricesAndChecksTheShift()
    {
        var world = await factory.SeedPurchasesWorldAsync("RosterCreate");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-03", seed.Early, seed.Ada));
        var body = await created.ReadJsonAsync();
        var data = body.GetProperty("data");
        var shift = data.GetProperty("assignment");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.False(shift.GetProperty("is_open").GetBoolean());
        Assert.Equal(seed.Ada.ToString(), shift.GetProperty("employee_id").GetString());
        Assert.Equal("EARLY", shift.GetProperty("template").GetProperty("code").GetString());
        Assert.Equal("EARLY", shift.GetProperty("template").GetProperty("name").GetProperty("en").GetString());
        Assert.Equal("2098-03-03", shift.GetProperty("shift_date").GetString());
        Assert.Equal(new DateTime(2098, 3, 3, 5, 0, 0, DateTimeKind.Utc), shift.GetProperty("start_at").GetDateTime());
        Assert.Equal(new DateTime(2098, 3, 3, 13, 0, 0, DateTimeKind.Utc), shift.GetProperty("end_at").GetDateTime());
        Assert.Equal(150m, data.GetProperty("estimated_labor_cost").GetDecimal());
        Assert.Equal(150m, shift.GetProperty("estimated_labor_cost").GetDecimal());
        Assert.Equal(450, shift.GetProperty("surcharge_breakdown").GetProperty("worked_minutes").GetInt32());
        Assert.False(shift.GetProperty("has_blocking_issue").GetBoolean());
        Assert.Equal(0, data.GetProperty("warnings").GetArrayLength());

        using var open = await owner.PostAsJsonAsync(Assignments, new { roster_schedule_period_id = seed.Draft, shift_date = "2098-03-03", shift_template_id = seed.Late });
        var openShift = (await open.ReadJsonAsync()).GetProperty("data").GetProperty("assignment");
        Assert.Equal(HttpStatusCode.Created, open.StatusCode);
        Assert.True(openShift.GetProperty("is_open").GetBoolean());
        Assert.Equal(JsonValueKind.Null, openShift.GetProperty("employee_id").ValueKind);
        Assert.Equal(0m, openShift.GetProperty("estimated_labor_cost").GetDecimal());

        using var skilled = await owner.PostAsJsonAsync(Assignments, new { roster_schedule_period_id = seed.Draft, shift_date = "2098-03-04", shift_template_id = seed.Early, employee_id = seed.Bob, required_role_or_skill_id = seed.Cook });
        Assert.Equal(HttpStatusCode.Created, skilled.StatusCode);
        Assert.Equal(seed.Cook.ToString(), (await skilled.ReadJsonAsync()).GetProperty("data").GetProperty("assignment").GetProperty("required_role_or_skill_id").GetString());
    }

    /// <summary>A Sunday shift is priced with the supplement of the jurisdiction and carries the Swiss permit warning.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_PricesTheSundaySupplement_PerJurisdiction()
    {
        var world = await factory.SeedPurchasesWorldAsync("RosterSunday");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var swiss = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-09", seed.Early, seed.Ada));
        var swissData = (await swiss.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, swiss.StatusCode);
        Assert.Equal(225m, swissData.GetProperty("estimated_labor_cost").GetDecimal());
        Assert.Equal("CH.SUNDAY_WORK_PERMIT", swissData.GetProperty("warnings")[0].GetProperty("rule_code").GetString());
        Assert.Equal("warning", swissData.GetProperty("warnings")[0].GetProperty("severity").GetString());
        Assert.Equal("sunday", swissData.GetProperty("assignment").GetProperty("surcharge_breakdown").GetProperty("tags")[0].GetString());

        // Ada is already working that day: a colleague on the same wage takes the Italian shift
        using var italian = await owner.PostAsJsonAsync(Assignments, Body(seed.Italy, "2098-03-09", seed.Early, seed.Bob));
        var italianData = (await italian.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, italian.StatusCode);
        Assert.Equal(195m, italianData.GetProperty("estimated_labor_cost").GetDecimal());
        Assert.Equal(30m, italianData.GetProperty("assignment").GetProperty("surcharge_breakdown").GetProperty("sunday_wage_surcharge_percent").GetDecimal());
    }

    /// <summary>The body and the references are validated; locked rosters, other days and inactive templates are refused; only planners may write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_ValidatesTheBody_TheReferences_AndTheAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("RosterValidate");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await owner.PostAsJsonAsync(Assignments, new { });
        using var wrongTypes = await owner.PostAsJsonAsync(Assignments, new { roster_schedule_period_id = "x", shift_date = "03/03/2098", shift_template_id = 12, employee_id = "nobody", required_role_or_skill_id = true });
        using var unknownPeriod = await owner.PostAsJsonAsync(Assignments, Body(Guid.NewGuid(), "2098-03-03", seed.Early, null));
        using var unknownTemplate = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-03", Guid.NewGuid(), null));
        using var unknownEmployee = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-03", seed.Early, Guid.NewGuid()));
        using var outside = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-10", seed.Early, null));
        using var inactive = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-03", seed.Old, null));
        using var locked = await owner.PostAsJsonAsync(Assignments, Body(seed.Locked, "2098-03-17", seed.Early, null));
        using var byMember = await member.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-03", seed.Early, null));
        using var byReader = await reader.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-03", seed.Early, null));

        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "roster_schedule_period_id", "shift_date", "shift_template_id" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var wrongErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "roster_schedule_period_id", "shift_date", "shift_template_id", "employee_id", "required_role_or_skill_id" })
        {
            Assert.True(wrongErrors.HasError(key), key);
        }

        Assert.True((await unknownPeriod.ReadJsonAsync()).HasError("roster_schedule_period_id"));
        Assert.True((await unknownTemplate.ReadJsonAsync()).HasError("shift_template_id"));
        Assert.True((await unknownEmployee.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.Equal("roster_date_outside_period", (await outside.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal("roster_period_locked", (await locked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
    }

    /// <summary>Blocking findings answer 422 with the rule codes and store nothing; warnings are stored with the shift.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_RefusesBlockingFindings_AndKeepsWarnings()
    {
        var world = await factory.SeedPurchasesWorldAsync("RosterRules");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-04", seed.Early, seed.Ada));
        await factory.AddLeaveAsync(seed, seed.Cleo, new DateOnly(2098, 3, 5), new DateOnly(2098, 3, 5), LeaveRequestStatuses.Approved);
        await factory.AddManagedLeaveAsync(seed, seed.Cleo, new DateOnly(2098, 3, 6), "approved");
        await factory.AddLeaveAsync(seed, seed.Cleo, new DateOnly(2098, 3, 7), new DateOnly(2098, 3, 7), LeaveRequestStatuses.Pending);
        await factory.AddManagedLeaveAsync(seed, seed.Cleo, new DateOnly(2098, 3, 8), "pending_approval");
        await factory.AddCertificateAsync(seed, seed.Bob, "revoked", null);
        await factory.AddCertificateAsync(seed, seed.Cleo, "active", new DateOnly(2000, 1, 1));

        Assert.Contains("SCHEDULE.OVERLAP", await RefusedAsync(owner, Body(seed.Draft, "2098-03-04", seed.Early, seed.Ada)));
        Assert.Contains("CONTRACT.NOT_FOUND", await RefusedAsync(owner, Body(seed.Draft, "2098-03-04", seed.Early, seed.Dan)));
        Assert.Contains("SKILL.MISSING", await RefusedAsync(owner, new { roster_schedule_period_id = seed.Draft, shift_date = "2098-03-05", shift_template_id = seed.Early, employee_id = seed.Ada, required_role_or_skill_id = seed.Cook }));
        var leave = await RefusedAsync(owner, Body(seed.Draft, "2098-03-05", seed.Early, seed.Cleo));
        Assert.Contains("LEAVE.APPROVED_CONFLICT", leave);
        Assert.Contains("SAFETY.CERTIFICATION_INVALID", leave);
        Assert.Contains("LEAVE.APPROVED_CONFLICT", await RefusedAsync(owner, Body(seed.Draft, "2098-03-06", seed.Early, seed.Cleo)));
        Assert.Contains("SAFETY.CERTIFICATION_INVALID", await RefusedAsync(owner, Body(seed.Draft, "2098-03-04", seed.Early, seed.Bob)));

        var blockingBody = await (await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-05", seed.Early, seed.Dan))).ReadJsonAsync();
        var issue = blockingBody.GetProperty("issues").EnumerateArray().First(i => string.Equals(i.GetProperty("rule_code").GetString(), "CONTRACT.NOT_FOUND", StringComparison.Ordinal));
        Assert.Equal("blocking_error", issue.GetProperty("severity").GetString());
        Assert.Equal("SHIFT_PLANNING.RULE_CONTRACT_NOT_FOUND", issue.GetProperty("translation_key").GetString());
        Assert.Equal("2098-03-05", issue.GetProperty("params").GetProperty("date").GetString());
        Assert.Equal("roster_compliance_violation", blockingBody.GetProperty("code").GetString());

        using var pending = await owner.PostAsJsonAsync(Assignments, new { roster_schedule_period_id = seed.Draft, shift_date = "2098-03-07", shift_template_id = seed.Early, employee_id = seed.Ada });
        var warnings = (await pending.ReadJsonAsync()).GetProperty("data").GetProperty("warnings");
        Assert.Equal(HttpStatusCode.Created, pending.StatusCode);
        Assert.Equal(0, warnings.GetArrayLength());
        await factory.AddLeaveAsync(seed, seed.Ada, new DateOnly(2098, 3, 8), new DateOnly(2098, 3, 8), LeaveRequestStatuses.Pending);
        await factory.AddManagedLeaveAsync(seed, seed.Ada, new DateOnly(2098, 3, 8), "pending_approval");
        using var warned = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-08", seed.Early, seed.Ada));
        var warnedData = (await warned.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, warned.StatusCode);
        Assert.Equal(2, warnedData.GetProperty("warnings").GetArrayLength());
        Assert.All(warnedData.GetProperty("warnings").EnumerateArray(), w => Assert.Equal("LEAVE.PENDING_CONFLICT", w.GetProperty("rule_code").GetString()));
        Assert.Equal(2, warnedData.GetProperty("assignment").GetProperty("compliance_warnings").GetArrayLength());
    }

    /// <summary>Rest and hours findings are warnings that are saved with the shift.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_WarnsAboutReducedRest_AndWeeklyHours()
    {
        var world = await factory.SeedPurchasesWorldAsync("RosterWarnings");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-03", seed.Late, seed.Ada));

        using var reduced = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-04", seed.Early, seed.Ada));
        var rest = (await reduced.ReadJsonAsync()).GetProperty("data").GetProperty("warnings")[0];
        Assert.Equal(HttpStatusCode.Created, reduced.StatusCode);
        Assert.Equal("CH.DAILY_REST_REDUCED", rest.GetProperty("rule_code").GetString());
        Assert.Equal(480, rest.GetProperty("params").GetProperty("rest_minutes").GetInt32());

        foreach (var day in new[] { "2098-03-05", "2098-03-06", "2098-03-07" })
        {
            _ = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, day, seed.Early, seed.Ada));
        }

        using var hours = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-08", seed.Early, seed.Ada));
        Assert.Equal(HttpStatusCode.Created, hours.StatusCode);
        Assert.Contains("CONTRACT.WEEKLY_HOURS_EXCEEDED", await Warnings(hours));

        using var seventh = await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-09", seed.Early, seed.Ada));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, seventh.StatusCode);
        Assert.Contains("CH.MAX_CONSECUTIVE_DAYS", Rules(await seventh.ReadJsonAsync()));
    }

    /// <summary>A shift is moved to another day, template or employee, and an open shift is assigned; the period and the skill stay.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Move_ChangesTheShift_KeepsThePeriodAndTheSkill()
    {
        var world = await factory.SeedPurchasesWorldAsync("RosterMove");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = (await (await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-03", seed.Early, seed.Ada))).ReadJsonAsync()).GetProperty("data").GetProperty("assignment").GetProperty("id").GetString();
        var open = (await (await owner.PostAsJsonAsync(Assignments, Body(seed.Draft, "2098-03-05", seed.Early, null))).ReadJsonAsync()).GetProperty("data").GetProperty("assignment").GetProperty("id").GetString();
        var skilled = (await (await owner.PostAsJsonAsync(Assignments, new { roster_schedule_period_id = seed.Draft, shift_date = "2098-03-06", shift_template_id = seed.Early, employee_id = seed.Bob, required_role_or_skill_id = seed.Cook })).ReadJsonAsync()).GetProperty("data").GetProperty("assignment").GetProperty("id").GetString();

        using var moved = await owner.PatchAsJsonAsync($"{Assignments}/{first}", new { roster_schedule_period_id = seed.Published, shift_date = "2098-03-04", shift_template_id = seed.Late, employee_id = seed.Cleo });
        var shift = (await moved.ReadJsonAsync()).GetProperty("data").GetProperty("assignment");
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.Equal(first, shift.GetProperty("id").GetString());
        Assert.Equal(seed.Draft.ToString(), shift.GetProperty("roster_schedule_period_id").GetString());
        Assert.Equal(seed.Cleo.ToString(), shift.GetProperty("employee_id").GetString());
        Assert.Equal("2098-03-04", shift.GetProperty("shift_date").GetString());
        Assert.Equal("LATE", shift.GetProperty("template").GetProperty("code").GetString());
        Assert.Equal(new DateTime(2098, 3, 4, 13, 0, 0, DateTimeKind.Utc), shift.GetProperty("start_at").GetDateTime());

        using var assigned = await owner.PatchAsJsonAsync($"{Assignments}/{open}", new { shift_date = "2098-03-05", shift_template_id = seed.Early, employee_id = seed.Ada });
        var assignedShift = (await assigned.ReadJsonAsync()).GetProperty("data").GetProperty("assignment");
        Assert.Equal(HttpStatusCode.OK, assigned.StatusCode);
        Assert.False(assignedShift.GetProperty("is_open").GetBoolean());
        Assert.Equal(150m, assignedShift.GetProperty("estimated_labor_cost").GetDecimal());

        using var kept = await owner.PatchAsJsonAsync($"{Assignments}/{skilled}", new { shift_date = "2098-03-07", shift_template_id = seed.Early, employee_id = seed.Bob });
        Assert.Equal(seed.Cook.ToString(), (await kept.ReadJsonAsync()).GetProperty("data").GetProperty("assignment").GetProperty("required_role_or_skill_id").GetString());

        using var unassigned = await owner.PatchAsJsonAsync($"{Assignments}/{first}", new { shift_date = "2098-03-04", shift_template_id = seed.Late });
        var freed = (await unassigned.ReadJsonAsync()).GetProperty("data");
        Assert.True(freed.GetProperty("assignment").GetProperty("is_open").GetBoolean());
        Assert.Equal(0, freed.GetProperty("warnings").GetArrayLength());
    }

    /// <summary>A move is refused for unknown or locked shifts, other days, blocking findings and non-planners.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Move_IsRefused_WhenInvalid()
    {
        var world = await factory.SeedPurchasesWorldAsync("RosterMoveRefused");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var shift = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, seed.Ada);
        var inLocked = await factory.AddShiftAsync(seed, seed.Locked, seed.Early, LockedMonday, seed.Ada);
        var path = $"{Assignments}/{shift}";

        using var unknown = await owner.PatchAsJsonAsync($"{Assignments}/{Guid.NewGuid()}", new { shift_date = "2098-03-03", shift_template_id = seed.Early });
        using var invalid = await owner.PatchAsJsonAsync(path, new { employee_id = seed.Ada });
        using var outside = await owner.PatchAsJsonAsync(path, new { shift_date = "2098-03-12", shift_template_id = seed.Early });
        using var noContract = await owner.PatchAsJsonAsync(path, new { shift_date = "2098-03-03", shift_template_id = seed.Early, employee_id = seed.Dan });
        using var locked = await owner.PatchAsJsonAsync($"{Assignments}/{inLocked}", new { shift_date = "2098-03-17", shift_template_id = seed.Late });
        using var inactive = await owner.PatchAsJsonAsync(path, new { shift_date = "2098-03-03", shift_template_id = seed.Old });
        using var byMember = await member.PatchAsJsonAsync(path, new { shift_date = "2098-03-03", shift_template_id = seed.Early });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("shift_date"));
        Assert.True(errors.HasError("shift_template_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.Contains("CONTRACT.NOT_FOUND", Rules(await noContract.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(seed.Ada, (await factory.ReadShiftAsync(shift)).EmployeeId);
    }

    private static object Body(Guid period, string date, Guid template, Guid? employee) => new
    {
        roster_schedule_period_id = period,
        shift_date = date,
        shift_template_id = template,
        employee_id = employee,
    };

    private static string[] Rules(JsonElement problem) =>
        problem.TryGetProperty("issues", out var issues) ? [.. issues.EnumerateArray().Select(i => i.GetProperty("rule_code").GetString()!)] : [];

    private static async Task<string[]> Warnings(HttpResponseMessage response)
    {
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        return [.. data.GetProperty("warnings").EnumerateArray().Select(w => w.GetProperty("rule_code").GetString()!)];
    }

    private static async Task<string[]> RefusedAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Assignments, body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        return Rules(await response.ReadJsonAsync());
    }
}
