// <copyright file="TaxVstCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// The arithmetic of the Verrechnungssteuer: the tax rounded to the cent, the payment deadline (art. 16 VStG) and the expiry of the
/// refund claim at the end of a calendar year (art. 32 VStG). Rate and periods come from the fiscal rules.
/// </summary>
public static class TaxVstCalculator
{
    /// <summary>Rounds an amount to the cent, halves away from zero.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Cents(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    /// <summary>Gets the tax on a gross benefit.</summary>
    /// <param name="grossAmount">The gross benefit.</param>
    /// <param name="ratePercent">The rate.</param>
    /// <returns>The tax.</returns>
    public static decimal Tax(decimal grossAmount, decimal ratePercent) => Cents(Cents(grossAmount) * ratePercent / 100m);

    /// <summary>Gets the last day to declare and pay the tax.</summary>
    /// <param name="dueDate">The due date of the benefit.</param>
    /// <param name="days">The days allowed.</param>
    /// <returns>The deadline.</returns>
    public static DateOnly PaymentDeadline(DateOnly dueDate, int days) => dueDate.AddDays(days);

    /// <summary>Gets the day the right to the refund expires.</summary>
    /// <param name="dueDate">The due date of the benefit.</param>
    /// <param name="years">The years allowed after the calendar year of the due date.</param>
    /// <returns>The deadline.</returns>
    public static DateOnly ClaimDeadline(DateOnly dueDate, int years) => new(dueDate.Year + years, 12, 31);

    /// <summary>Gets the days left to a deadline, negative when it passed.</summary>
    /// <param name="deadline">The deadline.</param>
    /// <param name="today">The day of the computation.</param>
    /// <returns>The days.</returns>
    public static int DaysRemaining(DateOnly deadline, DateOnly today) => deadline.DayNumber - today.DayNumber;
}
