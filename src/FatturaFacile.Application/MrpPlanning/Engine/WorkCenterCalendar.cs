// <copyright file="WorkCenterCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The daily minutes of a work center.</summary>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="WeeklyMinutes">Seven values, Monday first; empty when unknown.</param>
/// <param name="Exceptions">The dated exceptions.</param>
public sealed record WorkCenterCalendar(
    Guid WorkCenterId,
    IReadOnlyList<int> WeeklyMinutes,
    IReadOnlyDictionary<DateOnly, int> Exceptions)
{
    /// <summary>Gets a value indicating whether any day has capacity.</summary>
    public bool HasAnyCapacity => WeeklyMinutes.Any(m => m > 0) || Exceptions.Values.Any(m => m > 0);

    /// <summary>The minutes available on a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The minutes.</returns>
    public int AvailableMinutes(DateOnly day)
    {
        if (Exceptions.TryGetValue(day, out var minutes))
        {
            return minutes;
        }

        var index = ((int)day.DayOfWeek + 6) % 7;
        return index < WeeklyMinutes.Count ? WeeklyMinutes[index] : 0;
    }
}
