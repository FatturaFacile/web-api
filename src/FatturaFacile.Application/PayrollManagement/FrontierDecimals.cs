// <copyright file="FrontierDecimals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The decimal arithmetic of the frontier documents: rounding half away from zero and the text of the amounts.</summary>
public static class FrontierDecimals
{
    /// <summary>Rounds half away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <param name="places">The decimal places.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value, int places = 2) => decimal.Round(value, places, MidpointRounding.AwayFromZero);

    /// <summary>Writes an amount with two decimals ("1234.50").</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Money(decimal value) => Round(value).ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>Writes an exchange rate with six decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Rate(decimal value) => Round(value, 6).ToString("0.000000", CultureInfo.InvariantCulture);

    /// <summary>Writes a number rounded to two decimals without trailing zeros ("80", "23.5").</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Trimmed(decimal value) => Round(value).ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>Writes a quantity of days without trailing zeros.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Days(decimal value) => Round(value).ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>Returns the larger of two values.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns>The larger value.</returns>
    public static decimal Max(decimal left, decimal right) => left >= right ? left : right;

    /// <summary>Returns the absolute value of a total, so a deduction booked as a negative line reads as a positive amount.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded absolute value.</returns>
    public static decimal Absolute(decimal value) => Round(value < 0m ? -value : value);
}
