// <copyright file="ToolAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools;

/// <summary>The rounding and the input limits shared by the calculators.</summary>
public static class ToolAmounts
{
    /// <summary>The largest amount a calculator accepts.</summary>
    public const decimal MaximumAmount = 1_000_000_000_000m;

    /// <summary>Rounds to cents, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
