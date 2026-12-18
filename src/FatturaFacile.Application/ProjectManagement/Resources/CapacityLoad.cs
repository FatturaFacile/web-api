// <copyright file="CapacityLoad.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Timesheets;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>
/// Spreads the planned hours of task assignments over the working days (Monday to Friday) between the planned start and
/// end of the task, and sums them by ISO week.
/// </summary>
public static class CapacityLoad
{
    /// <summary>The longest window the report computes in one call, in weeks.</summary>
    public const int MaxWeeks = 26;

    /// <summary>The weekly capacity assumed for a person without a resource profile.</summary>
    public const decimal DefaultWeeklyCapacity = 40m;

    /// <summary>Counts the working days of a period.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <returns>The working days.</returns>
    public static IReadOnlyList<DateOnly> WorkingDays(DateOnly start, DateOnly end)
    {
        var days = new List<DateOnly>();
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                days.Add(day);
            }
        }

        return days;
    }

    /// <summary>Adds the hours of one assignment to the load of the weeks it covers inside the window.</summary>
    /// <param name="load">The load by week start.</param>
    /// <param name="hours">The hours allocated to the person on the task.</param>
    /// <param name="start">The planned start of the task.</param>
    /// <param name="end">The planned end of the task.</param>
    /// <param name="from">The first day of the window.</param>
    /// <param name="to">The last day of the window.</param>
    public static void Spread(IDictionary<DateOnly, decimal> load, decimal hours, DateOnly start, DateOnly end, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(load);
        var days = WorkingDays(start, end);
        if (days.Count == 0)
        {
            return;
        }

        var perDay = hours / days.Count;
        foreach (var day in days.Where(d => d >= from && d <= to))
        {
            var week = IsoWeek.From(day).Start;
            load[week] = (load.TryGetValue(week, out var current) ? current : 0m) + perDay;
        }
    }

    /// <summary>Builds the weeks of a person.</summary>
    /// <param name="load">The load by week start.</param>
    /// <param name="capacity">The weekly capacity.</param>
    /// <param name="from">The Monday of the first week.</param>
    /// <param name="to">The Sunday of the last week.</param>
    /// <returns>The weeks.</returns>
    public static IReadOnlyList<CapacityWeekDto> Weeks(IReadOnlyDictionary<DateOnly, decimal> load, decimal capacity, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(load);
        var weeks = new List<CapacityWeekDto>();
        for (var start = from; start <= to; start = start.AddDays(7))
        {
            var allocated = CostFigures.Amount(load.GetValueOrDefault(start));
            weeks.Add(new CapacityWeekDto
            {
                Week = new IsoWeek(start).ToString(),
                WeekStart = start,
                CapacityHours = CostFigures.Amount(capacity),
                AllocatedHours = allocated,
                AvailableHours = CostFigures.Amount(capacity - allocated),
                UtilisationPercentage = capacity == 0m ? null : CostFigures.Amount(allocated / capacity * 100m),
                IsOverAllocated = allocated > capacity,
            });
        }

        return weeks;
    }
}
