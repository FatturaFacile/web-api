// <copyright file="CompensationMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>Cent arithmetic of the calculators: percentages are applied with half-up rounding on the cent.</summary>
public static class CompensationMath
{
    /// <summary>Applies a percentage.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="rate">The percentage.</param>
    /// <returns>The rounded share.</returns>
    public static decimal Percent(decimal amount, decimal rate) => Round(amount * rate / 100m);

    /// <summary>Rounds to the cent, half away from zero.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    /// <summary>Gets the progressive tax of a cumulative amount, each slice at the rate of its bracket.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="brackets">The brackets.</param>
    /// <returns>The tax.</returns>
    public static decimal Marginal(decimal amount, IReadOnlyList<(decimal? UpTo, decimal Rate)> brackets)
    {
        ArgumentNullException.ThrowIfNull(brackets);
        var tax = 0m;
        var lower = 0m;
        foreach (var (upTo, rate) in brackets)
        {
            if (amount <= lower)
            {
                break;
            }

            var upper = upTo is { } limit ? Math.Min(limit, amount) : amount;
            tax += Percent(upper - lower, rate);
            lower = Math.Max(upTo ?? 0m, lower);
        }

        return tax;
    }

    /// <summary>Gets the rate of the first bracket that contains the amount.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="brackets">The brackets.</param>
    /// <returns>The rate.</returns>
    public static decimal RateFor(decimal amount, IReadOnlyList<(decimal? UpTo, decimal Rate)> brackets)
    {
        ArgumentNullException.ThrowIfNull(brackets);
        foreach (var (upTo, rate) in brackets)
        {
            if (upTo is null || amount <= upTo)
            {
                return rate;
            }
        }

        return 0m;
    }
}
