// <copyright file="ItalyComplianceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Checks the Italian rules of D.Lgs. 66/2003 against clock events and daily records.</summary>
public static class ItalyComplianceCalculator
{
    private const double RestMinimumSeconds = 11 * 3600;

    private const double WeeklyMaximumHours = 48d;

    private const decimal WeeklyMaximumLimit = 48m;

    /// <summary>Finds the working periods separated by less than 11 hours of rest (art. 7).</summary>
    /// <param name="events">The valid clock events.</param>
    /// <returns>The violations.</returns>
    public static IReadOnlyList<TimeComplianceAlertDto> CheckRestPeriods(IEnumerable<ClockEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        List<TimeComplianceAlertDto> violations = [];
        foreach (var user in events.GroupBy(x => x.UserId))
        {
            ClockEvent? lastOut = null;
            foreach (var clockEvent in user.OrderBy(x => x.OccurredAt).ThenBy(x => x.CreatedAt).ThenBy(x => x.Id))
            {
                if (string.Equals(clockEvent.EventType, ClockEventTypes.Out, StringComparison.Ordinal))
                {
                    lastOut = clockEvent;
                }
                else if (string.Equals(clockEvent.EventType, ClockEventTypes.In, StringComparison.Ordinal) && lastOut is not null)
                {
                    var gap = (clockEvent.OccurredAt - lastOut.OccurredAt).TotalSeconds;
                    if (gap < RestMinimumSeconds)
                    {
                        violations.Add(new TimeComplianceAlertDto
                        {
                            Type = "rest_11h",
                            UserId = user.Key,
                            Date = TimeClock.LocalDay(clockEvent.OccurredAt).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                            ActualHours = Hours(gap / 3600d),
                            LimitHours = 11m,
                        });
                    }

                    lastOut = null;
                }
            }
        }

        return violations;
    }

    /// <summary>
    /// Checks that the average weekly hours stay within 48 (art. 4): a single week above is not a violation while the
    /// average of the period is below.
    /// </summary>
    /// <param name="records">The daily records.</param>
    /// <returns>The violations.</returns>
    public static IReadOnlyList<TimeComplianceAlertDto> CheckWeekly48Hours(IEnumerable<DailyTimeRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        List<TimeComplianceAlertDto> violations = [];
        foreach (var user in records.GroupBy(x => x.UserId))
        {
            var first = user.Min(x => x.WorkDate);
            var last = user.Max(x => x.WorkDate);
            var days = Math.Max(1, last.DayNumber - first.DayNumber + 1);
            var weeks = days / 7d;
            var average = user.Sum(x => x.WorkedMinutes) / 60d / Math.Max(1d, weeks);
            if (average > WeeklyMaximumHours)
            {
                violations.Add(new TimeComplianceAlertDto
                {
                    Type = "weekly_48h_avg",
                    UserId = user.Key,
                    Date = first.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    ActualHours = Hours(average),
                    LimitHours = WeeklyMaximumLimit,
                });
            }
        }

        return violations;
    }

    private static decimal Hours(double value) => (decimal)Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
