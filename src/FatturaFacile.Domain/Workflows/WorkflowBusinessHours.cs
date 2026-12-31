// <copyright file="WorkflowBusinessHours.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>Adds working hours to a moment, skipping the hours, week days and holidays a calendar does not work.</summary>
public static class WorkflowBusinessHours
{
    private const int MaxIdleDays = 366;

    /// <summary>
    /// The moment a number of working hours after another one. Without a calendar, or with one that never works, the hours
    /// are calendar hours.
    /// </summary>
    /// <param name="fromUtc">The start, in UTC.</param>
    /// <param name="hours">The working hours.</param>
    /// <param name="calendar">The calendar.</param>
    /// <param name="holidays">The days off of the calendar.</param>
    /// <returns>The result, in UTC.</returns>
    public static DateTime Add(DateTime fromUtc, int hours, WorkflowBusinessCalendar? calendar, IReadOnlySet<DateOnly> holidays)
    {
        ArgumentNullException.ThrowIfNull(holidays);
        var start = DateTime.SpecifyKind(fromUtc, DateTimeKind.Utc);
        if (calendar is null || hours <= 0 || calendar.WorkHoursEnd <= calendar.WorkHoursStart || !Enum.GetValues<DayOfWeek>().Any(calendar.Works))
        {
            return start.AddHours(hours);
        }

        var zone = TimeZoneInfo.TryFindSystemTimeZoneById(calendar.Timezone, out var found) ? found : TimeZoneInfo.Utc;
        var local = TimeZoneInfo.ConvertTimeFromUtc(start, zone);
        var date = DateOnly.FromDateTime(local);
        var time = local.TimeOfDay;
        var remaining = TimeSpan.FromHours(hours);
        var opens = calendar.WorkHoursStart.ToTimeSpan();
        var closes = calendar.WorkHoursEnd.ToTimeSpan();
        var idle = 0;
        while (idle <= MaxIdleDays)
        {
            var from = time > opens ? time : opens;
            if (!calendar.Works(date.DayOfWeek) || holidays.Contains(date) || from >= closes)
            {
                idle++;
            }
            else if (remaining <= closes - from)
            {
                return ToUtc(date.ToDateTime(TimeOnly.MinValue) + from + remaining, zone);
            }
            else
            {
                idle = 0;
                remaining -= closes - from;
            }

            date = date.AddDays(1);
            time = TimeSpan.Zero;
        }

        return start.AddHours(hours);
    }

    private static DateTime ToUtc(DateTime local, TimeZoneInfo zone)
    {
        // A time skipped by the spring clock change moves past the gap.
        var moment = zone.IsInvalidTime(local) ? local.AddHours(1) : local;
        return TimeZoneInfo.ConvertTimeToUtc(moment, zone);
    }
}
