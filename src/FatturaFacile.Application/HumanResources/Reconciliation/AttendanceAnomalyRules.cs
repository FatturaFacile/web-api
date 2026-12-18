// <copyright file="AttendanceAnomalyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>
/// The rules of the monthly payroll reconciliation: pure functions from the working time of an employee to the anomalies found.
/// The reference values are not legal advice; the collective agreement of the company may set other limits.
/// </summary>
public static class AttendanceAnomalyRules
{
    private const string DayFormat = "yyyy-MM-dd";
    private const string TimeFormat = "HH:mm";
    private const string RuleKey = "rule";

    /// <summary>Finds the clock ins without a clock out and the clock outs without a clock in.</summary>
    /// <param name="punches">The clock events in local time.</param>
    /// <param name="from">The first day of the month.</param>
    /// <param name="to">The last day of the month.</param>
    /// <param name="today">Today; an open entry of today is not yet an anomaly.</param>
    /// <returns>The anomalies of the month.</returns>
    public static IReadOnlyList<AnomalyFinding> UnpairedPunches(IEnumerable<ReconciliationPunch> punches, DateOnly from, DateOnly to, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(punches);
        var found = new List<AnomalyFinding>();
        var open = false;
        DateTime? openSince = null;
        foreach (var punch in punches.OrderBy(x => x.At))
        {
            // Breaks do not change whether the employee is clocked in, so only entries and exits are paired.
            if (string.Equals(punch.Type, ClockEventTypes.In, StringComparison.Ordinal))
            {
                if (open && openSince is { } previous)
                {
                    found.Add(Punch(ReconciliationAnomalyCodes.MissingClockOut, previous, "clock_in_followed_by_clock_in"));
                }

                (open, openSince) = (true, punch.At);
            }
            else if (string.Equals(punch.Type, ClockEventTypes.Out, StringComparison.Ordinal))
            {
                if (!open)
                {
                    found.Add(Punch(ReconciliationAnomalyCodes.OrphanClockOut, punch.At, "clock_out_without_clock_in"));
                }

                (open, openSince) = (false, null);
            }
        }

        if (open && openSince is { } last && DateOnly.FromDateTime(last) < today)
        {
            found.Add(Punch(ReconciliationAnomalyCodes.MissingClockOut, last, "clock_in_without_clock_out"));
        }

        return [.. found.Where(x => x.Date is { } date && string.CompareOrdinal(date, Format(from)) >= 0 && string.CompareOrdinal(date, Format(to)) <= 0)];
    }

    /// <summary>Finds the past days that were scheduled and have neither a record nor an absence.</summary>
    /// <param name="days">The days.</param>
    /// <param name="today">Today.</param>
    /// <returns>The anomalies.</returns>
    public static IReadOnlyList<AnomalyFinding> ScheduledWithoutRecord(IEnumerable<ReconciliationDay> days, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(days);
        return
        [
            .. days.Where(x => x.Date < today && x.PlannedMinutes > 0 && x.WorkedMinutes == 0 && x.Absence is null)
                .Select(x => Finding(ReconciliationAnomalyCodes.ScheduledWithoutRecord, Format(x.Date), ("planned_minutes", x.PlannedMinutes))),
        ];
    }

    /// <summary>Finds the days that follow a Swiss daily rest below the limits (art. 15a ArG).</summary>
    /// <param name="days">The days.</param>
    /// <returns>The anomalies.</returns>
    public static IReadOnlyList<AnomalyFinding> SwissDailyRest(IEnumerable<ReconciliationDay> days)
    {
        ArgumentNullException.ThrowIfNull(days);
        var found = new List<AnomalyFinding>();
        foreach (var day in days.Where(x => x.RestBeforeMinutes is not null))
        {
            var rest = day.RestBeforeMinutes!.Value;
            if (rest < ReconciliationLimits.SwissRestViolationMinutes)
            {
                found.Add(Finding(ReconciliationAnomalyCodes.DailyRestViolation, Format(day.Date), ("rest_minutes", rest), (RuleKey, "ArG art. 15a"), ("threshold_minutes", ReconciliationLimits.SwissRestViolationMinutes)));
            }
            else if (rest < ReconciliationLimits.SwissRestReducedMinutes)
            {
                found.Add(Finding(ReconciliationAnomalyCodes.DailyRestReduced, Format(day.Date), ("rest_minutes", rest), (RuleKey, "ArG art. 15a"), ("threshold_minutes", ReconciliationLimits.SwissRestReducedMinutes)));
            }
        }

        return found;
    }

