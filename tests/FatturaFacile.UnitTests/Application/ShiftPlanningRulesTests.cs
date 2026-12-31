// <copyright file="ShiftPlanningRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The labour rules, supplements, calendars and value types of shift planning.</summary>
public sealed class ShiftPlanningRulesTests
{
    private const string Ch = RosterJurisdictions.Switzerland;
    private const string It = RosterJurisdictions.Italy;

    private static readonly Guid Employee = Guid.NewGuid();

    /// <summary>Easter Sunday is computed with the Gregorian rule.</summary>
    [Fact]
    public void EasterSunday_FollowsTheGregorianRule()
    {
        Assert.Equal(new DateOnly(2024, 3, 31), RosterHolidayCalendar.EasterSunday(2024));
        Assert.Equal(new DateOnly(2025, 4, 20), RosterHolidayCalendar.EasterSunday(2025));
        Assert.Equal(new DateOnly(2026, 4, 5), RosterHolidayCalendar.EasterSunday(2026));
    }

    /// <summary>The Swiss and Italian national holidays differ.</summary>
    [Fact]
    public void Holidays_AreThoseOfTheJurisdiction()
    {
        var swiss = RosterHolidayCalendar.Holidays(Ch, 2025);
        var italian = RosterHolidayCalendar.Holidays(It, 2025);
        Assert.Contains(new DateOnly(2025, 4, 18), swiss);
        Assert.Contains(new DateOnly(2025, 5, 29), swiss);
        Assert.Contains(new DateOnly(2025, 6, 9), swiss);
        Assert.Contains(new DateOnly(2025, 8, 1), swiss);
        Assert.DoesNotContain(new DateOnly(2025, 4, 25), swiss);
        Assert.Contains(new DateOnly(2025, 4, 25), italian);
        Assert.Contains(new DateOnly(2025, 4, 21), italian);
        Assert.Contains(new DateOnly(2025, 6, 2), italian);
        Assert.DoesNotContain(new DateOnly(2025, 8, 1), italian);
        Assert.True(RosterHolidayCalendar.IsHoliday(Ch, new DateOnly(2025, 12, 26)));
        Assert.False(RosterHolidayCalendar.IsHoliday(Ch, new DateOnly(2025, 12, 27)));
    }

    /// <summary>Local times convert to UTC with the winter and summer offsets, and a skipped hour moves on.</summary>
    [Fact]
    public void Zones_ConvertLocalTimesToUtc()
    {
        Assert.Equal(new DateTime(2025, 1, 13, 7, 0, 0, DateTimeKind.Utc), RosterZones.ToUtc(Ch, new DateOnly(2025, 1, 13), new TimeOnly(8, 0)));
        Assert.Equal(new DateTime(2025, 7, 14, 6, 0, 0, DateTimeKind.Utc), RosterZones.ToUtc(Ch, new DateOnly(2025, 7, 14), new TimeOnly(8, 0)));
        Assert.Equal(new DateTime(2025, 7, 14, 6, 0, 0, DateTimeKind.Utc), RosterZones.ToUtc(It, new DateOnly(2025, 7, 14), new TimeOnly(8, 0)));
        Assert.Equal(new DateTime(2025, 3, 30, 1, 30, 0, DateTimeKind.Utc), RosterZones.ToUtc(Ch, new DateOnly(2025, 3, 30), new TimeOnly(2, 30)));
        Assert.Equal(new DateOnly(2025, 1, 14), RosterZones.LocalDay(Ch, new DateTime(2025, 1, 13, 23, 30, 0, DateTimeKind.Utc)));
        Assert.Equal(new DateOnly(2025, 1, 13), RosterZones.WeekStart(Ch, new DateTime(2025, 1, 19, 12, 0, 0, DateTimeKind.Utc)));
        Assert.Equal(new DateTime(2025, 1, 12, 23, 0, 0, DateTimeKind.Utc), RosterZones.StartOfDayUtc(Ch, new DateOnly(2025, 1, 13)));
        Assert.Equal(0L, RosterZones.Seconds(DateTime.UnixEpoch));
    }

    /// <summary>The worked minutes exclude the break and an overlap needs shared time.</summary>
    [Fact]
    public void PlannedShift_CountsWorkedMinutes_AndOverlaps()
    {
        var first = Shift(Ch, new DateOnly(2025, 1, 13), 8, 8, breakMinutes: 30);
        var touching = Shift(Ch, new DateOnly(2025, 1, 13), 16, 8);
        var inside = Shift(Ch, new DateOnly(2025, 1, 13), 12, 2);
        Assert.Equal(450, first.WorkedMinutes);
        Assert.False(first.Overlaps(touching));
        Assert.True(first.Overlaps(inside));
        Assert.Equal(0, (first with { BreakMinutes = 600 }).WorkedMinutes);
    }

