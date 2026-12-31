// <copyright file="PeriodSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The invariants of the regular periods of a fiscal year: no overlap and no gap.
/// </summary>
public static class PeriodSequence
{
    /// <summary>
    /// Tells whether two ranges of days share a day.
    /// </summary>
    /// <param name="firstStart">The first day of the first range.</param>
    /// <param name="firstEnd">The last day of the first range.</param>
    /// <param name="secondStart">The first day of the second range.</param>
    /// <param name="secondEnd">The last day of the second range.</param>
    /// <returns><see langword="true"/> when the ranges overlap.</returns>
    public static bool Overlaps(DateOnly firstStart, DateOnly firstEnd, DateOnly secondStart, DateOnly secondEnd) =>
        firstStart <= secondEnd && secondStart <= firstEnd;

    /// <summary>
    /// Tells whether the periods cover a year day by day, without gap or overlap.
    /// </summary>
    /// <param name="periods">The regular periods.</param>
    /// <param name="yearStart">The first day of the year.</param>
    /// <param name="yearEnd">The last day of the year.</param>
    /// <returns><see langword="true"/> when the periods are contiguous and cover the year exactly.</returns>
    public static bool Covers(IEnumerable<CalendarPeriodSpan> periods, DateOnly yearStart, DateOnly yearEnd)
    {
        ArgumentNullException.ThrowIfNull(periods);
        var expected = yearStart;
        foreach (var period in periods.OrderBy(p => p.StartDate))
        {
            if (period.StartDate != expected || period.EndDate < period.StartDate)
            {
                return false;
            }

            expected = period.EndDate.AddDays(1);
        }

        return expected == yearEnd.AddDays(1);
    }
}
