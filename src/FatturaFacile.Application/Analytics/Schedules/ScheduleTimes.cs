// <copyright file="ScheduleTimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Analytics;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>When a schedule runs. Dated schedules run at 06:00 of their time zone.</summary>
public static class ScheduleTimes
{
    /// <summary>The hour of the dated schedules.</summary>
    public const int DatedHour = 6;

    /// <summary>The time zone of an identifier.</summary>
    /// <param name="id">The IANA identifier.</param>
    /// <returns>The zone, or null when unknown.</returns>
    public static TimeZoneInfo? Zone(string? id) =>
        id is not null && TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone) ? zone : null;

    /// <summary>Stores the next run of a schedule after an instant.</summary>
    /// <param name="schedule">The schedule.</param>
    /// <param name="nowUtc">The instant.</param>
    public static void Plan(ExportSchedule schedule, DateTime nowUtc)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        var zone = Zone(schedule.Timezone) ?? TimeZoneInfo.Utc;
        var next = Next(schedule, zone, nowUtc);
        schedule.NextRunAt = next?.UtcDateTime;
        schedule.NextRunOn = next is { } run ? DateOnly.FromDateTime(run.DateTime) : null;
    }

    private static DateTimeOffset? Next(ExportSchedule schedule, TimeZoneInfo zone, DateTime nowUtc)
    {
        var expression = schedule.Frequency switch
        {
            ScheduleVocabulary.Daily => $"0 {DatedHour} * * *",
            ScheduleVocabulary.Weekly => string.Create(CultureInfo.InvariantCulture, $"0 {DatedHour} * * {(schedule.DayOfWeek ?? 1) % 7}"),
            ScheduleVocabulary.Monthly => string.Create(CultureInfo.InvariantCulture, $"0 {DatedHour} {schedule.DayOfMonth ?? 1} * *"),
            _ => schedule.CronExpression,
        };
        var runs = CronSchedule.Parse(expression)?.Next(zone, nowUtc, 1);
        return runs is { Count: > 0 } ? runs[0] : null;
    }
}