    /// <summary>The Swiss rest rules warn once a week for a reduced rest and block below eight hours.</summary>
    [Fact]
    public void Switzerland_DailyRest_WarnsWhenReduced_AndBlocksWhenShort()
    {
        var strategy = new ChRosterLaborStrategy();
        var candidate = Shift(Ch, new DateOnly(2025, 1, 14), 8, 8);

        var reduced = strategy.Validate(candidate, [Shift(Ch, new DateOnly(2025, 1, 13), 14, 8)], regularNightWork: false);
        var warning = Assert.Single(reduced);
        Assert.Equal("CH.DAILY_REST_REDUCED", warning.RuleCode);
        Assert.False(warning.IsBlocking);
        Assert.Equal("SHIFT_PLANNING.RULE_CH_DAILY_REST_REDUCED", warning.TranslationKey);
        Assert.Equal("before", warning.Params["side"]);
        Assert.Equal(600, warning.Params["rest_minutes"]);

        var tooShort = strategy.Validate(candidate, [Shift(Ch, new DateOnly(2025, 1, 13), 18, 8)], regularNightWork: false);
        Assert.Equal(RosterIssueSeverities.BlockingError, Assert.Single(tooShort).Severity);

        var enough = strategy.Validate(candidate, [Shift(Ch, new DateOnly(2025, 1, 13), 8, 8)], regularNightWork: false);
        Assert.Empty(enough);

        var after = strategy.Validate(candidate, [Shift(Ch, new DateOnly(2025, 1, 14), 21, 4)], regularNightWork: false);
        Assert.Equal("after", Assert.Single(after).Params["side"]);
    }

    /// <summary>A second reduced rest around the shift turns both into blocking findings.</summary>
    [Fact]
    public void Switzerland_TwoReducedRests_AreBlocking()
    {
        var strategy = new ChRosterLaborStrategy();
        var candidate = Shift(Ch, new DateOnly(2025, 1, 14), 8, 8);
        var before = Shift(Ch, new DateOnly(2025, 1, 13), 14, 8);
        var after = Shift(Ch, new DateOnly(2025, 1, 15), 2, 4);
        var issues = strategy.Validate(candidate, [before, after], regularNightWork: false);
        Assert.Equal(2, issues.Count);
        Assert.All(issues, i => Assert.True(i.IsBlocking));
        Assert.All(issues, i => Assert.Equal("CH.DAILY_REST_11H", i.RuleCode));
    }

    /// <summary>More than six working days in a row are refused.</summary>
    [Fact]
    public void Switzerland_SeventhConsecutiveDay_IsBlocking()
    {
        var strategy = new ChRosterLaborStrategy();
        var week = Enumerable.Range(13, 5).Select(day => Shift(Ch, new DateOnly(2025, 1, day), 8, 8)).ToList();
        var saturday = Shift(Ch, new DateOnly(2025, 1, 18), 8, 8);
        Assert.DoesNotContain(strategy.Validate(saturday, week, regularNightWork: false), i => string.Equals(i.RuleCode, "CH.MAX_CONSECUTIVE_DAYS", StringComparison.Ordinal));
        week.Add(saturday);
        var sunday = Shift(Ch, new DateOnly(2025, 1, 19), 8, 8);
        var seventh = strategy.Validate(sunday, week, regularNightWork: false).Single(i => string.Equals(i.RuleCode, "CH.MAX_CONSECUTIVE_DAYS", StringComparison.Ordinal));
        Assert.True(seventh.IsBlocking);
        Assert.Equal(7, seventh.Params["consecutive_days"]);
        Assert.Equal(6, seventh.Params["maximum_days"]);
    }

