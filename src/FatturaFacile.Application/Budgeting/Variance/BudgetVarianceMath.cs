// <copyright file="BudgetVarianceMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The arithmetic of the variance reports.</summary>
public static class BudgetVarianceMath
{
    private const string Green = "green";

    private const string Red = "red";

    /// <summary>The delta on a base, percent with one decimal.</summary>
    /// <param name="delta">The delta.</param>
    /// <param name="baseAmount">The base.</param>
    /// <returns>The percentage, or null when the base is zero.</returns>
    public static string? Percent(decimal delta, decimal baseAmount) =>
        baseAmount == 0m ? null : BudgetNumbers.Round(delta / baseAmount * 100m, 1).ToString("F1", CultureInfo.InvariantCulture);

    /// <summary>Green when favourable or within the amber threshold, amber up to the red one, red beyond.</summary>
    /// <param name="variance">The variance.</param>
    /// <param name="budget">The budget.</param>
    /// <param name="isFavorable">Whether the variance is favourable.</param>
    /// <param name="amber">The amber threshold, percent.</param>
    /// <param name="red">The red threshold, percent.</param>
    /// <returns>The light.</returns>
    public static string TrafficLight(decimal variance, decimal budget, bool isFavorable, decimal amber, decimal red)
    {
        if (isFavorable || variance == 0m)
        {
            return Green;
        }

        var percent = budget > 0m ? Math.Abs(variance) / budget * 100m : decimal.MaxValue;
        return percent switch
        {
            _ when budget <= 0m => Red,
            _ when percent <= amber => Green,
            _ when percent <= red => "amber",
            _ => Red,
        };
    }

    /// <summary>Splits the variance of a cell so that volume plus price is exactly actual minus budget.</summary>
    /// <param name="budget">The budget amount.</param>
    /// <param name="actual">The actual amount.</param>
    /// <param name="budgetQuantity">The budget quantity.</param>
    /// <param name="actualQuantity">The actual quantity.</param>
    /// <returns>The effects, or null when a quantity is missing.</returns>
    public static BudgetVolumeEffects? Effects(decimal budget, decimal actual, decimal? budgetQuantity, decimal? actualQuantity)
    {
        if (budgetQuantity is not { } planned || actualQuantity is not { } used || planned <= 0m)
        {
            return null;
        }

        var budgetPrice = budget / planned;
        var volume = BudgetNumbers.Round((used - planned) * budgetPrice, 2);
        decimal? actualPrice = used > 0m ? BudgetNumbers.Round(actual / used, 4) : null;
        return new BudgetVolumeEffects(volume, actual - budget - volume, BudgetNumbers.Round(budgetPrice, 4), actualPrice);
    }
}
