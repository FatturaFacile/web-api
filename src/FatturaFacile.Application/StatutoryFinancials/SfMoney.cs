// <copyright file="SfMoney.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Amounts with four decimals, rounded half away from zero; they travel as decimal strings.</summary>
public static class SfMoney
{
    /// <summary>Rounds an amount.</summary>
    /// <param name="value">The amount.</param>
    /// <param name="scale">The decimals.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal value, int scale = 4) => Math.Round(value, scale, MidpointRounding.AwayFromZero);

    /// <summary>Writes an amount.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The amount with four decimals.</returns>
    public static string Text(decimal value) => Round(value).ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>Reads an amount.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The amount; zero when the text is not a number.</returns>
    public static decimal Parse(string? value) =>
        decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var amount) ? amount : 0m;

    /// <summary>Gets an amount of a map, zero when missing.</summary>
    /// <param name="amounts">The amounts by line code.</param>
    /// <param name="code">The line code.</param>
    /// <returns>The amount.</returns>
    public static decimal Of(this IReadOnlyDictionary<string, decimal> amounts, string code)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        return amounts.TryGetValue(code, out var amount) ? amount : 0m;
    }

    /// <summary>Adds to an amount of a map.</summary>
    /// <param name="amounts">The amounts by line code.</param>
    /// <param name="code">The line code.</param>
    /// <param name="amount">The amount to add.</param>
    public static void Accumulate(this IDictionary<string, decimal> amounts, string code, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        amounts[code] = amounts.TryGetValue(code, out var current) ? current + amount : amount;
    }
}
