// <copyright file="ControllingMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Common;

/// <summary>The decimal arithmetic of the controlling reports (the Laravel "Decimal" helper): amounts at four places, ratios at two, rounded half away from zero.</summary>
public static class ControllingMath
{
    /// <summary>Rounds an amount to four places.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The amount.</returns>
    public static decimal Amount(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>Rounds a ratio to two places.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The ratio.</returns>
    public static decimal Ratio(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Gives a part as a percentage of a base, zero when the base is zero.</summary>
    /// <param name="part">The part.</param>
    /// <param name="baseValue">The base.</param>
    /// <returns>The percentage, at two places.</returns>
    public static decimal Percent(decimal part, decimal baseValue) =>
        baseValue == 0m ? 0m : Ratio(part / baseValue * 100m);

    /// <summary>Divides, giving zero when the divisor is zero.</summary>
    /// <param name="numerator">The numerator.</param>
    /// <param name="divisor">The divisor.</param>
    /// <returns>The quotient.</returns>
    public static decimal Divide(decimal numerator, decimal divisor) => divisor == 0m ? 0m : numerator / divisor;
}
