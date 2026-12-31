// <copyright file="AttendanceTimesheetsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The timesheets, the time bank, the corrections and the manual entries of the attendance over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AttendanceTimesheetsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/attendance";
    private const string Employees = "/api/v1/hr/employees";
    private const string Reason = "Entered by the office";

    /// <summary>The office enters a day, the labour-law evaluation builds the timesheet and the time bank follows.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ManualEntries_BuildTheTimesheet_AndFeedTheTimeBank()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttSheet");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-sheet@example.test");

        using var invalid = await owner.PostAsJsonAsync($"{Base}/manual-entry", new { employee_id = "nope", event_type = "lunch", occurred_at = "yesterday", work_mode = "x", reason = "no" });
        using var empty = await owner.PostAsJsonAsync($"{Base}/manual-entry", new { });
        using var onSelf = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(await UserIdAsync(world.OwnerEmail), "clock_in", "2026-03-02T07:00:00Z"));
        using var unknown = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(Guid.NewGuid(), "clock_in", "2026-03-02T07:00:00Z"));
        using var future = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "clock_in", "2099-03-02T07:00:00Z"));
        using var byMember = await member.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "clock_in", "2026-03-02T07:00:00Z"));
        using var clockIn = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "clock_in", "2026-03-02T07:00:00Z"));
        using var repeated = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "clock_in", "2026-03-02T07:00:00Z"));
        using var breakStart = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "break_start", "2026-03-02T11:00:00Z"));
        using var breakEnd = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "break_end", "2026-03-02T12:00:00Z"));
        using var clockOut = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "clock_out", "2026-03-02T17:30:00Z"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var problems = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "event_type", "occurred_at", "work_mode", "reason" })
        {
            Assert.True(problems.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, onSelf.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Created, clockIn.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);
        Assert.Equal(HttpStatusCode.Created, breakStart.StatusCode);
        Assert.Equal(HttpStatusCode.Created, breakEnd.StatusCode);
        Assert.Equal(HttpStatusCode.Created, clockOut.StatusCode);
        var entered = (await clockOut.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("clock_out", entered.GetProperty("event").GetProperty("event_type").GetString());
        var sheet = entered.GetProperty("timesheet");
        Assert.Equal(570, sheet.GetProperty("actual_worked_minutes").GetInt32());
        Assert.Equal(60, sheet.GetProperty("break_minutes").GetInt32());
        Assert.Equal(504, sheet.GetProperty("scheduled_minutes").GetInt32());
        Assert.Equal(66, sheet.GetProperty("delta_flextime_minutes").GetInt32());

        using var daily = await owner.GetAtAsync($"{Base}/timesheets/daily/2026-03-02?employee_id={memberId}");
        using var dailyOwn = await member.GetAtAsync($"{Base}/timesheets/daily/2026-03-02");
        using var dailyEmpty = await member.GetAtAsync($"{Base}/timesheets/daily/2026-03-05");
        using var dailyBad = await member.GetAtAsync($"{Base}/timesheets/daily/nope");
        using var dailyForeign = await member.GetAtAsync($"{Base}/timesheets/daily/2026-03-02?employee_id={Guid.NewGuid()}");
        using var dailyReader = await reader.GetAtAsync($"{Base}/timesheets/daily/2026-03-02");
        using var monthly = await member.GetAtAsync($"{Base}/timesheets/monthly?year=2026&month=3");
        using var monthlyDefault = await member.GetAtAsync($"{Base}/timesheets/monthly");
        using var monthlyBad = await member.GetAtAsync($"{Base}/timesheets/monthly?year=abc&month=13");
        using var monthlyOwner = await owner.GetAtAsync($"{Base}/timesheets/monthly?year=2026&month=3&employee_id={memberId}");

        var day = (await daily.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2026-03-02", day.GetProperty("work_date").GetString());
        Assert.Equal(4, day.GetProperty("events").GetArrayLength());
        Assert.Equal(570, day.GetProperty("timesheet").GetProperty("actual_worked_minutes").GetInt32());
        Assert.Equal("CH", day.GetProperty("profile").GetProperty("jurisdiction").GetString());
        Assert.Equal(HttpStatusCode.OK, dailyOwn.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await dailyEmpty.ReadJsonAsync()).GetProperty("data").GetProperty("timesheet").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, dailyBad.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, dailyForeign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, dailyReader.StatusCode);
        var month = (await monthly.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(31, month.GetProperty("days").GetArrayLength());
        Assert.Equal(570, month.GetProperty("totals").GetProperty("worked_minutes").GetInt32());
        Assert.Equal(66, month.GetProperty("time_bank").GetProperty("gleitzeit_balance_minutes").GetInt32());
        Assert.Equal(JsonValueKind.Null, month.GetProperty("closure").ValueKind);
        Assert.Equal(HttpStatusCode.OK, monthlyDefault.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, monthlyBad.StatusCode);
        Assert.Equal(HttpStatusCode.OK, monthlyOwner.StatusCode);

        var sheetId = sheet.GetProperty("id").GetString();
        using var validateByMember = await member.PostAsJsonAsync($"{Base}/timesheets/{sheetId}/validate", new { });
        using var validateMissing = await owner.PostAsJsonAsync($"{Base}/timesheets/{Guid.NewGuid()}/validate", new { });
        using var validateInvalid = await owner.PostAsJsonAsync($"{Base}/timesheets/{sheetId}/validate", new { note = 5 });
        using var validate = await owner.PostAsJsonAsync($"{Base}/timesheets/{sheetId}/validate", new { note = "Checked" });
        using var validateBare = await owner.PostAsync(new Uri($"{Base}/timesheets/{sheetId}/validate", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.Forbidden, validateByMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, validateMissing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, validateInvalid.StatusCode);
        var validated = (await validate.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("validated", validated.GetProperty("status").GetString());
        Assert.Equal("Checked", validated.GetProperty("validation_note").GetString());
        Assert.Equal(HttpStatusCode.OK, validateBare.StatusCode);

        using var status = await member.GetAtAsync($"{Base}/status");
        var extras = (await status.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(66, extras.GetProperty("time_bank").GetProperty("gleitzeit_balance_minutes").GetInt32());
        Assert.True(extras.TryGetProperty("telework", out _));
        Assert.True(extras.TryGetProperty("meal_vouchers_month", out _));
        Assert.True(extras.TryGetProperty("timesheet", out _));
        Assert.Equal(2520, extras.GetProperty("profile").GetProperty("weekly_contractual_minutes").GetInt32());
    }

    /// <summary>The time bank shows the balances and the postings, and the office adjusts it with a reason.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TimeBank_ShowsBalancesAndLedger_AndTakesAdjustments()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttBank");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-bank@example.test");

        using var empty = await member.GetAtAsync($"{Base}/time-bank/me");
        using var adjust = await owner.PostAsJsonAsync($"{Base}/time-bank/{memberId}/adjustments", new { minutes_delta = 90, reason = "Opening balance", bucket = "gleitzeit", entry_date = "2026-03-02", notes = "Carried over" });
        using var payout = await owner.PostAsJsonAsync($"{Base}/time-bank/{memberId}/adjustments", new { minutes_delta = -30, reason = "Time off", type = "usage", bucket = "gleitzeit" });
        using var overtime = await owner.PostAsJsonAsync($"{Base}/time-bank/{memberId}/adjustments", new { minutes_delta = 20, reason = "Statutory overtime", bucket = "ueberzeit_arg", reference_type = "manual", reference_id = Guid.NewGuid() });
        using var invalid = await owner.PostAsJsonAsync($"{Base}/time-bank/{memberId}/adjustments", new { minutes_delta = 0, bucket = "nope", type = "daily_delta", entry_date = "2026-13-45" });
        using var tooMany = await owner.PostAsJsonAsync($"{Base}/time-bank/{memberId}/adjustments", new { minutes_delta = 70000, reason = "Too much" });
        using var noReason = await owner.PostAsJsonAsync($"{Base}/time-bank/{memberId}/adjustments", new { });
        using var byMember = await member.PostAsJsonAsync($"{Base}/time-bank/{memberId}/adjustments", new { minutes_delta = 5, reason = "Mine" });
        using var unknown = await owner.PostAsJsonAsync($"{Base}/time-bank/{Guid.NewGuid()}/adjustments", new { minutes_delta = 5, reason = "Nobody" });
        using var badPerson = await owner.PostAsJsonAsync($"{Base}/time-bank/nope/adjustments", new { minutes_delta = 5, reason = "Nobody" });

        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetProperty("ledger").GetProperty("gleitzeit_balance_minutes").GetInt32());
        Assert.Equal(HttpStatusCode.Created, adjust.StatusCode);
        var posting = (await adjust.ReadJsonAsync()).GetProperty("data").GetProperty("transaction");
        Assert.Equal(90, posting.GetProperty("minutes").GetInt32());
        Assert.Equal(90, posting.GetProperty("balance_after_minutes").GetInt32());
        Assert.Equal(HttpStatusCode.Created, payout.StatusCode);
        Assert.Equal(60, (await payout.ReadJsonAsync()).GetProperty("data").GetProperty("transaction").GetProperty("balance_after_minutes").GetInt32());
        Assert.Equal(HttpStatusCode.Created, overtime.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var problems = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "minutes_delta", "bucket", "type", "entry_date", "reason" })
        {
            Assert.True(problems.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPerson.StatusCode);

        using var balance = await member.GetAtAsync($"{Base}/time-bank/me");
        using var asOwner = await owner.GetAtAsync($"{Base}/time-bank/{memberId}");
        using var foreign = await member.GetAtAsync($"{Base}/time-bank/{Guid.NewGuid()}");
        using var badId = await owner.GetAtAsync($"{Base}/time-bank/nope");
        using var ledger = await member.GetAtAsync($"{Base}/time-bank/me/ledger");
        using var filtered = await owner.GetAtAsync($"{Base}/time-bank/{memberId}/ledger?bucket=gleitzeit&type=manual_adjustment&from=2026-01-01&to=2026-12-31&per_page=1");
        using var overtimeOnly = await owner.GetAtAsync($"{Base}/time-bank/{memberId}/ledger?bucket=ueberzeit_arg");
        using var badFilter = await owner.GetAtAsync($"{Base}/time-bank/{memberId}/ledger?bucket=nope&type=nope&from=x&to=y");
        using var foreignLedger = await member.GetAtAsync($"{Base}/time-bank/{Guid.NewGuid()}/ledger");

        var bank = (await balance.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(60, bank.GetProperty("ledger").GetProperty("gleitzeit_balance_minutes").GetInt32());
        Assert.Equal(20, bank.GetProperty("ledger").GetProperty("ueberzeit_arg_balance_minutes").GetInt32());
        Assert.Equal(3, bank.GetProperty("transactions").GetArrayLength());
        Assert.Equal("Ada Rossi", bank.GetProperty("employee").GetProperty("full_name").GetString());
        Assert.Equal(HttpStatusCode.OK, asOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);
        Assert.Equal(3, (await ledger.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await overtimeOnly.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreignLedger.StatusCode);
    }

    /// <summary>An employee asks for a correction, the office approves or rejects it, and a decided request stays decided.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Corrections_AreRequested_ApprovedAndRejected()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttFix");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-fix@example.test");

        using var invalid = await member.PostAsJsonAsync($"{Base}/corrections", new { work_date = "nope", requested_event_type = "lunch", requested_work_mode = "x", reason_code = "y", notes = 3 });
        using var empty = await member.PostAsJsonAsync($"{Base}/corrections", new { });
        using var noDuration = await member.PostAsJsonAsync($"{Base}/corrections", new { work_date = "2026-03-04", requested_event_type = "simplified_daily_entry", requested_work_mode = "on_site_office", reason_code = "other", requested_duration_minutes = 2000 });
        using var outside = await member.PostAsJsonAsync($"{Base}/corrections", Correction("2026-03-03", "2026-03-09T07:00:00Z"));
        using var future = await member.PostAsJsonAsync($"{Base}/corrections", Correction("2099-03-03", "2099-03-03T07:00:00Z"));
        using var requested = await member.PostAsJsonAsync($"{Base}/corrections", Correction("2026-03-03", "2026-03-03T07:00:00Z"));
        using var twice = await member.PostAsJsonAsync($"{Base}/corrections", Correction("2026-03-03", "2026-03-03T07:00:00Z"));
        using var daily = await member.PostAsJsonAsync($"{Base}/corrections", new { work_date = "2026-03-04", requested_event_type = "simplified_daily_entry", requested_duration_minutes = 480, requested_work_mode = "remote_smart_working", reason_code = "other", notes = "Whole day" });
        using var onBehalf = await owner.PostAsJsonAsync($"{Base}/corrections", new { employee_id = memberId, work_date = "2026-03-05", requested_event_type = "clock_in", requested_timestamp = "2026-03-05T07:00:00Z", requested_work_mode = "on_site_office", reason_code = "badge_malfunction" });
        using var foreign = await member.PostAsJsonAsync($"{Base}/corrections", new { employee_id = Guid.NewGuid(), work_date = "2026-03-03", requested_event_type = "clock_in", requested_timestamp = "2026-03-03T07:00:00Z", requested_work_mode = "on_site_office", reason_code = "other" });
        using var byReader = await reader.PostAsJsonAsync($"{Base}/corrections", Correction("2026-03-03", "2026-03-03T07:00:00Z"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var problems = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "work_date", "requested_event_type", "requested_work_mode", "reason_code", "notes" })
        {
            Assert.True(problems.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await noDuration.ReadJsonAsync()).HasError("requested_duration_minutes"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.Created, requested.StatusCode);
        var pending = (await requested.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("pending", pending.GetProperty("status").GetString());
        Assert.Equal("clock_in", pending.GetProperty("requested_event_type").GetString());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.Created, daily.StatusCode);
        Assert.Equal(HttpStatusCode.Created, onBehalf.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);

        var firstId = pending.Id();
        var secondId = (await daily.ReadJsonAsync()).GetProperty("data").Id();
        var thirdId = (await onBehalf.ReadJsonAsync()).GetProperty("data").Id();
        using var mine = await member.GetAtAsync($"{Base}/corrections");
        using var all = await owner.GetAtAsync($"{Base}/corrections?status=pending&per_page=2");
        using var ofEmployee = await owner.GetAtAsync($"{Base}/corrections?employee_id={memberId}");
        using var badStatus = await owner.GetAtAsync($"{Base}/corrections?status=bogus&employee_id=nope");
        using var foreignList = await member.GetAtAsync($"{Base}/corrections?employee_id={Guid.NewGuid()}");

        Assert.Equal(3, (await mine.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(3, (await ofEmployee.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        // Whoever is not of the personnel office gets the own requests, whatever employee is asked
        Assert.Equal(3, (await foreignList.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var approveByMember = await member.PostAsJsonAsync($"{Base}/corrections/{firstId}/approve", new { });
        using var approveMissing = await owner.PostAsJsonAsync($"{Base}/corrections/{Guid.NewGuid()}/approve", new { });
        using var approve = await owner.PostAsJsonAsync($"{Base}/corrections/{firstId}/approve", new { });
        using var approveAgain = await owner.PostAsJsonAsync($"{Base}/corrections/{firstId}/approve", new { });
        using var rejectDecided = await owner.PostAsJsonAsync($"{Base}/corrections/{firstId}/reject", new { rejection_reason = "Too late" });
        using var rejectBlank = await owner.PostAsJsonAsync($"{Base}/corrections/{secondId}/reject", new { });
        using var rejectShort = await owner.PostAsJsonAsync($"{Base}/corrections/{secondId}/reject", new { rejection_reason = "no" });
        using var rejectByMember = await member.PostAsJsonAsync($"{Base}/corrections/{secondId}/reject", new { rejection_reason = "Not credible" });
        using var rejectMissing = await owner.PostAsJsonAsync($"{Base}/corrections/{Guid.NewGuid()}/reject", new { rejection_reason = "Not credible" });
        using var reject = await owner.PostAsJsonAsync($"{Base}/corrections/{secondId}/reject", new { rejection_reason = "Not credible" });
        using var approveOnBehalf = await owner.PostAsJsonAsync($"{Base}/corrections/{thirdId}/approve", new { });

        Assert.Equal(HttpStatusCode.Forbidden, approveByMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, approveMissing.StatusCode);
        var approved = (await approve.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", approved.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("resulting_event_id").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, approveAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, rejectDecided.StatusCode);
        Assert.True((await rejectBlank.ReadJsonAsync()).HasError("rejection_reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectShort.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, rejectByMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, rejectMissing.StatusCode);
        var rejected = (await reject.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", rejected.GetProperty("status").GetString());
        Assert.Equal("Not credible", rejected.GetProperty("rejection_reason").GetString());
        Assert.Equal(HttpStatusCode.OK, approveOnBehalf.StatusCode);

        using var day = await owner.GetAtAsync($"{Base}/timesheets/daily/2026-03-03?employee_id={memberId}");
        using var onBehalfDay = await owner.GetAtAsync($"{Base}/timesheets/daily/2026-03-05?employee_id={memberId}");
        var events = (await day.ReadJsonAsync()).GetProperty("data").GetProperty("events");
        Assert.Equal(1, events.GetArrayLength());
        Assert.True(events[0].GetProperty("is_manual_correction").GetBoolean());
        Assert.Equal(1, (await onBehalfDay.ReadJsonAsync()).GetProperty("data").GetProperty("events").GetArrayLength());
    }

    /// <summary>The month is closed for the employees without findings, the others are reported as blocked, and a closed day stays closed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MonthlyClose_ClosesCleanMonths_AndBlocksTheOthers()
    {
        var world = await factory.SeedPurchasesWorldAsync("AttClose");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await HireAsync(owner, memberId, "ada-close@example.test");
        foreach (var (kind, at) in new[] { ("clock_in", "2026-02-02T07:00:00Z"), ("break_start", "2026-02-02T11:00:00Z"), ("break_end", "2026-02-02T12:00:00Z"), ("clock_out", "2026-02-02T16:00:00Z") })
        {
            using var entry = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, kind, at));
            Assert.Equal(HttpStatusCode.Created, entry.StatusCode);
        }

        using var forgotten = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "clock_in", "2026-03-03T07:00:00Z"));
        using var invalid = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 1999, month = 13, default_mode = "x", employee_ids = new[] { "nope" } });
        using var badAllocation = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 2, allocations = new[] { new { employee_id = memberId, mode = "x", approved_minutes = -1 }, new { employee_id = memberId, mode = "payroll_payout", approved_minutes = 5 } } });
        using var noEmployees = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 2, employee_ids = Array.Empty<Guid>() });
        using var duplicates = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 2, employee_ids = new[] { memberId, memberId } });
        using var byMember = await member.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 2 });
        using var unfinished = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2099, month = 12, employee_ids = new[] { memberId } });
        using var anomalies = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 3, employee_ids = new[] { memberId } });
        using var unknown = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 2, employee_ids = new[] { Guid.NewGuid() } });
        using var overApproved = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 2, employee_ids = new[] { memberId }, allocations = new[] { new { employee_id = memberId, mode = "payroll_payout", approved_minutes = 10 } } });
        using var closed = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 2, employee_ids = new[] { memberId }, default_mode = "time_bank_gleitzeit" });
        using var again = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 2, employee_ids = new[] { memberId } });
        using var nobody = await owner.PostAsJsonAsync($"{Base}/timesheets/monthly-close", new { year = 2026, month = 1 });

        Assert.Equal(HttpStatusCode.Created, forgotten.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var problems = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "year", "month", "default_mode" })
        {
            Assert.True(problems.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badAllocation.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noEmployees.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicates.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal("month_not_finished", BlockedCodes(await unfinished.ReadJsonAsync()).Single());
        Assert.Equal("month_has_anomalies", BlockedCodes(await anomalies.ReadJsonAsync()).Single());
        Assert.Equal("employee_not_found", BlockedCodes(await unknown.ReadJsonAsync()).Single());
        Assert.Equal("approved_exceeds_overtime", BlockedCodes(await overApproved.ReadJsonAsync()).Single());
        var result = (await closed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, result.GetProperty("blocked").GetArrayLength());
        var one = result.GetProperty("closed").EnumerateArray().Single();
        Assert.Equal(memberId.ToString(), one.GetProperty("employee_id").GetString());
        Assert.Equal("time_bank_gleitzeit", one.GetProperty("compensation_mode").GetString());
        Assert.Equal(0, one.GetProperty("payout_minutes").GetInt32());
        Assert.Equal("month_already_closed", BlockedCodes(await again.ReadJsonAsync()).Single());
        Assert.Equal(HttpStatusCode.OK, nobody.StatusCode);

        using var closedMonth = await owner.GetAtAsync($"{Base}/timesheets/monthly?year=2026&month=2&employee_id={memberId}");
        using var closedEntry = await owner.PostAsJsonAsync($"{Base}/manual-entry", Entry(memberId, "clock_in", "2026-02-03T07:00:00Z"));
        var month = (await closedMonth.ReadJsonAsync()).GetProperty("data");
        Assert.NotEqual(JsonValueKind.Null, month.GetProperty("closure").ValueKind);
        var closedDay = month.GetProperty("days").EnumerateArray().Single(d => string.Equals(d.GetProperty("date").GetString(), "2026-02-02", StringComparison.Ordinal));
        Assert.Equal("closed_for_payroll", closedDay.GetProperty("timesheet").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, closedEntry.StatusCode);

        var closedSheet = closedDay.GetProperty("timesheet").Id();
        using var validateClosed = await owner.PostAsJsonAsync($"{Base}/timesheets/{closedSheet}/validate", new { });
        Assert.Equal(HttpStatusCode.Conflict, validateClosed.StatusCode);
    }

    private static object Entry(Guid employeeId, string kind, string at) =>
        new { employee_id = employeeId, event_type = kind, occurred_at = at, reason = Reason };

    private static object Correction(string day, string at) =>
        new { work_date = day, requested_event_type = "clock_in", requested_timestamp = at, requested_work_mode = "on_site_office", reason_code = "forgot_to_clock" };

    private static string[] BlockedCodes(JsonElement body) =>
        [.. body.GetProperty("data").GetProperty("blocked").EnumerateArray().Select(b => b.GetProperty("code").GetString()!)];

    private static async Task<string> HireAsync(HttpClient client, Guid userId, string email)
    {
        var hired = await client.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = email, base_annual_salary = 52000, weekly_hours = 40, hire_date = "2026-01-01", user_id = userId });
        return hired.Id();
    }

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);
}