    /// <summary>Finds the weeks above the legal weekly maximum (art. 9 ArG).</summary>
    /// <param name="weeks">The weeks.</param>
    /// <param name="from">The first day of the month.</param>
    /// <returns>The anomalies.</returns>
    public static IReadOnlyList<AnomalyFinding> SwissWeeklyLimit(IEnumerable<ReconciliationWeek> weeks, DateOnly from)
    {
        ArgumentNullException.ThrowIfNull(weeks);
        return
        [
            .. weeks.Where(x => x.WorkedMinutes > x.LegalMaximumMinutes)
                .Select(x => Finding(
                    ReconciliationAnomalyCodes.WeeklyLimitExceeded,
                    Format(x.WeekStart > from ? x.WeekStart : from),
                    ("week_start", Format(x.WeekStart)),
                    ("worked_minutes", x.WorkedMinutes),
                    ("legal_maximum_minutes", x.LegalMaximumMinutes),
                    (RuleKey, "ArG art. 9"))),
        ];
    }

    /// <summary>Finds the days without the mandatory break (art. 15 ArG).</summary>
    /// <param name="userId">The user.</param>
    /// <param name="days">The days.</param>
    /// <returns>The anomalies.</returns>
    public static IReadOnlyList<AnomalyFinding> SwissBreaks(Guid userId, IEnumerable<ReconciliationDay> days)
    {
        ArgumentNullException.ThrowIfNull(days);
        var records = days.Select(x => new DailyTimeRecord { UserId = userId, WorkDate = x.Date, WorkedMinutes = x.WorkedMinutes, BreakMinutes = x.BreakMinutes });
        return
        [
            .. SwitzerlandComplianceCalculator.CheckDailyBreaks(records).Select(x => Finding(
                ReconciliationAnomalyCodes.BreakMissing,
                x.Date,
                ("worked_minutes", (int)Math.Round((x.WorkedHours ?? 0m) * 60m, MidpointRounding.AwayFromZero)),
                ("required_break_minutes", x.RequiredBreakMinutes),
                ("actual_break_minutes", x.ActualBreakMinutes),
                (RuleKey, "ArG art. 15"))),
        ];
    }

    /// <summary>Finds the Italian daily rests below 11 hours between the last exit of a day and the first entry of the next (art. 7 D.Lgs. 66/2003).</summary>
    /// <param name="days">The days.</param>
    /// <returns>The anomalies.</returns>
    public static IReadOnlyList<AnomalyFinding> ItalianDailyRest(IEnumerable<ReconciliationDay> days)
    {
        ArgumentNullException.ThrowIfNull(days);
        var found = new List<AnomalyFinding>();
        DateTime? lastOut = null;
        foreach (var day in days.Where(x => x.FirstIn is not null && x.LastOut is not null).OrderBy(x => x.Date))
        {
            if (lastOut is { } previous)
            {
                var rest = (int)Math.Round((day.FirstIn!.Value - previous).TotalMinutes, MidpointRounding.AwayFromZero);
                if (rest < ReconciliationLimits.ItalianRestMinutes)
                {
                    found.Add(Finding(
                        ReconciliationAnomalyCodes.DailyRestViolation,
                        Format(DateOnly.FromDateTime(day.FirstIn.Value)),
                        ("rest_minutes", rest),
                        ("threshold_minutes", ReconciliationLimits.ItalianRestMinutes),
                        (RuleKey, "D.Lgs. 66/2003 art. 7")));
                }
            }

            lastOut = day.LastOut;
        }

        return found;
    }

    /// <summary>Finds an average week above 48 hours over the days of the month (art. 4 D.Lgs. 66/2003).</summary>
    /// <param name="userId">The user.</param>
    /// <param name="days">The days.</param>
    /// <returns>The anomalies.</returns>
    public static IReadOnlyList<AnomalyFinding> ItalianWeeklyAverage(Guid userId, IReadOnlyCollection<ReconciliationDay> days)
    {
        ArgumentNullException.ThrowIfNull(days);
        if (days.Count == 0)
        {
            return [];
        }

        var records = days.Select(x => new DailyTimeRecord { UserId = userId, WorkDate = x.Date, WorkedMinutes = x.WorkedMinutes });
        return
        [
            .. ItalyComplianceCalculator.CheckWeekly48Hours(records).Select(x => Finding(
                ReconciliationAnomalyCodes.Weekly48hAverageExceeded,
                x.Date,
                ("average_weekly_minutes", (int)Math.Round((x.ActualHours ?? 0m) * 60m, MidpointRounding.AwayFromZero)),
                ("limit_minutes", ReconciliationLimits.ItalianWeeklyAverageMinutes),
                (RuleKey, "D.Lgs. 66/2003 art. 4"))),
        ];
    }