    /// <summary>Sunday work needs a permit and a compensatory rest day around the Sunday.</summary>
    [Fact]
    public void Switzerland_SundayWork_NeedsAPermit_AndACompensatoryRest()
    {
        var strategy = new ChRosterLaborStrategy();
        var sunday = Shift(Ch, new DateOnly(2025, 1, 19), 8, 8);
        var permit = Assert.Single(strategy.Validate(sunday, [], regularNightWork: false));
        Assert.Equal("CH.SUNDAY_WORK_PERMIT", permit.RuleCode);

        var around = Enumerable.Range(1, 6).SelectMany(offset => new[] { -offset, offset })
            .Select(offset => Shift(Ch, new DateOnly(2025, 1, 19).AddDays(offset), 8, 8))
            .ToList();
        var issues = strategy.Validate(sunday, around, regularNightWork: false);
        var compensatory = issues.Single(i => string.Equals(i.RuleCode, "CH.SUNDAY_COMPENSATORY_REST", StringComparison.Ordinal));
        Assert.Equal("2025-01-19", compensatory.Params["sunday"]);

        var saturdayNight = new RosterPlannedShift(null, Employee, RosterZones.ToUtc(Ch, new DateOnly(2025, 1, 18), new TimeOnly(23, 0)), RosterZones.ToUtc(Ch, new DateOnly(2025, 1, 19), new TimeOnly(7, 0)), 0, false, true);
        Assert.Contains(strategy.Validate(saturdayNight, [], regularNightWork: false), i => string.Equals(i.RuleCode, "CH.SUNDAY_WORK_PERMIT", StringComparison.Ordinal));
        Assert.Empty(strategy.Validate(Shift(Ch, new DateOnly(2025, 1, 14), 8, 8), [], regularNightWork: false));
    }

    /// <summary>The Swiss supplements: 25 percent for temporary night work, a time compensation for regular night work, 50 percent on Sundays and holidays.</summary>
    [Fact]
    public void Switzerland_Surcharges_FollowTheLabourAct()
    {
        var strategy = new ChRosterLaborStrategy();
        var night = Shift(Ch, new DateOnly(2025, 1, 14), 22, 8, breakMinutes: 30);

        var temporary = strategy.CalculateSurcharges(night, regularNightWork: false);
        Assert.Equal(450, temporary.WorkedMinutes);
        Assert.Equal(390, temporary.NightMinutes);
        Assert.Equal(25m, temporary.NightWageSurchargePercent);
        Assert.Equal(0, temporary.NightTimeCompensationMinutes);
        Assert.Equal(["night"], temporary.Tags);

        var regular = strategy.CalculateSurcharges(night, regularNightWork: true);
        Assert.Null(regular.NightWageSurchargePercent);
        Assert.Equal(39, regular.NightTimeCompensationMinutes);

        var sunday = strategy.CalculateSurcharges(Shift(Ch, new DateOnly(2025, 1, 19), 8, 8), regularNightWork: false);
        Assert.Equal(480, sunday.SundayMinutes);
        Assert.Equal(50m, sunday.SundayWageSurchargePercent);
        Assert.Equal(["sunday"], sunday.Tags);

        var holiday = strategy.CalculateSurcharges(Shift(Ch, new DateOnly(2025, 12, 25), 8, 8), regularNightWork: false);
        Assert.Equal(480, holiday.HolidayMinutes);
        Assert.Equal(50m, holiday.HolidayWageSurchargePercent);
        Assert.Equal(["holiday"], holiday.Tags);

        var onCall = strategy.CalculateSurcharges(Shift(Ch, new DateOnly(2025, 1, 14), 22, 4, onCall: true, nightApplicable: false), regularNightWork: false);
        Assert.Equal(240, onCall.OnCallMinutes);
        Assert.Equal(0, onCall.NightMinutes);
        Assert.Null(onCall.NightWageSurchargePercent);
        Assert.Equal(["on_call"], onCall.Tags);

        var nothing = strategy.CalculateSurcharges(Shift(Ch, new DateOnly(2025, 1, 14), 8, 8, breakMinutes: 600), regularNightWork: false);
        Assert.Equal(0, nothing.WorkedMinutes);
        Assert.Empty(nothing.Tags);
    }

