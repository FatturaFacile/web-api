// <copyright file="CostFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The rounding and ratios of the money of a project.</summary>
public static class CostFigures
{
    /// <summary>Rounds to cents.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The amount.</returns>
    public static decimal Amount(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Rounds to the four decimals of quantities and unit costs.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Unit(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>The percentage of a part, bounded to the stored column.</summary>
    /// <param name="part">The part.</param>
    /// <param name="whole">The whole.</param>
    /// <returns>The percentage; null when the whole is zero.</returns>
    public static decimal? Percent(decimal part, decimal whole) =>
        whole == 0m ? null : Math.Clamp(Amount(part / whole * 100m), -999.99m, 999.99m);
}
