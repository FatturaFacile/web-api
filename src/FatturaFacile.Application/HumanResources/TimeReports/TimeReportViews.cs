// <copyright file="TimeReportViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.TimeTracking;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Builds the views of the working time evaluation.</summary>
public static class TimeReportViews
{
    private const string DayFormat = "yyyy-MM-dd";

    /// <summary>Builds the view of a report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="workLocationDays">The worked days by work location.</param>
    /// <returns>The view.</returns>
    public static TimeReportDto View(WorkingTimeReport report, IReadOnlyDictionary<string, int> workLocationDays)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(workLocationDays);
        return new TimeReportDto
        {
            EmployeeId = report.EmployeeId,
            EmployeeName = report.EmployeeName,
            RecordingMode = report.RecordingMode,
            From = report.From.ToString(DayFormat, CultureInfo.InvariantCulture),
            To = report.To.ToString(DayFormat, CultureInfo.InvariantCulture),
            Days = [.. report.Days.Select(ViewDay)],
            Weeks = [.. report.Weeks.Select(x => new TimeReportWeekDto(x.WeekStart.ToString(DayFormat, CultureInfo.InvariantCulture), x.WorkedMinutes, x.LegalMaximumMinutes, x.StatutoryOvertimeMinutes))],
            WorkedMinutes = report.WorkedMinutes,
            TargetMinutes = report.TargetMinutes,
            CreditedMinutes = report.CreditedMinutes,
            BalanceMinutes = report.BalanceMinutes,
            Balance = WorkingTimeReport.FormatMinutes(report.BalanceMinutes),
            StatutoryOvertimeMinutes = report.StatutoryOvertimeMinutes,
            StatutoryOvertimeBeforeMinutes = report.StatutoryOvertimeBeforeMinutes,
            StatutoryOvertimeYearMinutes = report.StatutoryOvertimeYearMinutes,
            StatutoryOvertimeCapMinutes = report.StatutoryOvertimeCapMinutes,
            DaysWithIssues = report.DaysWithIssues,
            Issues = [.. report.Issues],
            WorkLocationDays = workLocationDays,
        };
    }

    /// <summary>Writes a wall clock time of the records as ISO 8601 with its offset.</summary>
    /// <param name="wall">The local time.</param>
    /// <returns>The text ("2026-12-18T10:30:00+01:00").</returns>
    public static string LocalInstant(DateTime wall) =>
        TimeClock.TryParse(wall.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture), out var utc)
            ? TimeClock.Format(utc)
            : wall.ToString("s", CultureInfo.InvariantCulture);

    private static TimeReportDayDto ViewDay(WorkingDayResult day) => new()
    {
        Date = day.Date.ToString(DayFormat, CultureInfo.InvariantCulture),
        FirstIn = day.FirstIn is { } first ? LocalInstant(first) : null,
        LastOut = day.LastOut is { } last ? LocalInstant(last) : null,
        WorkedMinutes = day.WorkedMinutes,
        BreakMinutes = day.BreakMinutes,
        TargetMinutes = day.TargetMinutes,
        CreditedMinutes = day.CreditedMinutes,
        BalanceMinutes = day.BalanceMinutes,
        NightMinutes = day.NightMinutes,
        SundayWork = day.SundayWork,
        RestBeforeMinutes = day.RestBeforeMinutes,
        Absence = day.Absence,
        Issues = [.. day.Issues],
    };
}
