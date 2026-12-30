// <copyright file="HumanResourcesTimeRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The overtime rules, overtime, night work balances, monthly closings, payroll transfer, badges and schedule groups over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesTimeRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Rules = Hr + "/overtime-rules";
    private const string Closings = Hr + "/time-closings";
    private const string Events = Hr + "/time/events";
    private const string Week = "from=2020-06-01&to=2020-06-07";

    /// <summary>Overtime rules are created, validated, changed, listed and deleted, for the users with write access to the module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OvertimeRules_AreCreated_Changed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOvertimeRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var daily = await owner.CreateAsync(Rules, new { code = "OT25", name = "Overtime 25", basis = "daily", threshold_minutes = 480, premium_percent = 25, wage_type_code = "1010", source_reference = "CCL" });
        var weekly = await owner.CreateAsync(Rules, new { code = "OT50", name = "Overtime 50", basis = "weekly", threshold_minutes = 2400, premium_percent = 50.5, priority = 2, valid_from = "2020-01-01", valid_to = "2030-12-31", is_active = true, time_bank_eligible = true, time_bank_credit_percent = 80 });
        using var duplicate = await owner.PostAsJsonAsync(Rules, new { code = "OT25", name = "Again", basis = "daily", threshold_minutes = 1, premium_percent = 1 });
        using var empty = await owner.PostAsJsonAsync(Rules, new { });
        using var invalid = await owner.PostAsJsonAsync(Rules, new { code = "X", name = "X", basis = "monthly", threshold_minutes = 20000, premium_percent = 600.123, priority = 2000, valid_from = "2020-02-01", valid_to = "2020-01-01" });
        using var denied = await reader.PostAsJsonAsync(Rules, new { code = "D", name = "D", basis = "daily", threshold_minutes = 1, premium_percent = 1 });
        using var changed = await owner.PutAsJsonAsync($"{Rules}/{daily.Id()}", new { name = "Overtime 25 percent", premium_percent = 30, wage_type_code = (string?)null, is_active = false });
        using var clash = await owner.PutAsJsonAsync($"{Rules}/{daily.Id()}", new { code = "OT50" });
        using var blank = await owner.PutAsJsonAsync($"{Rules}/{daily.Id()}", new { name = string.Empty });
        using var crossing = await owner.PutAsJsonAsync($"{Rules}/{weekly.Id()}", new { valid_from = "2031-01-01" });
        using var missing = await owner.PutAsJsonAsync($"{Rules}/{Guid.NewGuid()}", new { name = "x" });
        using var listed = await owner.GetAtAsync($"{Rules}?sort_by=code");
        using var values = await owner.GetAtAsync($"{Rules}?grid_values=basis");
        using var forbiddenList = await reader.GetAtAsync(Rules);

        Assert.Equal("daily", daily.GetProperty("basis").GetString());
        Assert.Equal(25m, daily.GetProperty("premium_percent").AsDecimal());
        Assert.Equal("1010", daily.GetProperty("wage_type_code").GetString());
        Assert.Equal(100m, daily.GetProperty("time_bank_credit_percent").AsDecimal());
        Assert.False(daily.GetProperty("time_bank_eligible").GetBoolean());
        Assert.True(weekly.GetProperty("time_bank_eligible").GetBoolean());
        Assert.Equal(50.5m, weekly.GetProperty("premium_percent").AsDecimal());
        Assert.Equal("2020-01-01", weekly.GetProperty("valid_from").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "basis", "threshold_minutes", "premium_percent" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "basis", "threshold_minutes", "premium_percent", "priority", "valid_to" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var updated = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Overtime 25 percent", updated.GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("wage_type_code").ValueKind);
        Assert.False(updated.GetProperty("is_active").GetBoolean());
        Assert.Equal("OT25", updated.GetProperty("code").GetString());
        Assert.True((await clash.ReadJsonAsync()).HasError("code"));
        Assert.True((await blank.ReadJsonAsync()).HasError("name"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossing.StatusCode);
        Assert.True((await crossing.ReadJsonAsync()).HasError("valid_to"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(["OT25", "OT50"], (await listed.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);

        using var reversed = await owner.PutAsJsonAsync($"{Rules}/{weekly.Id()}", new { valid_to = "2019-12-31" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.True((await reversed.ReadJsonAsync()).HasError("valid_to"));

        using var deleted = await owner.DeleteAtAsync($"{Rules}/{daily.Id()}");
        using var deletedAgain = await owner.DeleteAtAsync($"{Rules}/{daily.Id()}");
        using var after = await owner.GetAtAsync(Rules);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(["OT50"], (await after.ReadJsonAsync()).Strings("code"));
    }

    /// <summary>The overtime of a period is worked out by tier from the daily and weekly rules.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Overtime_IsWorkedOutByTier()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOvertime");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await factory.DeclareUserAsync(owner, world.OwnerEmail);
        await factory.DeclareUserAsync(member, world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        await RecordWorkDayAsync(owner, memberId);
        _ = await owner.CreateAsync(Rules, new { code = "OT-D", name = "Daily", basis = "daily", threshold_minutes = 480, premium_percent = 25, wage_type_code = "1010" });
        _ = await owner.CreateAsync(Rules, new { code = "OT-D2", name = "Daily tier two", basis = "daily", threshold_minutes = 500, premium_percent = 50 });
        _ = await owner.CreateAsync(Rules, new { code = "OT-W", name = "Weekly", basis = "weekly", threshold_minutes = 300, premium_percent = 10 });
        _ = await owner.CreateAsync(Rules, new { code = "OT-OFF", name = "Off", basis = "daily", threshold_minutes = 1, premium_percent = 99, is_active = false });
        _ = await owner.CreateAsync(Rules, new { code = "OT-LATER", name = "Later", basis = "daily", threshold_minutes = 1, premium_percent = 99, valid_from = "2030-01-01" });

        using var byOwner = await owner.GetAtAsync($"{Hr}/time/overtime?user_id={memberId}&{Week}");
        using var own = await member.GetAtAsync($"{Hr}/time/overtime?{Week}");
        using var foreign = await member.GetAtAsync($"{Hr}/time/overtime?user_id={world.Owner}&{Week}");
        using var stranger = await owner.GetAtAsync($"{Hr}/time/overtime?user_id={Guid.NewGuid()}&{Week}");
        using var missing = await member.GetAtAsync($"{Hr}/time/overtime");
        using var badUser = await member.GetAtAsync($"{Hr}/time/overtime?user_id=nobody&{Week}");
        using var badDate = await member.GetAtAsync($"{Hr}/time/overtime?from=yesterday&to=2020-06-07");

        var overtime = (await byOwner.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(memberId.ToString(), overtime.GetProperty("employee_id").GetString());
        Assert.Equal("2020-06-01", overtime.GetProperty("from").GetString());
        Assert.Equal(7, overtime.GetProperty("days").GetArrayLength());
        var day = overtime.GetProperty("days")[1];
        Assert.Equal("2020-06-02", day.GetProperty("date").GetString());
        Assert.Equal(510, day.GetProperty("worked_minutes").GetInt32());
        var bands = day.GetProperty("overtime");
        Assert.Equal(2, bands.GetArrayLength());
        Assert.Equal("OT-D", bands[0].GetProperty("rule_code").GetString());
        Assert.Equal(20, bands[0].GetProperty("minutes").GetInt32());
        Assert.Equal(0.33m, bands[0].GetProperty("hours").AsDecimal());
        Assert.Equal(25m, bands[0].GetProperty("premium_percent").AsDecimal());
        Assert.Equal("1010", bands[0].GetProperty("wage_type_code").GetString());
        Assert.Equal("OT-D2", bands[1].GetProperty("rule_code").GetString());
        Assert.Equal(10, bands[1].GetProperty("minutes").GetInt32());
        var week = overtime.GetProperty("weeks")[0];
        Assert.Equal("2020-W23", week.GetProperty("week").GetString());
        Assert.Equal(510, week.GetProperty("worked_minutes").GetInt32());
        Assert.Equal(30, week.GetProperty("daily_overtime_minutes").GetInt32());
        Assert.Equal(180, week.GetProperty("overtime")[0].GetProperty("minutes").GetInt32());
        var totals = overtime.GetProperty("totals").EnumerateArray().ToDictionary(x => x.GetProperty("rule_code").GetString()!, x => x.GetProperty("minutes").GetInt32());
        Assert.Equal(new Dictionary<string, int> { ["OT-D"] = 20, ["OT-D2"] = 10, ["OT-W"] = 180 }, totals);
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        var errors = await missing.ReadJsonAsync();
        Assert.True(errors.HasError("from"));
        Assert.True(errors.HasError("to"));
        Assert.True((await badUser.ReadJsonAsync()).HasError("user_id"));
        Assert.True((await badDate.ReadJsonAsync()).HasError("from"));
    }

    /// <summary>A month is closed, which blocks its records, and reopened with a reason that stays in the history.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Closings_BlockTheMonth_UntilReopened()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrClosings");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        await RecordWorkDayAsync(owner, memberId);

        using var empty = await owner.PostAsJsonAsync(Closings, new { });
        using var outside = await owner.PostAsJsonAsync(Closings, new { year = 1999, month = 13, transfer_to_payroll = "maybe" });
        using var denied = await reader.PostAsJsonAsync(Closings, new { year = 2020, month = 6 });
        using var closed = await owner.PostAsJsonAsync(Closings, new { year = 2020, month = 6 });
        using var again = await owner.PostAsJsonAsync(Closings, new { year = 2020, month = 6 });
        using var blocked = await owner.PostAsJsonAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-06-10 08:00", reason = "Forgot to clock" });
        using var listed = await owner.GetAtAsync($"{Closings}?year=2020");
        using var otherYear = await owner.GetAtAsync($"{Closings}?year=2019");
        using var badYear = await owner.GetAtAsync($"{Closings}?year=abc");
        using var forbiddenList = await reader.GetAtAsync(Closings);

        Assert.True((await empty.ReadJsonAsync()).HasError("year"));
        var outsideErrors = await outside.ReadJsonAsync();
        Assert.True(outsideErrors.HasError("year"));
        Assert.True(outsideErrors.HasError("month"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        var closing = (await closed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("closed", closing.GetProperty("status").GetString());
        Assert.Equal(2020, closing.GetProperty("year").GetInt32());
        Assert.Equal(6, closing.GetProperty("month").GetInt32());
        Assert.Equal(world.Owner.ToString(), closing.GetProperty("closed_by").GetString());
        Assert.Equal(4, closing.GetProperty("summary").GetProperty("clock_events").GetInt32());
        Assert.Equal(1, closing.GetProperty("summary").GetProperty("employees").GetInt32());
        Assert.Equal(0, closing.GetProperty("summary").GetProperty("daily_records").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await otherYear.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.True((await badYear.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);

        var id = closing.Id();
        using var noReason = await owner.PostAsJsonAsync($"{Closings}/{id}/reopen", new { });
        using var shortReason = await owner.PostAsJsonAsync($"{Closings}/{id}/reopen", new { reason = "ab" });
        using var unknown = await owner.PostAsJsonAsync($"{Closings}/{Guid.NewGuid()}/reopen", new { reason = "Corrections" });
        using var deniedReopen = await reader.PostAsJsonAsync($"{Closings}/{id}/reopen", new { reason = "Corrections" });
        using var reopened = await owner.PostAsJsonAsync($"{Closings}/{id}/reopen", new { reason = "Corrections" });
        using var reopenedAgain = await owner.PostAsJsonAsync($"{Closings}/{id}/reopen", new { reason = "Corrections" });
        using var allowed = await owner.PostAsJsonAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-06-10 08:00", reason = "Forgot to clock" });

        Assert.True((await noReason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await shortReason.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedReopen.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reopened.StatusCode);
        var reopen = (await reopened.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("reopened", reopen.GetProperty("status").GetString());
        Assert.Equal(1, reopen.GetProperty("reopen_count").GetInt32());
        Assert.Equal("Corrections", reopen.GetProperty("reopen_reason").GetString());
        Assert.Equal(HttpStatusCode.Conflict, reopenedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Created, allowed.StatusCode);

        using var closedAgain = await owner.PostAsJsonAsync(Closings, new { year = 2020, month = 6, transfer_to_payroll = true });
        Assert.Equal(HttpStatusCode.Created, closedAgain.StatusCode);
        var second = (await closedAgain.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(id, second.Id());
        Assert.Equal("closed", second.GetProperty("status").GetString());
        Assert.Equal(1, second.GetProperty("reopen_count").GetInt32());
        Assert.Equal(JsonValueKind.Object, second.GetProperty("summary").GetProperty("payroll_transfer").ValueKind);

        var history = await factory.InGlobalScopeAsync(db => db.Set<TimeAuditRecord>().IgnoreQueryFilters().Where(x => x.TenantId == world.Tenant && x.EntityType == "TimePeriodClosing").OrderBy(x => x.OccurredAt).ThenBy(x => x.Id).ToListAsync());
        Assert.Equal(["Closed", "Reopened", "Closed"], history.Select(x => x.Action));
        Assert.Equal("Corrections", history[1].Reason);
    }

    /// <summary>The working time of a month becomes the payroll inputs of the hourly paid employees, and running it again overwrites them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transfer_WritesThePayrollInputs_Once()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrTransfer");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        await RecordWorkDayAsync(owner, memberId);
        _ = await owner.CreateAsync(Rules, new { code = "OT-D", name = "Daily", basis = "daily", threshold_minutes = 480, premium_percent = 25 });
        var employee = new Employee { EmployeeNumber = "HRT-1", FirstName = "Ada", LastName = "Hourly", FullName = "Ada Hourly", WorkEmail = "ada.hourly@example.test", UserId = memberId, EmploymentType = "hourly" };
        employee.AssignTenant(world.Tenant);
        var contract = new EmploymentContract { EmployeeId = employee.Id, ContractNumber = "C-HRT-1", HourlyRate = 20m, IsActive = true, Status = "active", StartDate = new DateOnly(2019, 1, 1) };
        contract.AssignTenant(world.Tenant);
        var idle = new Employee { EmployeeNumber = "HRT-2", FirstName = "Idle", LastName = "Worker", FullName = "Idle Worker", WorkEmail = "idle@example.test", UserId = world.Owner, BaseAnnualSalary = 52000m };
        idle.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.AddRange(employee, contract, idle);
            return await db.SaveChangesAsync();
        });

        using var invalid = await owner.PostAsJsonAsync($"{Closings}/2020/13/transfer-to-payroll", new { });
        using var denied = await reader.PostAsJsonAsync($"{Closings}/2020/6/transfer-to-payroll", new { });
        using var first = await owner.PostAsJsonAsync($"{Closings}/2020/6/transfer-to-payroll", new { });
        using var second = await owner.PostAsJsonAsync($"{Closings}/2020/6/transfer-to-payroll", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var result = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2020, result.GetProperty("year").GetInt32());
        Assert.Equal(1, result.GetProperty("employees_processed").GetInt32());
        Assert.Equal(2, result.GetProperty("inputs_upserted").GetInt32());
        var item = result.GetProperty("items")[0];
        Assert.Equal(510, item.GetProperty("worked_minutes").GetInt32());
        Assert.Equal(30, item.GetProperty("overtime_minutes").GetInt32());
        Assert.False(item.GetProperty("night_compensation").GetProperty("is_regular_night_worker").GetBoolean());
        var inputs = item.GetProperty("payroll_inputs").EnumerateArray().ToDictionary(x => x.GetProperty("wage_type_code").GetString()!);
        Assert.Equal(8.5m, inputs["1001"].GetProperty("quantity").AsDecimal());
        Assert.Equal(20m, inputs["1001"].GetProperty("rate").AsDecimal());
        Assert.Equal(170m, inputs["1001"].GetProperty("amount").AsDecimal());
        Assert.Equal(0.5m, inputs["1010"].GetProperty("quantity").AsDecimal());
        Assert.Equal(25m, inputs["1010"].GetProperty("rate").AsDecimal());
        Assert.Equal(12.5m, inputs["1010"].GetProperty("amount").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);

        var stored = await factory.InGlobalScopeAsync(db => db.Set<PayrollTimeInput>().IgnoreQueryFilters().Where(x => x.TenantId == world.Tenant).ToListAsync());
        Assert.Equal(2, stored.Count);
        Assert.All(stored, x => Assert.Equal(employee.Id, x.EmployeeId));
    }

    /// <summary>The night work balance of a user is evaluated from the recorded working time; the stored balances are listed for managers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task NightWorkBalances_AreEvaluated_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrNightWork");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await factory.DeclareUserAsync(owner, world.OwnerEmail);
        await factory.DeclareUserAsync(member, world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        foreach (var (type, at) in new[] { ("In", "2020-06-09 22:00"), ("Out", "2020-06-10 06:00") })
        {
            _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = type, occurred_at = at, reason = "Night shift" });
        }

        const string balances = Hr + "/time/night-work-balances";
        using var emptyList = await owner.GetAtAsync($"{balances}?year=2020");
        using var own = await member.GetAtAsync($"{balances}?year=2020&user_id={memberId}");
        using var byOwner = await owner.GetAtAsync($"{balances}?year=2020&user_id={memberId}");
        using var listed = await owner.GetAtAsync($"{balances}?year=2020");
        using var memberList = await member.GetAtAsync($"{balances}?year=2020");
        using var foreign = await member.GetAtAsync($"{balances}?year=2020&user_id={world.Owner}");
        using var stranger = await owner.GetAtAsync($"{balances}?year=2020&user_id={Guid.NewGuid()}");
        using var badYear = await owner.GetAtAsync($"{balances}?year=1990");
        using var current = await owner.GetAtAsync(balances);

        Assert.Empty((await emptyList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var balance = (await own.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(2020, balance.GetProperty("year").GetInt32());
        Assert.Equal(memberId.ToString(), balance.GetProperty("user_id").GetString());
        Assert.True(balance.GetProperty("total_night_minutes").GetInt32() > 0);
        Assert.False(balance.GetProperty("is_regular_night_worker").GetBoolean());
        Assert.Equal("cash_25_percent", balance.GetProperty("compensation_mode").GetString());
        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.True((await badYear.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);

        var stored = await factory.InGlobalScopeAsync(db => db.Set<NightCompensationBalance>().IgnoreQueryFilters().SingleAsync(x => x.TenantId == world.Tenant && x.UserId == memberId));
        stored.TakenRestMinutes = 5;
        var profile = new TimeProfile { UserId = memberId, IsRegularNightWorker = true };
        profile.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            db.Update(stored);
            _ = db.Add(profile);
            return await db.SaveChangesAsync();
        });

        using var regular = await owner.GetAtAsync($"{balances}?year=2020&user_id={memberId}");
        var flagged = (await regular.ReadJsonAsync()).GetProperty("data")[0];
        Assert.True(flagged.GetProperty("is_regular_night_worker").GetBoolean());
        Assert.Equal("time_10_percent", flagged.GetProperty("compensation_mode").GetString());
        Assert.Equal(5, flagged.GetProperty("taken_rest_minutes").GetInt32());
        Assert.Equal(flagged.GetProperty("accrued_rest_minutes").GetInt32() - 5, flagged.GetProperty("remaining_rest_minutes").GetInt32());
        Assert.Equal(0, flagged.GetProperty("cash_supplement_minutes").GetInt32());
    }

    /// <summary>Badges link a code to a user once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Badges_LinkACode_ToAUser()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrBadges");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        const string path = Hr + "/time-badges";

        var badge = await owner.CreateAsync(path, new { employee_id = memberId, badge_code = "RFID-1" });
        var inactive = await owner.CreateAsync(path, new { employee_id = memberId, badge_code = "RFID-2", is_active = false });
        using var duplicate = await owner.PostAsJsonAsync(path, new { employee_id = memberId, badge_code = "RFID-1" });
        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var invalid = await owner.PostAsJsonAsync(path, new { employee_id = "nobody", badge_code = new string('b', 121), is_active = "maybe" });
        using var stranger = await owner.PostAsJsonAsync(path, new { employee_id = Guid.NewGuid(), badge_code = "RFID-3" });
        using var denied = await reader.PostAsJsonAsync(path, new { employee_id = memberId, badge_code = "RFID-4" });

        Assert.Equal(memberId.ToString(), badge.GetProperty("user_id").GetString());
        Assert.True(badge.GetProperty("is_active").GetBoolean());
        Assert.False(inactive.GetProperty("is_active").GetBoolean());
        Assert.True((await duplicate.ReadJsonAsync()).HasError("badge_code"));
        var emptyErrors = await empty.ReadJsonAsync();
        Assert.True(emptyErrors.HasError("employee_id"));
        Assert.True(emptyErrors.HasError("badge_code"));
        var invalidErrors = await invalid.ReadJsonAsync();
        Assert.True(invalidErrors.HasError("employee_id"));
        Assert.True(invalidErrors.HasError("is_active"));
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        var stored = await factory.InGlobalScopeAsync(db => db.Set<TimeBadge>().IgnoreQueryFilters().Where(x => x.TenantId == world.Tenant).ToListAsync());
        Assert.Equal(["RFID-1", "RFID-2"], stored.Select(x => x.BadgeCode).Order(StringComparer.Ordinal));
    }

    /// <summary>Schedule groups get versions of their rules, never edited, and members over a period.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ScheduleGroups_HaveVersionedRules_AndMembers()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrScheduleGroups");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        const string groups = Hr + "/schedule-groups";

        var shop = await owner.CreateAsync(groups, new { name = "Shop" });
        var office = await owner.CreateAsync(groups, new { name = "Office", is_active = false });
        using var duplicate = await owner.PostAsJsonAsync(groups, new { name = "Shop" });
        using var empty = await owner.PostAsJsonAsync(groups, new { });
        using var deniedGroup = await reader.PostAsJsonAsync(groups, new { name = "Denied" });

        var first = await owner.CreateAsync($"{groups}/{shop.Id()}/rules", new { valid_from = "2027-01-01", tolerance_before_minutes = 5, tolerance_after_minutes = 10, rounding_minutes = 15, rounding_mode = "employee_favour", night_allowance_percent = 25, sunday_allowance_percent = 50.5, holiday_allowance_percent = 100, daily_allowance_amount = 12.5, daily_allowance_minimum_minutes = 360 });
        var second = await owner.CreateAsync($"{groups}/{shop.Id()}/rules", new { valid_from = "2027-06-01" });
        using var sameDay = await owner.PostAsJsonAsync($"{groups}/{shop.Id()}/rules", new { valid_from = "2027-01-01" });
        using var noDay = await owner.PostAsJsonAsync($"{groups}/{shop.Id()}/rules", new { });
        using var outside = await owner.PostAsJsonAsync($"{groups}/{shop.Id()}/rules", new { valid_from = "2027-07-01", tolerance_before_minutes = 500, rounding_mode = "up", night_allowance_percent = 400, daily_allowance_amount = -1 });
        using var unknownGroup = await owner.PostAsJsonAsync($"{groups}/{Guid.NewGuid()}/rules", new { valid_from = "2027-07-01" });
        using var deniedRule = await reader.PostAsJsonAsync($"{groups}/{shop.Id()}/rules", new { valid_from = "2027-07-01" });

        var member = await owner.CreateAsync($"{groups}/{shop.Id()}/members", new { employee_id = memberId, valid_from = "2027-01-01", valid_to = "2027-12-31" });
        var open = await owner.CreateAsync($"{groups}/{office.Id()}/members", new { employee_id = memberId, valid_from = "2028-01-01" });
        using var reversed = await owner.PostAsJsonAsync($"{groups}/{shop.Id()}/members", new { employee_id = memberId, valid_from = "2027-02-01", valid_to = "2027-01-01" });
        using var noMember = await owner.PostAsJsonAsync($"{groups}/{shop.Id()}/members", new { });
        using var strangerMember = await owner.PostAsJsonAsync($"{groups}/{shop.Id()}/members", new { employee_id = Guid.NewGuid(), valid_from = "2027-01-01" });
        using var missingGroup = await owner.PostAsJsonAsync($"{groups}/{Guid.NewGuid()}/members", new { employee_id = memberId, valid_from = "2027-01-01" });
        using var deniedMember = await reader.PostAsJsonAsync($"{groups}/{shop.Id()}/members", new { employee_id = memberId, valid_from = "2027-01-01" });
        using var listed = await owner.GetAtAsync(groups);
        using var forbiddenList = await reader.GetAtAsync(groups);

        Assert.True(shop.GetProperty("is_active").GetBoolean());
        Assert.False(office.GetProperty("is_active").GetBoolean());
        Assert.Empty(shop.GetProperty("rules").EnumerateArray());
        Assert.True((await duplicate.ReadJsonAsync()).HasError("name"));
        Assert.True((await empty.ReadJsonAsync()).HasError("name"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedGroup.StatusCode);
        Assert.Equal("employee_favour", first.GetProperty("rounding_mode").GetString());
        Assert.Equal(15, first.GetProperty("rounding_minutes").GetInt32());
        Assert.Equal(50.5m, first.GetProperty("sunday_allowance_percent").AsDecimal());
        Assert.Equal(12.5m, first.GetProperty("daily_allowance_amount").AsDecimal());
        Assert.Equal(360, first.GetProperty("daily_allowance_minimum_minutes").GetInt32());
        Assert.Equal(world.Owner.ToString(), first.GetProperty("created_by").GetString());
        Assert.Equal("none", second.GetProperty("rounding_mode").GetString());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("night_allowance_percent").ValueKind);
        Assert.True((await sameDay.ReadJsonAsync()).HasError("valid_from"));
        Assert.True((await noDay.ReadJsonAsync()).HasError("valid_from"));
        var outsideErrors = await outside.ReadJsonAsync();
        foreach (var key in new[] { "tolerance_before_minutes", "rounding_mode", "night_allowance_percent", "daily_allowance_amount" })
        {
            Assert.True(outsideErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknownGroup.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRule.StatusCode);
        Assert.Equal(memberId.ToString(), member.GetProperty("user_id").GetString());
        Assert.Equal("2027-12-31", member.GetProperty("valid_to").GetString());
        Assert.Equal(JsonValueKind.Null, open.GetProperty("valid_to").ValueKind);
        Assert.True((await reversed.ReadJsonAsync()).HasError("valid_to"));
        Assert.True((await noMember.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.NotFound, strangerMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingGroup.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedMember.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("Office", rows[0].GetProperty("name").GetString());
        var rules = rows[1].GetProperty("rules");
        Assert.Equal(2, rules.GetArrayLength());
        Assert.Equal("2027-06-01", rules[0].GetProperty("valid_from").GetString());
        Assert.Equal("2027-01-01", rules[1].GetProperty("valid_from").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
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
}
