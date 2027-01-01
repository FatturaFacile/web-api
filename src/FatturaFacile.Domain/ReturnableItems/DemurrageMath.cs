// <copyright file="DemurrageMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>Day and amount arithmetic of demurrage.</summary>
public static class DemurrageMath
{
    /// <summary>The whole days between two dates, never negative.</summary>
    /// <param name="from">Earliest date included.</param>
    /// <param name="to">Latest date included.</param>
    /// <returns>Days between the two dates, never negative.</returns>
    public static int DaysHeld(DateOnly from, DateOnly to) => Math.Max(0, to.DayNumber - from.DayNumber);

    /// <summary>The days past the free and grace days.</summary>
    /// <param name="daysHeld">Days the containers stayed with the counterparty.</param>
    /// <param name="freeDays">Days without charge.</param>
    /// <param name="graceDays">Extra days tolerated after the free days.</param>
    /// <returns>Days past the free and grace days, never negative.</returns>
    public static int OverdueDays(int daysHeld, int freeDays, int graceDays) => Math.Max(0, daysHeld - freeDays - graceDays);

    /// <summary>The overdue days not billed yet.</summary>
    /// <param name="daysHeld">Days the containers stayed with the counterparty.</param>
    /// <param name="freeDays">Days without charge.</param>
    /// <param name="graceDays">Extra days tolerated after the free days.</param>
    /// <param name="alreadyBilledDays">The already billed days.</param>
    /// <returns>Overdue days not billed yet, never negative.</returns>
    public static int BillableDays(int daysHeld, int freeDays, int graceDays, int alreadyBilledDays) =>
        Math.Max(0, OverdueDays(daysHeld, freeDays, graceDays) - alreadyBilledDays);

    /// <summary>The demurrage of a quantity, rounded to cents.</summary>
    /// <param name="quantity">Number of containers.</param>
    /// <param name="billableDays">The billable days.</param>
    /// <param name="dailyRate">Charge per container and day.</param>
    /// <returns>The charge rounded to the cent.</returns>
    public static decimal Amount(decimal quantity, int billableDays, decimal dailyRate) =>
        Math.Round(quantity * billableDays * dailyRate, 2, MidpointRounding.AwayFromZero);

    /// <summary>Whether the buyout threshold is passed.</summary>
    /// <param name="daysHeld">Days the containers stayed with the counterparty.</param>
    /// <param name="thresholdDays">The threshold days.</param>
    /// <returns>True when a buyout threshold is set and the days held exceed it.</returns>
    public static bool BuyoutDue(int daysHeld, int? thresholdDays) => thresholdDays is > 0 && daysHeld > thresholdDays;
}
