// <copyright file="AttWeeklyRest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>
/// Computes the longest consecutive rest inside the 7-day window that ends with the current shift, to verify the Italian weekly rest
/// (art. 9 D.Lgs. 66/2003: 24 hours of weekly rest plus 11 of daily rest, 2,100 minutes).
/// </summary>
public static class AttWeeklyRest
{
    /// <summary>The days of the window.</summary>
    public const int WindowDays = 7;

    /// <summary>Finds the longest rest.</summary>
    /// <param name="shifts">The shifts as start and end, in UTC.</param>
    /// <param name="windowEnd">The end of the window, in UTC.</param>
    /// <returns>The longest rest in minutes, null without shifts.</returns>
    public static int? MaxConsecutiveRestMinutes(IReadOnlyCollection<(DateTime Start, DateTime End)> shifts, DateTime windowEnd)
    {
        ArgumentNullException.ThrowIfNull(shifts);
        if (shifts.Count == 0)
        {
            return null;
        }

        var windowStart = windowEnd.AddDays(-WindowDays);
        var cursor = windowStart;
        var longest = 0;
        foreach (var (shiftStart, shiftEnd) in shifts.OrderBy(s => s.Start))
        {
            var start = shiftStart < windowStart ? windowStart : shiftStart;
            var end = shiftEnd > windowEnd ? windowEnd : shiftEnd;
            if (end <= windowStart || start >= windowEnd)
            {
                continue;
            }

            if (start > cursor)
            {
                longest = Math.Max(longest, (int)(start - cursor).TotalMinutes);
            }

            if (end > cursor)
            {
                cursor = end;
            }
        }

        return windowEnd > cursor ? Math.Max(longest, (int)(windowEnd - cursor).TotalMinutes) : longest;
    }
}
