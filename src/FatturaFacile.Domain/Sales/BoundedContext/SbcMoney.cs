// <copyright file="SbcMoney.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// Money and percentage arithmetic of the sales bounded context (Laravel "DecimalMoney"): amounts keep four decimals while they
/// are computed and are rounded half-up to the cent when they are stored.
/// </summary>
public static class SbcMoney
{
    private const int InternalScale = 4;
    private const int Cents = 2;
    private const decimal Hundred = 100m;

    /// <summary>
    /// Rounds an amount to the four decimals the calculations keep.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The normalized amount.</returns>
    public static decimal Normalize(decimal amount) => Math.Round(amount, InternalScale, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Rounds an amount half-up to the cent.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The amount in cents precision.</returns>
    public static decimal ToCents(decimal amount) => Math.Round(amount, Cents, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Rounds a value half-up to a number of decimals.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="decimals">The number of decimals.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Takes a percentage of an amount.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="ratePercent">The rate, in percent.</param>
    /// <returns>The part of the amount.</returns>
    public static decimal Percentage(decimal amount, decimal ratePercent) => Normalize(amount * ratePercent / Hundred);

    /// <summary>
    /// Weighs an amount by a win probability clamped between 0 and 100 percent.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="probabilityPercent">The probability, in percent.</param>
    /// <returns>The weighted amount.</returns>
    public static decimal Weighted(decimal amount, decimal probabilityPercent) => Percentage(amount, Math.Clamp(probabilityPercent, 0m, Hundred));

    /// <summary>
    /// Applies a chain of discounts, each on the price left by the previous one: 10, 5 and 2 apply (1 - 0.10) * (1 - 0.05) * (1 - 0.02).
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="discountPercentages">The discounts, in percent; each one is clamped between 0 and 100.</param>
    /// <returns>The discounted amount.</returns>
    public static decimal ApplyCascadingDiscounts(decimal amount, IEnumerable<decimal> discountPercentages)
    {
        ArgumentNullException.ThrowIfNull(discountPercentages);
        var current = amount;
        foreach (var discount in discountPercentages)
        {
            current *= 1m - (Math.Clamp(discount, 0m, Hundred) / Hundred);
        }

        return Normalize(current);
    }

    /// <summary>
    /// Allocates an amount pro rata over the active days of a period.
    /// </summary>
    /// <param name="amount">The amount of the whole period.</param>
    /// <param name="activeDays">The active days; clamped between 0 and the days of the period.</param>
    /// <param name="totalPeriodDays">The days of the period; must be positive.</param>
    /// <returns>The amount of the active days.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The period has no days.</exception>
    public static decimal AllocateProRata(decimal amount, int activeDays, int totalPeriodDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(totalPeriodDays);
        return Normalize(amount * Math.Clamp(activeDays, 0, totalPeriodDays) / totalPeriodDays);
    }

    /// <summary>
    /// Computes the margin of a revenue over its cost, in percent with two decimals; zero without revenue.
    /// </summary>
    /// <param name="revenue">The revenue.</param>
    /// <param name="cost">The cost.</param>
    /// <returns>The margin percentage.</returns>
    public static decimal MarginPercentage(decimal revenue, decimal cost) =>
        revenue <= 0m ? 0m : Round((revenue - cost) / revenue * Hundred, Cents);
}
