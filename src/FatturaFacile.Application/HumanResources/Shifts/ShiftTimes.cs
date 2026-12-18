// <copyright file="ShiftTimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The instants and the working minutes of a shift type on a local day.</summary>
public static class ShiftTimes
{
    /// <summary>
    /// Works out the instants of a shift on a local day. Absences and types without times have none. A local time skipped by the
    /// spring clock change moves forward, as it does on a real clock; an end at or before the start falls on the next day.
    /// </summary>
    /// <param name="type">The shift type.</param>
    /// <param name="day">The local day.</param>
    /// <returns>The start and the end in UTC, or null.</returns>
    public static (DateTime Start, DateTime End)? InstantsOn(ShiftType type, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(type);
        if (string.Equals(type.Category, ShiftCategories.Absence, StringComparison.Ordinal) || type.StartTime is not { } start || type.EndTime is not { } end)
        {
            return null;
        }

        var endDay = end <= start ? day.AddDays(1) : day;
        return (TimeClock.ToUtc(day.ToDateTime(start)), TimeClock.ToUtc(endDay.ToDateTime(end)));
    }

    /// <summary>
    /// The working minutes of a shift, measured between instants: a night shift across the clock change counts the 7 or 9 hours
    /// really worked. Absences and on-call duty plan no working time.
    /// </summary>
    /// <param name="type">The shift type.</param>
    /// <param name="instants">The instants of the shift.</param>
    /// <returns>The planned minutes.</returns>
    public static int PlannedMinutes(ShiftType type, (DateTime Start, DateTime End)? instants)
    {
        ArgumentNullException.ThrowIfNull(type);
        return string.Equals(type.Category, ShiftCategories.Working, StringComparison.Ordinal) && instants is { } span
            ? Math.Max(0, (int)Math.Round((span.End - span.Start).TotalMinutes, MidpointRounding.AwayFromZero) - type.BreakMinutes)
            : 0;
    }
}
