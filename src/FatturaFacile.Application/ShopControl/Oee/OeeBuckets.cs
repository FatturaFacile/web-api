// <copyright file="OeeBuckets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>The scheduled time of a period and its split into buckets, on a working calendar or around the clock.</summary>
/// <param name="calendar">The calendar of the work center, if any.</param>
/// <param name="zone">The time zone of the buckets.</param>
public sealed class OeeBuckets(WorkingCalendarResolver? calendar, TimeZoneInfo zone)
{
    private const int MaxBuckets = 800;

    /// <summary>Gets the scheduled minutes between two instants: all of them without a calendar.</summary>
    /// <param name="from">The start.</param>
    /// <param name="to">The end.</param>
    /// <returns>The minutes, breaks excluded.</returns>
    public double ScheduledMinutes(DateTimeOffset from, DateTimeOffset to)
    {
        if (calendar is null)
        {
            return (to - from).TotalMinutes;
        }

        var total = 0d;
        foreach (var (start, end, net) in Shifts(from, to))
        {
            var wall = (end - start).TotalMinutes;
            var overlap = (Min(end, to) - Max(start, from)).TotalMinutes;
            total += wall > 0d && overlap > 0d ? net * overlap / wall : 0d;
        }

        return total;
    }

    /// <summary>Splits a period by shift, hour, day, week or month.</summary>
    /// <param name="from">The start.</param>
    /// <param name="to">The end.</param>
    /// <param name="granularity">The granularity.</param>
    /// <returns>At most 800 buckets.</returns>
    public IReadOnlyList<(DateTimeOffset From, DateTimeOffset To)> Split(DateTimeOffset from, DateTimeOffset to, string granularity)
    {
        var start = TimeZoneInfo.ConvertTime(from, zone);
        var end = TimeZoneInfo.ConvertTime(to, zone);
        if (string.Equals(granularity, "custom_range", StringComparison.Ordinal))
        {
            return [(start, end)];
        }

        if (calendar is not null && string.Equals(granularity, "shift", StringComparison.Ordinal))
        {
            var shifts = Shifts(start, end).Select(s => (From: Max(s.Start, start), To: Min(s.End, end)));
            return [.. shifts.Where(b => b.To > b.From).Take(MaxBuckets)];
        }

        var buckets = new List<(DateTimeOffset From, DateTimeOffset To)>();
        var cursor = start;
        while (cursor < end && buckets.Count < MaxBuckets)
        {
            var next = Min(Next(cursor, granularity), end);
            buckets.Add((cursor, next));
            cursor = TimeZoneInfo.ConvertTime(next, zone);
        }

        return buckets;
    }

    private static DateTimeOffset Min(DateTimeOffset left, DateTimeOffset right) => left < right ? left : right;

    private static DateTimeOffset Max(DateTimeOffset left, DateTimeOffset right) => left > right ? left : right;

    private DateTimeOffset Next(DateTimeOffset cursor, string granularity)
    {
        if (string.Equals(granularity, "real_time", StringComparison.Ordinal))
        {
            return cursor.AddMinutes(60 - cursor.Minute).AddSeconds(-cursor.Second);
        }

        var day = cursor.DateTime.Date;
        var next = granularity switch
        {
            "weekly" => day.AddDays(7 - (((int)day.DayOfWeek + 6) % 7)),
            "monthly" => new DateTime(day.Year, day.Month, 1, 0, 0, 0, DateTimeKind.Unspecified).AddMonths(1),
            _ => day.AddDays(1),
        };
        if (zone.IsInvalidTime(next))
        {
            next = next.AddHours(1);
        }

        return new DateTimeOffset(next, zone.GetUtcOffset(next));
    }

    private IEnumerable<(DateTimeOffset Start, DateTimeOffset End, int NetMinutes)> Shifts(DateTimeOffset from, DateTimeOffset to)
    {
        var first = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(from, zone).DateTime).AddDays(-1);
        var last = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(to, zone).DateTime);
        for (var date = first; date <= last; date = date.AddDays(1))
        {
            foreach (var shift in calendar!.Resolve(date).Shifts)
            {
                yield return (shift.StartAt, shift.EndAt, shift.NetMinutes);
            }
        }
    }
}