    /// <summary>Italy requires eleven hours of daily rest and warns about long night work.</summary>
    [Fact]
    public void Italy_DailyRest_IsBlocking_AndLongNightWorkWarns()
    {
        var strategy = new ItRosterLaborStrategy();
        var candidate = Shift(It, new DateOnly(2025, 1, 14), 8, 8);
        var before = strategy.Validate(candidate, [Shift(It, new DateOnly(2025, 1, 13), 14, 8)], regularNightWork: false);
        var rest = before.Single(i => string.Equals(i.RuleCode, "IT.DAILY_REST_11H", StringComparison.Ordinal));
        Assert.True(rest.IsBlocking);
        Assert.Equal("before", rest.Params["side"]);
        Assert.Contains(strategy.Validate(candidate, [Shift(It, new DateOnly(2025, 1, 14), 20, 8)], regularNightWork: false), i => string.Equals(i.RuleCode, "IT.DAILY_REST_11H", StringComparison.Ordinal) && string.Equals((string)i.Params["side"]!, "after", StringComparison.Ordinal));

        var longNight = Shift(It, new DateOnly(2025, 1, 14), 20, 10);
        var warning = strategy.Validate(longNight, [], regularNightWork: false).Single(i => string.Equals(i.RuleCode, "IT.NIGHT_WORK_MAX_8H", StringComparison.Ordinal));
        Assert.False(warning.IsBlocking);
        Assert.Equal(600, warning.Params["worked_minutes"]);
        Assert.DoesNotContain(strategy.Validate(Shift(It, new DateOnly(2025, 1, 14), 22, 8), [], regularNightWork: false), i => string.Equals(i.RuleCode, "IT.NIGHT_WORK_MAX_8H", StringComparison.Ordinal));
    }

    /// <summary>The weekly rest is met, missing with a free day (warning) or missing altogether (blocking).</summary>
    [Fact]
    public void Italy_WeeklyRest_IsMet_Missing_OrBlocking()
    {
        var strategy = new ItRosterLaborStrategy();
        var monday = new DateOnly(2025, 1, 13);
        RosterPlannedShift Day(int offset) => Shift(It, monday.AddDays(offset), 8, 8);

        var fiveDays = new List<RosterPlannedShift> { Day(-1), Day(1), Day(2), Day(3), Day(4), Day(7) };
        Assert.DoesNotContain(strategy.Validate(Day(0), fiveDays, regularNightWork: false), i => i.RuleCode.StartsWith("IT.WEEKLY", StringComparison.Ordinal));

        var everyDay = new List<RosterPlannedShift> { Day(-1), Day(1), Day(2), Day(3), Day(4), Day(5), Day(6), Day(7) };
        var blocking = strategy.Validate(Day(0), everyDay, regularNightWork: false).Single(i => i.RuleCode.StartsWith("IT.WEEKLY", StringComparison.Ordinal));
        Assert.Equal("IT.WEEKLY_REST_24H", blocking.RuleCode);
        Assert.True(blocking.IsBlocking);
        Assert.Equal("2025-01-13", blocking.Params["week_start"]);

        var tight = new List<RosterPlannedShift>
        {
            Day(-1),
            Shift(It, monday.AddDays(1), 15, 8),
            Shift(It, monday.AddDays(3), 0, 8),
            Day(4),
            Day(5),
            Day(6),
            Day(7),
        };
        var warning = strategy.Validate(Day(0), tight, regularNightWork: false).Single(i => i.RuleCode.StartsWith("IT.WEEKLY", StringComparison.Ordinal));
        Assert.Equal("IT.WEEKLY_REST_35H", warning.RuleCode);
        Assert.False(warning.IsBlocking);
    }

    /// <summary>The Italian supplements are the collective agreement defaults.</summary>
    [Fact]
    public void Italy_Surcharges_UseTheDefaults()
    {
        var strategy = new ItRosterLaborStrategy();
        var night = strategy.CalculateSurcharges(Shift(It, new DateOnly(2025, 1, 14), 20, 10), regularNightWork: false);
        Assert.Equal(480, night.NightMinutes);
        Assert.Equal(25m, night.NightWageSurchargePercent);
        var sunday = strategy.CalculateSurcharges(Shift(It, new DateOnly(2025, 1, 19), 8, 8), regularNightWork: false);
        Assert.Equal(30m, sunday.SundayWageSurchargePercent);
        var holiday = strategy.CalculateSurcharges(Shift(It, new DateOnly(2025, 4, 25), 8, 8), regularNightWork: false);
        Assert.Equal(480, holiday.HolidayMinutes);
        Assert.Equal(50m, holiday.HolidayWageSurchargePercent);
        var plain = strategy.CalculateSurcharges(Shift(It, new DateOnly(2025, 1, 14), 8, 8, onCall: true), regularNightWork: false);
        Assert.Null(plain.NightWageSurchargePercent);
        Assert.Equal(480, plain.OnCallMinutes);
    }

