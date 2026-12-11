// <copyright file="BillingCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The billing periods of a subscription (Laravel "BillingCalendar"): anniversary periods follow the first billing day, calendar
/// periods start on the first day of a month, quarter, half or year. A month that is too short clamps to its last day.
/// </summary>
public static class BillingCalendar
{
    private const int AnniversarySteps = 1200;

    private const int MonthsPerYear = 12;

    /// <summary>Gets the months of a billing period.</summary>
    /// <param name="interval">The billing interval.</param>
    /// <param name="count">The number of intervals in a period (at least 1).</param>
    /// <returns>The months.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The interval is unknown.</exception>
    public static int MonthsPerPeriod(string interval, int count)
    {
        var months = BillingIntervals.MonthsOf(interval);
        return months > 0
            ? months * Math.Max(1, count)
            : throw new ArgumentOutOfRangeException(nameof(interval), interval, "Unknown billing interval.");
    }

    /// <summary>Gets the first and the last day of the period that starts on a day.</summary>
    /// <param name="anchor">The first billing day.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="interval">The billing interval.</param>
    /// <param name="count">The number of intervals in a period.</param>
    /// <param name="alignment">The alignment, see <see cref="BillingAlignments"/>.</param>
    /// <returns>The first and the last day.</returns>
    public static (DateOnly Start, DateOnly End) Period(DateOnly anchor, DateOnly periodStart, string interval, int count, string alignment) =>
        (periodStart, NextPeriodStart(anchor, periodStart, interval, count, alignment).AddDays(-1));

    /// <summary>Gets the first day of the period that follows the one that starts on a day.</summary>
    /// <param name="anchor">The first billing day.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="interval">The billing interval.</param>
    /// <param name="count">The number of intervals in a period.</param>
    /// <param name="alignment">The alignment, see <see cref="BillingAlignments"/>.</param>
    /// <returns>The first day of the next period.</returns>
    public static DateOnly NextPeriodStart(DateOnly anchor, DateOnly periodStart, string interval, int count, string alignment)
    {
        var months = MonthsPerPeriod(interval, count);
        if (string.Equals(alignment, BillingAlignments.Calendar, StringComparison.Ordinal))
        {
            return CalendarPeriodStart(periodStart, months).AddMonths(months);
        }

        for (var step = 1; step <= AnniversarySteps; step++)
        {
            var candidate = anchor.AddMonths(months * step);
            if (candidate > periodStart)
            {
                return candidate;
            }
        }

        return periodStart.AddMonths(months);
    }

    /// <summary>Gets the months the monthly recurring revenue divides a period amount by.</summary>
    /// <param name="interval">The billing interval.</param>
    /// <param name="count">The number of intervals in a period.</param>
    /// <returns>The months.</returns>
    public static int MrrDivisor(string interval, int count) => MonthsPerPeriod(interval, count);

    private static DateOnly CalendarPeriodStart(DateOnly date, int months) =>
        months >= MonthsPerYear
            ? new DateOnly(date.Year, 1, 1)
            : new DateOnly(date.Year, ((date.Month - 1) / months * months) + 1, 1);
}
