// <copyright file="AccrualAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The rounding and the text of the amounts of the accruals module (Laravel "Decimal" helper): amounts are rounded half up to the cent
/// and written with two decimals, the stored figures keep four.
/// </summary>
public static class AccrualAmounts
{
    private const decimal EightDecimals = 100_000_000m;

    /// <summary>
    /// Rounds an amount half up to the cent.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round2(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Keeps the first eight decimals of an amount, as the arbitrary precision division of Laravel does before the rounding.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The truncated amount.</returns>
    public static decimal Truncate8(decimal value) => decimal.Truncate(value * EightDecimals) / EightDecimals;

    /// <summary>
    /// Writes an amount with two decimals.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, as "1234.50".</returns>
    public static string Text(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>
    /// Writes an amount with four decimals, as the stored columns are.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, as "1234.5000".</returns>
    public static string Text4(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>
    /// Writes a rate with eight decimals.
    /// </summary>
    /// <param name="value">The rate.</param>
    /// <returns>The text, as "1.10000000".</returns>
    public static string Text8(decimal value) => value.ToString("0.00000000", CultureInfo.InvariantCulture);

    /// <summary>
    /// Reads an amount written by <see cref="Text"/>.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The amount.</returns>
    public static decimal Parse(string text) => decimal.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
}
