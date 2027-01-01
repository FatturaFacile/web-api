// <copyright file="DemurrageMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>Day and amount arithmetic of demurrage.</summary>
public static class DemurrageMath
{
    /// <summary>The whole days between two dates, never negative.</summary>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <returns>The result.</returns>
    public static int DaysHeld(DateOnly from, DateOnly to) => Math.Max(0, to.DayNumber - from.DayNumber);

    /// <summary>The days past the free and grace days.</summary>
    /// <param name="daysHeld">The days held.</param>
    /// <param name="freeDays">The free days.</param>
    /// <param name="graceDays">The grace days.</param>
    /// <returns>The result.</returns>
    public static int OverdueDays(int daysHeld, int freeDays, int graceDays) => Math.Max(0, daysHeld - freeDays - graceDays);

    /// <summary>The overdue days not billed yet.</summary>
    /// <param name="daysHeld">The days held.</param>
    /// <param name="freeDays">The free days.</param>
    /// <param name="graceDays">The grace days.</param>
    /// <param name="alreadyBilledDays">The already billed days.</param>
    /// <returns>The result.</returns>
    public static int BillableDays(int daysHeld, int freeDays, int graceDays, int alreadyBilledDays) =>
        Math.Max(0, OverdueDays(daysHeld, freeDays, graceDays) - alreadyBilledDays);

    /// <summary>The demurrage of a quantity, rounded to cents.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <param name="billableDays">The billable days.</param>
    /// <param name="dailyRate">The daily rate.</param>
    /// <returns>The result.</returns>
    public static decimal Amount(decimal quantity, int billableDays, decimal dailyRate) =>
        Math.Round(quantity * billableDays * dailyRate, 2, MidpointRounding.AwayFromZero);

    /// <summary>Whether the buyout threshold is passed.</summary>
    /// <param name="daysHeld">The days held.</param>
    /// <param name="thresholdDays">The threshold days.</param>
    /// <returns>The result.</returns>
    public static bool BuyoutDue(int daysHeld, int? thresholdDays) => thresholdDays is > 0 && daysHeld > thresholdDays;
}
