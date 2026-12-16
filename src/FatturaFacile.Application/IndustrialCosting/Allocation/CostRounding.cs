// <copyright file="CostRounding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>The rounding of the cost accounting.</summary>
public static class CostRounding
{
    /// <summary>Rounds an amount to four decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The amount.</returns>
    public static decimal Amount(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>Rounds a rate or unit cost to six decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rate.</returns>
    public static decimal Rate(decimal value) => Math.Round(value, 6, MidpointRounding.AwayFromZero);
}