    /// <summary>Finds the overtime anomalies of the month.</summary>
    /// <param name="facts">The overtime figures.</param>
    /// <returns>The anomalies.</returns>
    public static IReadOnlyList<AnomalyFinding> Overtime(OvertimeFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var found = new List<AnomalyFinding>();
        var swiss = string.Equals(facts.Jurisdiction, TimeJurisdictions.Switzerland, StringComparison.Ordinal);
        if (swiss && facts.StatutoryCapMinutes > 0 && facts.StatutoryYearMinutes > facts.StatutoryCapMinutes)
        {
            found.Add(Finding(ReconciliationAnomalyCodes.StatutoryOvertimeCapExceeded, date: null, ("year_minutes", facts.StatutoryYearMinutes), ("cap_minutes", facts.StatutoryCapMinutes), (RuleKey, "ArG art. 12")));
        }

        if (!swiss && facts.YearToDateMinutes is { } yearToDate && yearToDate > ReconciliationLimits.ItalianAnnualOvertimeMinutes)
        {
            found.Add(Finding(ReconciliationAnomalyCodes.OvertimeAnnualLimitExceeded, date: null, ("year_minutes", yearToDate), ("limit_minutes", ReconciliationLimits.ItalianAnnualOvertimeMinutes), (RuleKey, "D.Lgs. 66/2003 art. 5")));
        }

        if (facts.Tiers.Count == 0 && facts.TargetSurplusMinutes >= ReconciliationLimits.WithoutRuleMinimumMinutes)
        {
            found.Add(Finding(ReconciliationAnomalyCodes.OvertimeWithoutRule, date: null, ("surplus_minutes", facts.TargetSurplusMinutes)));
        }

        found.AddRange(facts.Tiers
            .Where(x => x.Minutes > 0 && string.IsNullOrWhiteSpace(x.WageTypeCode))
            .Select(x => Finding(ReconciliationAnomalyCodes.OvertimeRuleWithoutWageType, date: null, ("rule_code", x.RuleCode), ("minutes", x.Minutes))));
        return found;
    }

    /// <summary>Finds the leave requests that overlap each other and the approved leave on days with recorded work.</summary>
    /// <param name="requests">The leave requests of the month.</param>
    /// <param name="workedMinutesByDate">The minutes worked by day.</param>
    /// <param name="from">The first day of the month.</param>
    /// <param name="to">The last day of the month.</param>
    /// <returns>The anomalies.</returns>
    public static IReadOnlyList<AnomalyFinding> LeaveOverlaps(IEnumerable<ReconciliationLeave> requests, IReadOnlyDictionary<DateOnly, int> workedMinutesByDate, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(requests);
        ArgumentNullException.ThrowIfNull(workedMinutesByDate);
        var sorted = requests.OrderBy(x => x.Start).ThenBy(x => x.Id).ToList();
        var found = new List<AnomalyFinding>();
        for (var i = 0; i < sorted.Count; i++)
        {
            for (var j = i + 1; j < sorted.Count; j++)
            {
                var start = sorted[i].Start > sorted[j].Start ? sorted[i].Start : sorted[j].Start;
                var end = sorted[i].End < sorted[j].End ? sorted[i].End : sorted[j].End;
                if (start <= end)
                {
                    found.Add(Finding(
                        ReconciliationAnomalyCodes.LeaveOverlap,
                        Format(start > from ? start : from),
                        ("request_ids", new[] { sorted[i].Id, sorted[j].Id }),
                        ("overlap_from", Format(start)),
                        ("overlap_to", Format(end))));
                }
            }
        }

        foreach (var request in sorted.Where(x => string.Equals(x.Status, LeaveRequestStatuses.Approved, StringComparison.Ordinal)))
        {
            var first = request.Start > from ? request.Start : from;
            var last = request.End < to ? request.End : to;
            var dates = workedMinutesByDate.Where(x => x.Value > 0 && x.Key >= first && x.Key <= last).Select(x => x.Key).Order().ToList();
            if (dates.Count > 0)
            {
                found.Add(Finding(ReconciliationAnomalyCodes.LeaveOverlapsAttendance, Format(dates[0]), ("request_id", request.Id), ("dates", dates.ConvertAll(Format))));
            }
        }

        return found;
    }

    private static string Format(DateOnly day) => day.ToString(DayFormat, CultureInfo.InvariantCulture);

    private static AnomalyFinding Punch(string code, DateTime at, string reason) =>
        Finding(code, Format(DateOnly.FromDateTime(at)), ("at", at.ToString(TimeFormat, CultureInfo.InvariantCulture)), ("reason", reason));

    private static AnomalyFinding Finding(string code, string? date, params (string Key, object? Value)[] details)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (key, value) in details)
        {
            values[key] = value;
        }

        return new AnomalyFinding(code, date, values);
    }
}
