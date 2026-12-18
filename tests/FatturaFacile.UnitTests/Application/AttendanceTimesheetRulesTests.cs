// <copyright file="AttendanceTimesheetRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Attendance;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The labour law evaluation, the overtime split, the weekly rest, the workday walk, the vocabularies and the validators of the timesheets.</summary>
public sealed class AttendanceTimesheetRulesTests
{
    private static readonly Guid UserId = Guid.NewGuid();

    /// <summary>The Swiss break grows with the worked minutes.</summary>
    /// <param name="worked">The worked minutes.</param>
    /// <param name="expected">The required break.</param>
    [Theory]
    [InlineData(330, 0)]
    [InlineData(331, 15)]
    [InlineData(421, 30)]
    [InlineData(541, 60)]
    public void SwissBreak_FollowsTheWorkedMinutes(int worked, int expected) => Assert.Equal(expected, AttLaborEvaluator.SwissRequiredBreak(worked));

    /// <summary>A missing break is a violation, unless the company deducts it, and a missing clock out is a warning.</summary>
    [Fact]
    public void Swiss_JudgesTheBreakAndTheClockOut()
    {
        var violation = AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 0));
        var deducted = AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 10, autoDeduct: true));
        var forgotten = AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 30, missingClockOut: true));
        var fine = AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 30));

        var shortfall = Assert.Single(violation.Anomalies);
        Assert.Equal(AttAnomalyCodes.ChArgArt15BreakShortfall, shortfall.Code);
        Assert.True(shortfall.IsViolation);
        Assert.Equal("violation", shortfall.Severity);
        Assert.Equal(AttComplianceStatuses.Violation, violation.Status);
        Assert.Equal(30, violation.RequiredBreakMinutes);
        Assert.Equal(480, violation.NetWorkedMinutes);
        Assert.Equal(20, deducted.DeductedBreakMinutes);
        Assert.Equal(460, deducted.NetWorkedMinutes);
        Assert.Equal(AttComplianceStatuses.Warning, deducted.Status);
        Assert.False(Assert.Single(deducted.Anomalies).IsViolation);
        Assert.Equal("warning", Assert.Single(forgotten.Anomalies).Severity);
        Assert.Equal(AttAnomalyCodes.MissingClockOut, forgotten.Anomalies[0].Code);
        Assert.Empty(fine.Anomalies);
        Assert.Equal(AttComplianceStatuses.Compliant, fine.Status);
    }

    /// <summary>The simplified regime judges neither break nor rest, and the waiver keeps no hours at all.</summary>
    [Fact]
    public void Swiss_SimplifiedAndWaiver()
    {
        var simplified = AttLaborEvaluator.Evaluate(Day(worked: 600, breaks: 0, regime: AttRecordingRegimes.SimplifiedArt73b, weekBefore: 2000, previousEnd: At(-1, 22), firstIn: At(0, 6)));
        var waiver = AttLaborEvaluator.Evaluate(Day(worked: 600, breaks: 0, regime: AttRecordingRegimes.WaiverArt73a, mealVoucher: true));

        Assert.Empty(simplified.Anomalies);
        Assert.Equal(80, simplified.UeberstundenMinutes);
        Assert.Equal(0, simplified.UeberzeitMinutes);
        Assert.Empty(waiver.Anomalies);
        Assert.Equal(0, waiver.NetWorkedMinutes);
        Assert.False(waiver.MealVoucherEligible);
    }

    /// <summary>The week above the legal cap is a violation and the overtime splits into contractual and statutory.</summary>
    [Fact]
    public void Swiss_JudgesTheWeekAndTheRest()
    {
        var week = AttLaborEvaluator.Evaluate(Day(worked: 400, breaks: 30, weekBefore: 2500));
        var rest = AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 30, previousEnd: At(-1, 22), firstIn: At(0, 6)));

        Assert.Equal(AttAnomalyCodes.ChArgWeeklyMaxExceeded, Assert.Single(week.Anomalies).Code);
        Assert.Equal(180, week.UeberstundenMinutes);
        Assert.Equal(200, week.UeberzeitMinutes);
        var finding = Assert.Single(rest.Anomalies);
        Assert.Equal(AttAnomalyCodes.ChArgDailyRestUnder11h, finding.Code);
        Assert.Equal(480, finding.Params["rest_minutes"]);
    }

    /// <summary>The meal voucher needs the permission, a day on site or at a client, and enough minutes.</summary>
    [Fact]
    public void MealVoucher_NeedsEligibilityPlaceAndMinutes()
    {
        Assert.True(AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 30, mealVoucher: true)).MealVoucherEligible);
        Assert.True(AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 30, mealVoucher: true, mode: AttWorkModes.FieldClientSite)).MealVoucherEligible);
        Assert.False(AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 30, mealVoucher: true, mode: AttWorkModes.RemoteSmartWorking)).MealVoucherEligible);
        Assert.False(AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 30)).MealVoucherEligible);
        Assert.False(AttLaborEvaluator.Evaluate(Day(worked: 300, breaks: 0, mealVoucher: true)).MealVoucherEligible);
    }

    /// <summary>The telework quota of a cross-border commuter warns from 80% of the quota and fails above it.</summary>
    [Fact]
    public void Telework_WarnsAndFails()
    {
        var violation = AttLaborEvaluator.Telework(Quota(telework: 6, working: 20));
        var warning = AttLaborEvaluator.Telework(Quota(telework: 5, working: 20));

        Assert.True(violation!.IsViolation);
        Assert.Equal(30m, violation.Params["percentage"]);
        Assert.False(warning!.IsViolation);
        Assert.Null(AttLaborEvaluator.Telework(Quota(telework: 3, working: 20)));
        Assert.Null(AttLaborEvaluator.Telework(Quota(telework: 9, working: 9)));
        Assert.Null(AttLaborEvaluator.Telework(Quota(telework: 9, working: 20) with { CrossBorderCommuter = false }));
        Assert.Null(AttLaborEvaluator.Telework(Quota(telework: 9, working: 20) with { WorkMode = AttWorkModes.OnSiteOffice }));
        Assert.Throws<ArgumentNullException>(() => AttLaborEvaluator.Telework(null!));
        Assert.Throws<ArgumentNullException>(() => AttLaborEvaluator.Evaluate(null!));
    }

    /// <summary>The Italian law judges the break above six hours, the rest of 11 hours and the average week.</summary>
    [Fact]
    public void Italian_JudgesBreakRestAndAverage()
    {
        var italian = Day(worked: 400, breaks: 0) with { Jurisdiction = AttJurisdictions.Italy, Regime = null };
        var missing = AttLaborEvaluator.Evaluate(italian);
        var deducted = AttLaborEvaluator.Evaluate(italian with { AutoDeductMandatoryBreak = true });
        var rest = AttLaborEvaluator.Evaluate(italian with { WorkedMinutes = 300, FirstInAt = At(0, 6), PreviousShiftEndAt = At(-1, 23) });
        var average = AttLaborEvaluator.Evaluate(italian with { WorkedMinutes = 480, BreakMinutes = 30, RollingWindowMinutesBefore = 50000 });
        var forgotten = AttLaborEvaluator.Evaluate(italian with { WorkedMinutes = 100, MissingClockOut = true });

        Assert.Equal(AttAnomalyCodes.ItDlgs66Break6hMissing, Assert.Single(missing.Anomalies).Code);
        Assert.Equal(10, missing.RequiredBreakMinutes);
        Assert.Equal(10, deducted.DeductedBreakMinutes);
        Assert.Equal(390, deducted.NetWorkedMinutes);
        Assert.Equal(AttAnomalyCodes.ItDlgs66Rest11hViolation, Assert.Single(rest.Anomalies).Code);
        Assert.Equal(AttAnomalyCodes.ItDlgs66Weekly48hAvgExceeded, Assert.Single(average.Anomalies).Code);
        Assert.Equal(AttAnomalyCodes.MissingClockOut, Assert.Single(forgotten.Anomalies).Code);
    }

    /// <summary>The Italian overtime counts the week, the annual cap and the weekly rest of 35 hours.</summary>
    [Fact]
    public void Italian_JudgesOvertimeCapAndWeeklyRest()
    {
        var italian = Day(worked: 480, breaks: 30) with { Jurisdiction = AttJurisdictions.Italy, Regime = null, WeeklyContractualMinutes = 2400 };
        var overtime = AttLaborEvaluator.Evaluate(italian with { WeekMinutesBefore = 2400, YtdOvertimeMinutesBefore = 14800 });
        var restShort = AttLaborEvaluator.Evaluate(italian with { MaxConsecutiveRestMinutesLast7Days = 1000 });
        var restFine = AttLaborEvaluator.Evaluate(italian with { MaxConsecutiveRestMinutesLast7Days = 2100 });
        var capOff = AttLaborEvaluator.Evaluate(italian with { WeekMinutesBefore = 2400, YtdOvertimeMinutesBefore = 14800, AnnualOvertimeCapMinutes = 0 });
        var outside = AttLaborEvaluator.Evaluate(italian with { OutsideGeofence = true });

        Assert.Equal(480, overtime.ItalianOvertimeMinutes);
        var cap = Assert.Single(overtime.Anomalies);
        Assert.Equal(AttAnomalyCodes.ItDlgs66AnnualOvertimeCapExceeded, cap.Code);
        Assert.Equal(280, cap.Params["exceeded_by_minutes"]);
        Assert.Equal(AttAnomalyCodes.ItDlgs66WeeklyRest35hViolation, Assert.Single(restShort.Anomalies).Code);
        Assert.Empty(restFine.Anomalies);
        Assert.Empty(capOff.Anomalies);
        Assert.Equal(AttAnomalyCodes.OutsideGeofence, Assert.Single(outside.Anomalies).Code);
        Assert.True(AttAnomalyCodes.NeedsReview(AttAnomalyCodes.OutsideGeofence));
        Assert.True(AttAnomalyCodes.NeedsReview(AttAnomalyCodes.MissingClockOut));
        Assert.False(AttAnomalyCodes.NeedsReview(AttAnomalyCodes.ChArgWeeklyMaxExceeded));
    }

    /// <summary>The overtime of a day is the difference of the week up to the day and up to the day before.</summary>
    [Fact]
    public void Overtime_SplitsTheWeek()
    {
        Assert.Equal((0, 0), AttOvertime.Swiss(0, 480, 2520, 2700));
        Assert.Equal((100, 180), AttOvertime.Swiss(2600, 280, 2520, 2700));
        Assert.Equal((0, 300), AttOvertime.Swiss(2800, 300, 2520, 2700));
        Assert.Equal((0, 0), AttOvertime.Swiss(2400, 100, 3000, 2700));
        Assert.Equal(0, AttOvertime.Italian(0, 480, 2400));
        Assert.Equal(480, AttOvertime.Italian(2400, 480, 2400));
        Assert.Equal(80, AttOvertime.Italian(2300, 180, 2400));
    }

    /// <summary>The longest rest of the window is found between the shifts and after the last one.</summary>
    [Fact]
    public void WeeklyRest_FindsTheLongestGap()
    {
        var end = new DateTime(2027, 3, 10, 17, 0, 0, DateTimeKind.Utc);
        var shifts = new List<(DateTime, DateTime)>
        {
            (new DateTime(2027, 3, 10, 8, 0, 0, DateTimeKind.Utc), end),
            (new DateTime(2027, 3, 5, 8, 0, 0, DateTimeKind.Utc), new DateTime(2027, 3, 5, 16, 0, 0, DateTimeKind.Utc)),
            (new DateTime(2027, 3, 8, 8, 0, 0, DateTimeKind.Utc), new DateTime(2027, 3, 8, 16, 0, 0, DateTimeKind.Utc)),
            (new DateTime(2027, 2, 1, 8, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 1, 16, 0, 0, DateTimeKind.Utc)),
        };

        Assert.Null(AttWeeklyRest.MaxConsecutiveRestMinutes([], end));
        Assert.Equal(3840, AttWeeklyRest.MaxConsecutiveRestMinutes(shifts, end));
        Assert.Equal(7 * 24 * 60, AttWeeklyRest.MaxConsecutiveRestMinutes([(new DateTime(2027, 3, 1, 8, 0, 0, DateTimeKind.Utc), new DateTime(2027, 3, 1, 9, 0, 0, DateTimeKind.Utc))], end));
        Assert.Throws<ArgumentNullException>(() => AttWeeklyRest.MaxConsecutiveRestMinutes(null!, end));
    }

    /// <summary>The walk adds the night, Sunday and holiday minutes of a shift, and reports a shift without a clock out.</summary>
    [Fact]
    public void Workdays_CountNightAndSundayMinutes()
    {
        var across = new[]
        {
            Event(ClockEventTypes.In, new DateTime(2027, 3, 13, 21, 0, 0, DateTimeKind.Utc)),
            Event(ClockEventTypes.Out, new DateTime(2027, 3, 13, 23, 30, 0, DateTimeKind.Utc)),
        };
        var open = new[]
        {
            Event(ClockEventTypes.In, new DateTime(2027, 3, 15, 7, 0, 0, DateTimeKind.Utc)),
            Event(ClockEventTypes.BreakStart, new DateTime(2027, 3, 15, 11, 0, 0, DateTimeKind.Utc)),
            Event(ClockEventTypes.BreakEnd, new DateTime(2027, 3, 15, 11, 30, 0, DateTimeKind.Utc)),
            Event(ClockEventTypes.Out, new DateTime(2027, 3, 15, 15, 0, 0, DateTimeKind.Utc)),
            Event(ClockEventTypes.In, new DateTime(2027, 3, 16, 7, 0, 0, DateTimeKind.Utc)),
            Event(ClockEventTypes.Out, new DateTime(2027, 3, 16, 7, 0, 0, DateTimeKind.Utc).AddMinutes(-5)),
            Event(ClockEventTypes.BreakStart, new DateTime(2027, 3, 16, 7, 10, 0, DateTimeKind.Utc)),
        };
        static bool Sunday(DateOnly day) => day.DayOfWeek == DayOfWeek.Sunday;

        var swiss = Assert.Single(AttendanceWorkdays.Calculate(across, AttJurisdictions.Switzerland, Sunday));
        var italian = Assert.Single(AttendanceWorkdays.Calculate(across, AttJurisdictions.Italy, Sunday));
        var days = AttendanceWorkdays.Calculate(open, AttJurisdictions.Switzerland, Sunday);

        Assert.Equal(new DateOnly(2027, 3, 13), swiss.Day);
        Assert.Equal(150, swiss.WorkedMinutes);
        Assert.Equal(90, swiss.NightMinutes);
        Assert.Equal(30, swiss.SundayHolidayMinutes);
        Assert.Equal(150, italian.NightMinutes);
        Assert.False(swiss.Open);
        Assert.Equal(2, days.Count);
        Assert.Equal(450, days[0].WorkedMinutes);
        Assert.Equal(30, days[0].BreakMinutes);
        Assert.False(days[0].Open);
        Assert.True(days[1].Open);
        Assert.Equal(10, days[1].WorkedMinutes);
        Assert.Throws<ArgumentNullException>(() => AttendanceWorkdays.Calculate(null!, "CH", Sunday));
        Assert.Throws<ArgumentNullException>(() => AttendanceWorkdays.Calculate([], "CH", null!));
    }

    /// <summary>The findings are stored as JSON and read back with their numbers.</summary>
    [Fact]
    public void AnomalyJson_RoundTrips()
    {
        var verdict = AttLaborEvaluator.Evaluate(Day(worked: 480, breaks: 0));

        var json = AttAnomalyJson.Write(verdict.Anomalies);
        var read = AttAnomalyJson.Read(json);

        Assert.Equal([AttAnomalyCodes.ChArgArt15BreakShortfall], AttAnomalyJson.Codes(json));
        Assert.Equal("violation", read[0].Severity);
        Assert.Equal("30", read[0].Params["required_minutes"].ToString());
        Assert.Empty(AttAnomalyJson.Read(null));
        Assert.Empty(AttAnomalyJson.Read(" "));
        Assert.Throws<ArgumentNullException>(() => AttAnomalyJson.Write(null!));
    }

    /// <summary>The vocabularies map the recording mode, the location, the source and the formats.</summary>
    [Fact]
    public void Vocabularies_MapTheNewValues()
    {
        Assert.Equal(AttRecordingRegimes.FullArt73, AttRecordingRegimes.FromMode("CH", "Detailed"));
        Assert.Equal(AttRecordingRegimes.SimplifiedArt73b, AttRecordingRegimes.FromMode("CH", "Simplified"));
        Assert.Equal(AttRecordingRegimes.WaiverArt73a, AttRecordingRegimes.FromMode("CH", "Waived"));
        Assert.Null(AttRecordingRegimes.FromMode("IT", "Waived"));
        Assert.Equal(AttWorkModes.RemoteSmartWorking, AttWorkModes.FromLocation("smart_working"));
        Assert.Equal(AttWorkModes.RemoteSmartWorking, AttWorkModes.FromLocation("remote"));
        Assert.Equal(AttWorkModes.FieldClientSite, AttWorkModes.FromLocation("client_site"));
        Assert.Equal(AttWorkModes.BusinessTrip, AttWorkModes.FromLocation("field"));
        Assert.Equal(AttWorkModes.OnSiteOffice, AttWorkModes.FromLocation(null));
        Assert.Equal(AttChannels.MobileApp, AttChannels.FromSource("mobile"));
        Assert.Equal(AttChannels.Kiosk, AttChannels.FromSource("badge"));
        Assert.Equal(AttChannels.Terminal, AttChannels.FromSource("terminal"));
        Assert.Equal(AttChannels.Correction, AttChannels.FromSource("manual"));
        Assert.Equal(AttChannels.Web, AttChannels.FromSource("spreadsheet"));
        Assert.Equal(4, AttTimesheetStatuses.All.Count);
        Assert.Equal(3, AttComplianceStatuses.All.Count);
        Assert.Equal(7, AttTransactionTypes.All.Count);
        Assert.Equal(5, AttTransactionTypes.Manual.Count);
        Assert.Equal(2, AttBuckets.All.Count);
        Assert.Equal(2, AttCompensationModes.All.Count);
        Assert.Equal(3, AttCorrectionStatuses.All.Count);
        Assert.Equal(5, AttCorrectionReasons.All.Count);
        Assert.Equal(5, AttCorrectionRules.EventTypes.Count);
        Assert.Equal("2027-03-04", AttendanceMappingHelpers.Day(new DateOnly(2027, 3, 4)));
        Assert.Null(AttendanceMappingHelpers.Instant(null));
        Assert.Equal("2027-03-04T09:30:00Z", AttendanceMappingHelpers.Instant(new DateTime(2027, 3, 4, 9, 30, 0, DateTimeKind.Utc)));
        Assert.Equal(2000, AttPeriodRules.MinYear);
        Assert.Equal(2100, AttPeriodRules.MaxYear);
    }

    /// <summary>The query validators keep the ranges and the vocabularies.</summary>
    [Fact]
    public void QueryValidators_CheckTheFilters()
    {
        var monthly = new GetMonthlyTimesheetQueryValidator();
        var ledger = new ListTimeBankLedgerQueryValidator();
        var corrections = new ListCorrectionsQueryValidator();

        Assert.True(monthly.Validate(new GetMonthlyTimesheetQuery(null, 2027, 3, "CH")).IsValid);
        var monthlyErrors = Fields(monthly, new GetMonthlyTimesheetQuery(null, 1999, 13, "DE"));
        Assert.Contains("year", monthlyErrors);
        Assert.Contains("month", monthlyErrors);
        Assert.Contains("jurisdiction", monthlyErrors);
        Assert.True(ledger.Validate(new ListTimeBankLedgerQuery(default!, null, "gleitzeit", "usage", new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 1))).IsValid);
        var ledgerErrors = Fields(ledger, new ListTimeBankLedgerQuery(default!, null, "x", "y", new DateOnly(2027, 2, 1), new DateOnly(2027, 1, 1)));
        Assert.Contains("bucket", ledgerErrors);
        Assert.Contains("type", ledgerErrors);
        Assert.Contains("to", ledgerErrors);
        Assert.True(corrections.Validate(new ListCorrectionsQuery(default!, null, "pending")).IsValid);
        Assert.Contains("status", Fields(corrections, new ListCorrectionsQuery(default!, null, "maybe")));
    }

    /// <summary>A manual posting needs a delta inside the limits and a reason, and checks the vocabularies.</summary>
    [Fact]
    public void AdjustmentValidator_ChecksThePosting()
    {
        var validator = new AdjustTimeBankCommandValidator();
        var valid = new AdjustTimeBankCommand { MinutesDelta = new(30), Reason = new("Correction"), Bucket = new("gleitzeit"), Type = new("accrual") };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Contains("minutes_delta", Fields(validator, new AdjustTimeBankCommand { Reason = new("x") }));
        Assert.Contains("minutes_delta", Fields(validator, valid with { MinutesDelta = new(0) }));
        Assert.Contains("minutes_delta", Fields(validator, valid with { MinutesDelta = new(60001) }));
        Assert.Contains("minutes_delta", Fields(validator, valid with { MinutesDelta = new(-60001) }));
        Assert.Contains("reason", Fields(validator, valid with { Reason = new(new string('r', 61)) }));
        Assert.Contains("reason", Fields(validator, valid with { Reason = default }));
        Assert.Contains("bucket", Fields(validator, valid with { Bucket = new("x") }));
        Assert.Contains("type", Fields(validator, valid with { Type = new("daily_delta") }));
        Assert.Contains("notes", Fields(validator, valid with { Notes = new(new string('n', 1001)) }));
        Assert.Contains("reference_type", Fields(validator, valid with { ReferenceType = new(new string('t', 61)) }));
    }

    /// <summary>The monthly close needs a period and checks the employees and the allocations.</summary>
    [Fact]
    public void CloseValidator_ChecksThePeriodAndAllocations()
    {
        var validator = new CloseMonthCommandValidator();
        var other = Guid.NewGuid();
        var valid = new CloseMonthCommand { Year = new(2027), Month = new(3), DefaultMode = new("payroll_payout"), EmployeeIds = new(new List<Guid> { UserId, other }), Allocations = [new AttAllocation { Index = 0, EmployeeId = new(UserId), Mode = new("time_bank_gleitzeit"), ApprovedMinutes = new(10) }] };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Contains("year", Fields(validator, new CloseMonthCommand()));
        Assert.Contains("month", Fields(validator, new CloseMonthCommand()));
        Assert.Contains("year", Fields(validator, valid with { Year = new(1999) }));
        Assert.Contains("month", Fields(validator, valid with { Month = new(13) }));
        Assert.Contains("default_mode", Fields(validator, valid with { DefaultMode = new("x") }));
        Assert.Contains("employee_ids", Fields(validator, valid with { EmployeeIds = new(new List<Guid>()) }));
        Assert.Contains("employee_ids", Fields(validator, valid with { EmployeeIds = new(new List<Guid> { UserId, UserId }) }));
        Assert.Contains("employee_ids", Fields(validator, valid with { EmployeeIds = new(Enumerable.Range(0, 1001).Select(_ => Guid.NewGuid()).ToList()) }));
        Assert.Contains("allocations", Fields(validator, valid with { Allocations = [.. Enumerable.Range(0, 1001).Select(i => new AttAllocation { Index = i, EmployeeId = new(Guid.NewGuid()), Mode = new("payroll_payout") })] }));
        var bad = Fields(validator, valid with { Allocations = [new AttAllocation { Index = 0 }, new AttAllocation { Index = 1, EmployeeId = new(UserId), Mode = new("x"), ApprovedMinutes = new(-1) }, new AttAllocation { Index = 2, EmployeeId = new(UserId), Mode = new("payroll_payout"), ApprovedMinutes = new(100001) }] });
        foreach (var key in new[] { "allocations.0.employee_id", "allocations.0.mode", "allocations.1.mode", "allocations.1.approved_minutes", "allocations.2.employee_id", "allocations.2.approved_minutes" })
        {
            Assert.Contains(key, bad);
        }
    }

    /// <summary>A correction needs a day, an event, its time or duration, a work mode and a reason.</summary>
    [Fact]
    public void CorrectionValidator_ChecksTheRequest()
    {
        var validator = new RequestCorrectionCommandValidator();
        var punch = new RequestCorrectionCommand { WorkDate = new(new DateOnly(2027, 3, 4)), RequestedEventType = new("clock_in"), RequestedTimestamp = new("2027-03-04T08:00"), RequestedWorkMode = new("on_site_office"), ReasonCode = new("forgot_to_clock") };
        var daily = punch with { RequestedEventType = new("simplified_daily_entry"), RequestedTimestamp = default, RequestedDurationMinutes = new(450) };

        Assert.True(validator.Validate(punch).IsValid);
        Assert.True(validator.Validate(daily).IsValid);
        var empty = Fields(validator, new RequestCorrectionCommand());
        foreach (var key in new[] { "work_date", "requested_event_type", "requested_timestamp", "requested_work_mode", "reason_code" })
        {
            Assert.Contains(key, empty);
        }

        Assert.Contains("requested_timestamp", Fields(validator, punch with { RequestedTimestamp = new("not a date") }));
        Assert.Contains("requested_duration_minutes", Fields(validator, daily with { RequestedDurationMinutes = default }));
        Assert.Contains("requested_duration_minutes", Fields(validator, daily with { RequestedDurationMinutes = new(1441) }));
        Assert.Contains("requested_duration_minutes", Fields(validator, punch with { RequestedDurationMinutes = new(-1) }));
        Assert.Contains("notes", Fields(validator, punch with { Notes = new(new string('n', 2001)) }));
        Assert.Contains("requested_event_type", Fields(validator, punch with { RequestedEventType = new("lunch") }));
    }

    /// <summary>A rejection needs a reason of three characters, a manual entry a reason of five.</summary>
    [Fact]
    public void ReasonValidators_KeepTheMinimumLength()
    {
        var reject = new RejectCorrectionCommandValidator();
        var manual = new RecordManualEntryCommandValidator();
        var entry = new RecordManualEntryCommand { EmployeeId = new(UserId), EventType = new("clock_out"), OccurredAt = new("2027-03-04T17:00"), Reason = new("Forgot the badge") };

        Assert.Contains("rejection_reason", Fields(reject, new RejectCorrectionCommand { RejectionReason = new("No") }));
        Assert.True(reject.Validate(new RejectCorrectionCommand { RejectionReason = new("Not true") }).IsValid);
        Assert.Contains("rejection_reason", Fields(reject, new RejectCorrectionCommand()));
        Assert.Contains("rejection_reason", Fields(reject, new RejectCorrectionCommand { RejectionReason = new(new string('r', 1001)) }));
        Assert.True(manual.Validate(entry).IsValid);
        Assert.Contains("reason", Fields(manual, entry with { Reason = new("abcd") }));
        Assert.Contains("reason", Fields(manual, entry with { Reason = default }));
        Assert.Contains("employee_id", Fields(manual, entry with { EmployeeId = default }));
        Assert.Contains("event_type", Fields(manual, entry with { EventType = new("simplified_daily_entry") }));
        Assert.Contains("occurred_at", Fields(manual, entry with { OccurredAt = new("x") }));
        Assert.Contains("occurred_at", Fields(manual, entry with { OccurredAt = default }));
        Assert.Contains("work_mode", Fields(manual, entry with { WorkMode = new("x") }));
        Assert.Contains("note", Fields(new ValidateTimesheetCommandValidator(), new ValidateTimesheetCommand { Note = new(new string('n', 1001)) }));
        Assert.True(new ValidateTimesheetCommandValidator().Validate(new ValidateTimesheetCommand()).IsValid);
        Assert.Throws<ArgumentNullException>(() => AttCorrectionRules.CheckInstant(null!, "x", default, required: false));
    }

    private static HashSet<string> Fields<T>(FluentValidation.IValidator<T> validator, T command) =>
        [.. validator.Validate(command).Errors.Select(e => e.PropertyName)];

    private static DateTime At(int dayOffset, int hour) => new DateTime(2027, 3, 10, 0, 0, 0, DateTimeKind.Utc).AddDays(dayOffset).AddHours(hour);

    private static ClockEvent Event(string type, DateTime at) => new() { UserId = UserId, EventType = type, OccurredAt = at };

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder with optional facts.")]
    private static AttLaborInput Day(
        int worked,
        int breaks,
        bool autoDeduct = false,
        bool missingClockOut = false,
        string regime = AttRecordingRegimes.FullArt73,
        int weekBefore = 0,
        DateTime? previousEnd = null,
        DateTime? firstIn = null,
        bool mealVoucher = false,
        string mode = AttWorkModes.OnSiteOffice) => new()
        {
            Jurisdiction = AttJurisdictions.Switzerland,
            Regime = regime,
            WorkMode = mode,
            WorkedMinutes = worked,
            BreakMinutes = breaks,
            AutoDeductMandatoryBreak = autoDeduct,
            MissingClockOut = missingClockOut,
            WeekMinutesBefore = weekBefore,
            PreviousShiftEndAt = previousEnd,
            FirstInAt = firstIn,
            WeeklyContractualMinutes = 2520,
            SwissMaxWeeklyLegalMinutes = 2700,
            MealVoucherEligible = mealVoucher,
            MealVoucherMinWorkedMinutes = 360,
        };

    private static AttLaborInput Quota(int telework, int working) => new()
    {
        Jurisdiction = AttJurisdictions.Switzerland,
        WorkMode = AttWorkModes.RemoteSmartWorking,
        CrossBorderCommuter = true,
        TeleworkMaxPercentage = 25m,
        TeleworkDaysYtd = telework,
        WorkingDaysYtd = working,
    };
}
