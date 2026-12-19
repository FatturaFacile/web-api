// <copyright file="TeleworkThresholdMonitor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// The teleworking ratio of the IT-CH agreement: the days worked from Italy over the effective working days of the calendar
/// year, pro-rated for hire and termination and for the part-time percentage. Beyond 25 % the worker loses the frontier status
/// and the employer risks a permanent establishment and a change of social security (EU Reg. 883/2004). The projected ratio
/// measures the remote days against the whole year (the days still to come count as office days) and drives the level.
/// </summary>
public static class TeleworkThresholdMonitor
{
    /// <summary>Summarizes the ledger of a worker in a year.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="employmentFrom">The day the employment starts.</param>
    /// <param name="employmentTo">The day the employment ends.</param>
    /// <param name="fteRatio">The part-time percentage as a ratio.</param>
    /// <param name="logs">The days logged.</param>
    /// <param name="rules">The rules of the year.</param>
    /// <returns>The summary.</returns>
    public static FrontierTeleworkSummaryDto Summarize(int year, DateOnly? employmentFrom, DateOnly? employmentTo, decimal fteRatio, IReadOnlyList<FrontierWorkEntry> logs, FrontierRules rules)
    {
        ArgumentNullException.ThrowIfNull(logs);
        ArgumentNullException.ThrowIfNull(rules);
        var remote = 0m;
        var swiss = 0m;
        var effective = 0m;
        var leave = 0m;
        foreach (var log in logs.Where(entry => entry.Date.Year == year))
        {
            if (string.Equals(log.Location, PayrollFrontierWorkLocations.LeaveHoliday, StringComparison.Ordinal))
            {
                leave += log.Fraction;
                continue;
            }

            effective += log.Fraction;
            remote += string.Equals(log.Location, PayrollFrontierWorkLocations.ItalyRemote, StringComparison.Ordinal) ? log.Fraction : 0m;
            swiss += PayrollFrontierWorkLocations.IsSwissWork(log.Location) ? log.Fraction : 0m;
        }

        var expected = ExpectedWorkingDays(year, employmentFrom, employmentTo, fteRatio);
        var baseDays = FrontierDecimals.Max(FrontierDecimals.Max(0m, expected - leave), effective);
        var ratio = effective > 0m ? Percent(remote, effective) : 0m;
        var annual = baseDays > 0m ? Percent(remote, baseDays) : 0m;
        var allowed = FrontierDecimals.Round(baseDays * rules.BreachPercent / 100m);
        var level = Level(baseDays > 0m ? remote * 100m / baseDays : 0m, rules);
        return new FrontierTeleworkSummaryDto
        {
            FteRatio = (double)fteRatio,
            ExpectedWorkingDays = (double)FrontierDecimals.Round(expected),
            TotalWorkingDays = (double)FrontierDecimals.Round(effective),
            RemoteDays = (double)FrontierDecimals.Round(remote),
            ChDays = (double)FrontierDecimals.Round(swiss),
            LeaveDays = (double)FrontierDecimals.Round(leave),
            RemoteRatioPercent = (double)ratio,
            ProjectedRatioPercent = (double)annual,
            AllowedRemoteDays = (double)allowed,
            RemainingRemoteDays = (double)FrontierDecimals.Max(0m, FrontierDecimals.Round(allowed - remote)),
            Level = level,
        };
    }

    /// <summary>Gets the level of a ratio: ok below 20 %, warning from 20 %, critical from 23 %, breach from 25 %.</summary>
    /// <param name="percent">The ratio in percent.</param>
    /// <param name="rules">The rules of the year.</param>
    /// <returns>The level.</returns>
    public static string Level(decimal percent, FrontierRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return percent switch
        {
            _ when percent >= rules.BreachPercent => FrontierTeleworkLevels.Breach,
            _ when percent >= rules.CriticalPercent => FrontierTeleworkLevels.Critical,
            _ when percent >= rules.WarningPercent => FrontierTeleworkLevels.Warning,
            _ => FrontierTeleworkLevels.Ok,
        };
    }

    /// <summary>Counts the weekdays of the employment inside the year, times the part-time percentage.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="employmentFrom">The day the employment starts.</param>
    /// <param name="employmentTo">The day the employment ends.</param>
    /// <param name="fteRatio">The part-time percentage as a ratio.</param>
    /// <returns>The expected working days.</returns>
    public static decimal ExpectedWorkingDays(int year, DateOnly? employmentFrom, DateOnly? employmentTo, decimal fteRatio)
    {
        var yearStart = new DateOnly(year, 1, 1);
        var yearEnd = new DateOnly(year, 12, 31);
        var from = employmentFrom is { } start && start > yearStart ? start : yearStart;
        var to = employmentTo is { } end && end < yearEnd ? end : yearEnd;
        var weekdays = 0;
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            weekdays += day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? 0 : 1;
        }

        return FrontierDecimals.Round(weekdays * fteRatio);
    }

    private static decimal Percent(decimal part, decimal whole) => FrontierDecimals.Round(part * 100m / whole);
}