    /// <summary>The strategy of a jurisdiction is selected, Switzerland by default.</summary>
    [Fact]
    public void Strategies_AreSelectedByJurisdiction()
    {
        Assert.IsType<ItRosterLaborStrategy>(RosterLaborStrategies.For(It));
        Assert.IsType<ChRosterLaborStrategy>(RosterLaborStrategies.For(Ch));
        Assert.IsType<ChRosterLaborStrategy>(RosterLaborStrategies.For("XX"));
        Assert.Equal(Ch, RosterLaborStrategies.For("XX").Jurisdiction);
    }

    /// <summary>A template ending before it starts falls on the next day; a skipped hour moves on.</summary>
    [Fact]
    public void TemplateTimes_HandleOvernightShifts()
    {
        var night = new RosterShiftTemplate { Code = "N", StartTime = new TimeOnly(22, 0), EndTime = new TimeOnly(6, 0), BreakMinutes = 30, IsOnCall = true, NightSurchargeApplicable = false };
        var (start, end) = RosterTemplateTimes.InstantsOn(Ch, night, new DateOnly(2025, 1, 14));
        Assert.Equal(new DateTime(2025, 1, 14, 21, 0, 0, DateTimeKind.Utc), start);
        Assert.Equal(new DateTime(2025, 1, 15, 5, 0, 0, DateTimeKind.Utc), end);
        var planned = RosterTemplateTimes.Plan(Ch, night, new DateOnly(2025, 1, 14), Employee, assignmentId: null);
        Assert.Equal(30, planned.BreakMinutes);
        Assert.True(planned.IsOnCall);
        Assert.False(planned.NightSurchargeApplicable);
        Assert.Equal(450, planned.WorkedMinutes);
        var early = new RosterShiftTemplate { StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(14, 0) };
        Assert.Equal(new DateTime(2025, 1, 14, 13, 0, 0, DateTimeKind.Utc), RosterTemplateTimes.InstantsOn(Ch, early, new DateOnly(2025, 1, 14)).End);
        Assert.Throws<ArgumentNullException>(() => RosterTemplateTimes.InstantsOn(Ch, null!, new DateOnly(2025, 1, 14)));
    }

    /// <summary>A finding carries its severity, translation key and figures; the breakdown and findings survive the JSON columns.</summary>
    [Fact]
    public void IssuesAndSurcharges_RoundTripThroughJson()
    {
        var blocking = RosterIssue.Blocking("SKILL.MISSING", ("required_skill_id", Guid.Empty));
        var warning = RosterIssue.Warning("LEAVE.PENDING_CONFLICT");
        Assert.True(blocking.IsBlocking);
        Assert.Equal("SHIFT_PLANNING.RULE_SKILL_MISSING", blocking.TranslationKey);
        Assert.False(warning.IsBlocking);
        Assert.Empty(warning.Params);
        Assert.Throws<ArgumentException>(() => RosterIssue.Blocking(" "));
        Assert.Throws<ArgumentNullException>(() => RosterIssue.Warning("X", null!));

        var read = RosterJson.ReadIssues(RosterJson.WriteIssues([blocking, warning]));
        Assert.Equal(["SKILL.MISSING", "LEAVE.PENDING_CONFLICT"], [.. read.Select(i => i.RuleCode)]);
        Assert.True(read[0].IsBlocking);
        Assert.Empty(RosterJson.ReadIssues(null));
        Assert.Empty(RosterJson.ReadIssues("not json"));

        var surcharges = new RosterSurcharges { WorkedMinutes = 450, NightMinutes = 390, NightWageSurchargePercent = 25m, SundayMinutes = 10, HolidayMinutes = 20, OnCallMinutes = 30 };
        var restored = RosterJson.ReadSurcharges(RosterJson.WriteSurcharges(surcharges));
        Assert.Equal(surcharges, restored with { });
        Assert.Equal(["night", "sunday", "holiday", "on_call"], restored.Tags);
        Assert.Equal(0, RosterJson.ReadSurcharges(null).WorkedMinutes);
        Assert.Equal(7, RosterSurcharges.None(7).WorkedMinutes);

        Assert.Equal("Early", RosterJson.ReadNames(/*lang=json,strict*/ "{\"en\":\"Early\",\"it\":\"Mattina\"}")["en"]);
        Assert.Empty(RosterJson.ReadNames(null));
        Assert.Empty(RosterJson.ReadNames("[]"));
    }

