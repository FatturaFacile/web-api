// <copyright file="CronSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>
/// A five field cron expression (minute, hour, day of month, month, day of week) with lists, ranges, steps and English
/// names. As in cron, when both day fields are restricted a day matching either of them runs.
/// </summary>
public sealed class CronSchedule
{
    private const int SearchDays = 1830;

    private static readonly string[] MonthNames = ["jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
    private static readonly string[] DayNames = ["sun", "mon", "tue", "wed", "thu", "fri", "sat"];

    private readonly SortedSet<int> _minutes;
    private readonly SortedSet<int> _hours;
    private readonly SortedSet<int> _days;
    private readonly SortedSet<int> _months;
    private readonly SortedSet<int> _weekdays;
    private readonly bool _anyDay;
    private readonly bool _anyWeekday;

    private CronSchedule(SortedSet<int>[] sets, bool anyDay, bool anyWeekday)
    {
        _minutes = sets[0];
        _hours = sets[1];
        _days = sets[2];
        _months = sets[3];
        _weekdays = sets[4];
        _anyDay = anyDay;
        _anyWeekday = anyWeekday;
    }

    /// <summary>Reads an expression that runs at least once in the next five years.</summary>
    /// <param name="expression">The expression.</param>
    /// <returns>The schedule, or null when the expression is not valid.</returns>
    public static CronSchedule? Parse(string? expression)
    {
        var parts = expression?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts is not { Length: 5 })
        {
            return null;
        }

        var sets = new[]
        {
            Field(parts[0], 0, 59, names: null, offset: 0),
            Field(parts[1], 0, 23, names: null, offset: 0),
            Field(parts[2], 1, 31, names: null, offset: 0),
            Field(parts[3], 1, 12, MonthNames, offset: 1),
            Field(parts[4], 0, 7, DayNames, offset: 0),
        };
        if (sets.Any(s => s is null))
        {
            return null;
        }

        if (sets[4]!.Remove(7))
        {
            _ = sets[4]!.Add(0);
        }

        var schedule = new CronSchedule(sets!, parts[2].StartsWith('*', StringComparison.Ordinal), parts[4].StartsWith('*', StringComparison.Ordinal));
        return schedule.Next(TimeZoneInfo.Utc, new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), 1).Count == 0 ? null : schedule;
    }

    /// <summary>The next runs after an instant, in a time zone. Local times skipped by a clock change are not run.</summary>
    /// <param name="zone">The time zone.</param>
    /// <param name="afterUtc">The instant.</param>
    /// <param name="count">How many runs.</param>
    /// <returns>The runs, with the offset of the zone.</returns>
    public IReadOnlyList<DateTimeOffset> Next(TimeZoneInfo zone, DateTime afterUtc, int count)
    {
        ArgumentNullException.ThrowIfNull(zone);
        var runs = new List<DateTimeOffset>(count);
        var day = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(afterUtc, DateTimeKind.Utc), zone).Date;
        for (var i = 0; i < SearchDays && runs.Count < count; i++, day = day.AddDays(1))
        {
            if (!Matches(day))
            {
                continue;
            }

            foreach (var local in _hours.SelectMany(h => _minutes.Select(m => day.AddHours(h).AddMinutes(m))))
            {
                if (zone.IsInvalidTime(local))
                {
                    continue;
                }

                var offset = zone.IsAmbiguousTime(local) ? zone.GetAmbiguousTimeOffsets(local).Max() : zone.GetUtcOffset(local);
                var run = new DateTimeOffset(local, offset);
                if (run.UtcDateTime > afterUtc)
                {
                    runs.Add(run);
                    if (runs.Count == count)
                    {
                        break;
                    }
                }
            }
        }

        return runs;
    }

    private static SortedSet<int>? Field(string text, int min, int max, string[]? names, int offset)
    {
        var values = new SortedSet<int>();
        foreach (var item in text.Split(','))
        {
            var slash = item.Split('/');
            var step = 1;
            if (slash.Length > 2 || (slash.Length == 2 && (!TryReadNumber(slash[1], out step) || step < 1)))
            {
                return null;
            }

            var range = slash[0].Split('-');
            int from;
            int to;
            if (string.Equals(slash[0], "*", StringComparison.Ordinal))
            {
                (from, to) = (min, max);
            }
            else if (range.Length == 1 && TryReadValue(range[0], names, offset, out from))
            {
                to = slash.Length == 2 ? max : from;
            }
            else if (range.Length != 2 || !TryReadValue(range[0], names, offset, out from) || !TryReadValue(range[1], names, offset, out to))
            {
                return null;
            }

            if (from < min || to > max || from > to)
            {
                return null;
            }

            for (var value = from; value <= to; value += step)
            {
                _ = values.Add(value);
            }
        }

        return values;
    }

    private static bool TryReadNumber(string text, out int number) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number) && number <= 999;

    private static bool TryReadValue(string text, string[]? names, int offset, out int value)
    {
        var index = names is null ? -1 : Array.FindIndex(names, n => string.Equals(n, text, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            value = index + offset;
            return true;
        }

        return TryReadNumber(text, out value);
    }

    private bool Matches(DateTime day)
    {
        if (!_months.Contains(day.Month))
        {
            return false;
        }

        var dayOfMonth = _days.Contains(day.Day);
        var weekday = _weekdays.Contains((int)day.DayOfWeek);
        var both = _anyDay || _anyWeekday;
        return both ? dayOfMonth && weekday : dayOfMonth || weekday;
    }
}
