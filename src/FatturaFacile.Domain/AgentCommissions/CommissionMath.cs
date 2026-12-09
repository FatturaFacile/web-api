// <copyright file="CommissionMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The rounding of the commission figures: cents are rounded half away from zero, like the "Dec::round" of the Laravel module
/// (which mirrors Math.Round with MidpointRounding.AwayFromZero).
/// </summary>
public static class CommissionMath
{
    /// <summary>The number of decimals of an amount.</summary>
    public const int AmountScale = 2;

    /// <summary>The number of decimals of a rate.</summary>
    public const int RateScale = 4;

    /// <summary>The number of decimals of a collected or reconciled ratio.</summary>
    public const int RatioScale = 6;

    /// <summary>Rounds a figure half away from zero.</summary>
    /// <param name="value">The figure.</param>
    /// <param name="places">The number of decimals.</param>
    /// <returns>The rounded figure.</returns>
    public static decimal Round(decimal value, int places = AmountScale) => Math.Round(value, places, MidpointRounding.AwayFromZero);

    /// <summary>Calculates a percentage of an amount, rounded to cents.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="percent">The percentage.</param>
    /// <returns>The share, rounded to cents.</returns>
    public static decimal PercentOf(decimal amount, decimal percent) => Round(amount * percent / 100m);

    /// <summary>Limits a figure to the range from zero to one.</summary>
    /// <param name="value">The figure.</param>
    /// <returns>The figure, at least zero and at most one.</returns>
    public static decimal Fraction(decimal value) => Math.Max(0m, Math.Min(1m, value));
}