    /// <summary>The report tells blocking findings from warnings.</summary>
    [Fact]
    public void Report_SplitsBlockingFindingsFromWarnings()
    {
        var report = new RosterComplianceReport([RosterIssue.Blocking("A.B"), RosterIssue.Warning("C.D")], RosterSurcharges.None(), 12.5m);
        Assert.True(report.HasBlocking);
        Assert.Equal("A.B", Assert.Single(report.BlockingIssues()).RuleCode);
        Assert.Equal("C.D", Assert.Single(report.WarningIssues()).RuleCode);
        var empty = RosterComplianceReport.Empty();
        Assert.False(empty.HasBlocking);
        Assert.Equal(0m, empty.EstimatedLaborCost);
    }

    /// <summary>A list window starts today and lasts thirty days unless given, and never ends before it starts.</summary>
    [Fact]
    public void Window_DefaultsToThirtyDays_AndRejectsAReversedRange()
    {
        var today = new DateOnly(2025, 1, 13);
        Assert.Equal((today, today.AddDays(30)), RosterWindow.Resolve(null, null, today));
        Assert.Equal((new DateOnly(2025, 2, 1), new DateOnly(2025, 3, 3)), RosterWindow.Resolve(new DateOnly(2025, 2, 1), null, today));
        Assert.Equal((today, new DateOnly(2025, 1, 20)), RosterWindow.Resolve(null, new DateOnly(2025, 1, 20), today));
        Assert.Equal((today, today), RosterWindow.Resolve(today, today, today));
        Assert.Equal("roster_window_reversed", Assert.ThrowsAny<FatturaFacile.Domain.Exceptions.FieldRuleViolationException>(() => RosterWindow.Resolve(today, today.AddDays(-1), today)).Code);
    }

    /// <summary>The compliance exception carries the findings.</summary>
    [Fact]
    public void ComplianceException_CarriesTheFindings()
    {
        var issues = new[] { RosterIssue.Blocking("SCHEDULE.OVERLAP") };
        var exception = new RosterComplianceException(issues);
        Assert.Equal(RosterComplianceException.ProblemCode, exception.Code);
        Assert.Same(issues, exception.Issues);
        Assert.Throws<ArgumentNullException>(() => new RosterComplianceException(null!));
    }

    /// <summary>Every business error has its own code, status class and message.</summary>
    [Fact]
    public void Errors_HaveStableCodes()
    {
        FatturaFacile.Domain.Exceptions.DomainException[] errors =
        [
            RosterErrors.NoEmployee(), RosterErrors.NotYourShift(), RosterErrors.SwapNotOffered(), RosterErrors.AssignmentNotFound(),
            RosterErrors.PeriodNotFound(), RosterErrors.TemplateNotFound(), RosterErrors.SwapNotFound(), RosterErrors.SwapShiftGone(),
            RosterErrors.ShiftTaken(), RosterErrors.SwapAlreadyOpen(), RosterErrors.SwapNotPending(), RosterErrors.PeriodLocked(),
            RosterErrors.DateOutsidePeriod(), RosterErrors.ClaimNeedsPublished(), RosterErrors.SwapNeedsPublished(), RosterErrors.ShiftStarted(),
            RosterErrors.SwapWithSelf(), RosterErrors.CounterShiftNotPeers(), RosterErrors.UnknownReference("employee_id"), RosterErrors.WindowReversed(),
        ];
        Assert.All(errors, e => Assert.StartsWith("roster_", e.Code, StringComparison.Ordinal));
        Assert.Equal(errors.Length, errors.Select(e => e.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.Throws<ArgumentException>(() => RosterErrors.UnknownReference(" "));
    }

    /// <summary>The shared statuses are consistent.</summary>
    [Fact]
    public void Statuses_AreConsistent()
    {
        Assert.Equal(["published", "locked"], RosterStatuses.VisibleToEmployees);
        Assert.Contains(RosterStatuses.Draft, RosterStatuses.All);
        Assert.Equal(["weekly", "monthly"], RosterPeriodTypes.All);
        Assert.Equal(["CH", "IT"], RosterJurisdictions.All);
        Assert.Equal(["pending_peer_acceptance", "pending_manager_approval"], RosterSwapStatuses.Open);
        Assert.Equal(4, RosterSwapStatuses.All.Count);
    }

    private static RosterPlannedShift Shift(string jurisdiction, DateOnly day, int hour, int hours, int breakMinutes = 0, bool onCall = false, bool nightApplicable = true)
    {
        var start = RosterZones.ToUtc(jurisdiction, day, new TimeOnly(hour, 0));
        return new RosterPlannedShift(Guid.NewGuid(), Employee, start, start.AddHours(hours), breakMinutes, onCall, nightApplicable);
    }
}
