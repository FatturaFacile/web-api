// <copyright file="KpiAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Analytics;

/// <summary>Formats and converts the figures of the indicators.</summary>
public static class KpiAmounts
{
    /// <summary>Writes a number with a fixed number of decimals.</summary>
    /// <param name="value">The number.</param>
    /// <param name="decimals">The decimals.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal value, int decimals = 2) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero).ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>The change in percent against a base.</summary>
    /// <param name="change">The change.</param>
    /// <param name="baseValue">The base.</param>
    /// <returns>The percentage, or <see langword="null"/> against a zero base.</returns>
    public static string? Percent(decimal change, decimal baseValue) =>
        baseValue == 0m ? null : Text(change * 100m / Math.Abs(baseValue));

    /// <summary>The factor that brings a document to the accounting currency.</summary>
    /// <param name="currency">The currency of the document.</param>
    /// <param name="rate">The exchange rate stored on the document.</param>
    /// <param name="accounting">The accounting currency.</param>
    /// <returns>The factor, or <see langword="null"/> when the document cannot be converted.</returns>
    public static decimal? Factor(string currency, decimal? rate, string accounting)
    {
        var stored = rate is 0m ? null : rate;
        return string.Equals(currency, accounting, StringComparison.OrdinalIgnoreCase) ? 1m : stored;
    }
}
