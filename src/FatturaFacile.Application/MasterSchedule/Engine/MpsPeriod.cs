// <copyright file="MpsPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>A bucket period.</summary>
/// <param name="Index">The position in the horizon.</param>
/// <param name="Start">The first day.</param>
/// <param name="End">The last day.</param>
public sealed record MpsPeriod(int Index, DateOnly Start, DateOnly End)
{
    /// <summary>Gets a value indicating whether a day falls in the period.</summary>
    /// <param name="day">The day.</param>
    /// <returns>True when it does.</returns>
    public bool Contains(DateOnly day) => day >= Start && day <= End;

    /// <summary>Counts the days shared with a range.</summary>
    /// <param name="from">The first day of the range.</param>
    /// <param name="to">The last day of the range.</param>
    /// <returns>The shared days.</returns>
    public int OverlapDays(DateOnly from, DateOnly to)
    {
        var start = from > Start ? from : Start;
        var end = to < End ? to : End;
        return end < start ? 0 : end.DayNumber - start.DayNumber + 1;
    }
}
