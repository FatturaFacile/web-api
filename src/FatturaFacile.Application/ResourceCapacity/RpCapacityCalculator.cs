// <copyright file="RpCapacityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// The exact net capacity of an employee, day by day: the contractual week spread over the weekdays worked, minus the public
/// holidays of the working location and the approved leave. Pure and deterministic.
/// </summary>
public sealed class RpCapacityCalculator
{
    private readonly IReadOnlyCollection<RpLocalHoliday> _local;
    private readonly Dictionary<string, IReadOnlyList<RpHolidayDto>> _cache = [with(StringComparer.Ordinal)];

    /// <summary>Initializes a new instance of the <see cref="RpCapacityCalculator"/> class.</summary>
    /// <param name="local">The recorded local holidays.</param>
    public RpCapacityCalculator(IReadOnlyCollection<RpLocalHoliday> local)
    {
        ArgumentNullException.ThrowIfNull(local);
        _local = local;
    }

    /// <summary>The hours of a regular working day of the resource, before holidays and leave (zero on a day off).</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="day">The day.</param>
    /// <returns>The hours.</returns>
    public static decimal ContractualHoursOn(RpResource resource, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(resource);
        var workDays = resource.WorkWeekdays.Count;
        return workDays == 0 || resource.WeeklyHours <= 0m || !resource.WorkWeekdays.Contains(IsoDay(day)) ? 0m : resource.WeeklyHours / workDays;
    }

    /// <summary>The ISO weekday of a day, 1 for Monday to 7 for Sunday.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The weekday.</returns>
    public static int IsoDay(DateOnly day) => day.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)day.DayOfWeek;

    /// <summary>The holiday of the working location on a day.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="day">The day.</param>
    /// <returns>The holiday, or null.</returns>
    public RpHolidayDto? HolidayOn(RpResource resource, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(resource);
        var location = resource.Location;
        var key = string.Create(CultureInfo.InvariantCulture, $"{location.Country}|{location.Region}|{location.Municipality}|{day.Year}");
        if (!_cache.TryGetValue(key, out var holidays))
        {
            holidays = RpHolidayCalendar.Resolve(location, day.Year, _local);
            _cache[key] = holidays;
        }

        return holidays.FirstOrDefault(h => h.Date == day);
    }

    /// <summary>The capacity of every day from one date to another.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="leave">The approved leave of the resource, any span.</param>
    /// <returns>The capacities by day.</returns>
    public IReadOnlyDictionary<DateOnly, RpDailyCapacity> Daily(RpResource resource, DateOnly from, DateOnly to, IReadOnlyList<RpLeaveSpan> leave)
    {
        ArgumentNullException.ThrowIfNull(resource);
        ArgumentNullException.ThrowIfNull(leave);
        var days = new SortedDictionary<DateOnly, Day>();
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            var baseHours = ContractualHoursOn(resource, day);
            var holiday = baseHours > 0m ? HolidayOn(resource, day) : null;
            var fraction = holiday is null ? 0m : Math.Clamp(holiday.DayFraction, 0m, 1m);
            days[day] = new Day(baseHours, baseHours * fraction, 0m, holiday is not null && fraction >= 1m);
        }

        foreach (var span in leave)
        {
            var fraction = LeaveFraction(resource, span, days);
            for (var day = span.From > from ? span.From : from; day <= (span.To < to ? span.To : to); day = day.AddDays(1))
            {
                var current = days[day];
                var remaining = current.Base - current.Holiday - current.Leave;
                days[day] = current with { Leave = current.Leave + (Math.Max(0m, remaining) * fraction) };
            }
        }

        return days.ToDictionary(p => p.Key, p => new RpDailyCapacity(p.Key, p.Value.Base, p.Value.Holiday, p.Value.Leave, p.Value.Full));
    }

    private decimal LeaveFraction(RpResource resource, RpLeaveSpan span, SortedDictionary<DateOnly, Day> days)
    {
        if (span.TotalHours is not { } total)
        {
            return 1m;
        }

        var capacity = 0m;
        for (var day = span.From; day <= span.To; day = day.AddDays(1))
        {
            if (days.TryGetValue(day, out var known))
            {
                capacity += Math.Max(0m, known.Base - known.Holiday - known.Leave);
                continue;
            }

            var baseHours = ContractualHoursOn(resource, day);
            var holiday = baseHours > 0m ? HolidayOn(resource, day) : null;
            capacity += baseHours * (1m - (holiday is null ? 0m : Math.Clamp(holiday.DayFraction, 0m, 1m)));
        }

        return capacity <= 0m ? 0m : Math.Min(1m, Math.Max(0m, total) / capacity);
    }

    private readonly record struct Day(decimal Base, decimal Holiday, decimal Leave, bool Full);
}
