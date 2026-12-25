// <copyright file="GroupMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Four decimal arithmetic of the consolidation, rounded half away from zero.</summary>
public static class GroupMath
{
    /// <summary>Rounds to four decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => decimal.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>Takes a percentage of an amount.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="percentage">The percentage.</param>
    /// <returns>The rounded share.</returns>
    public static decimal PercentOf(decimal amount, decimal percentage) => Round(amount * percentage / 100m);

    /// <summary>Formats an amount with four decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>Formats a share with six decimals.</summary>
    /// <param name="value">The share.</param>
    /// <returns>The text.</returns>
    public static string Factor(decimal value) => value.ToString("0.000000", CultureInfo.InvariantCulture);

    /// <summary>Formats a percentage with two decimals.</summary>
    /// <param name="value">The percentage.</param>
    /// <returns>The text.</returns>
    public static string Percent(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
