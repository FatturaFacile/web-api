// <copyright file="ProcurementDecimal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// The decimal rules of the procurement figures (Laravel "Decimal" support class): half-up rounding and two-decimal texts.
/// </summary>
public static class ProcurementDecimal
{
    /// <summary>
    /// Rounds a number half away from zero.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <param name="scale">The decimal places.</param>
    /// <returns>The rounded number.</returns>
    public static decimal Round(decimal value, int scale = 2) => decimal.Round(value, scale, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Computes a part as a percentage of a whole.
    /// </summary>
    /// <param name="part">The part.</param>
    /// <param name="whole">The whole.</param>
    /// <returns>The percentage rounded to two decimals; zero when the whole is zero.</returns>
    public static decimal PercentOf(decimal part, decimal whole) => whole == 0m ? 0m : Round(part * 100m / whole);

    /// <summary>
    /// Writes a number with two decimals and a dot, as the Laravel "decimal:2" cast does.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>The text, for example "12.50".</returns>
    public static string Text(decimal value) => Round(value).ToString("F2", CultureInfo.InvariantCulture);

    /// <summary>
    /// Writes an optional number with two decimals.
    /// </summary>
    /// <param name="value">The number, or <see langword="null"/>.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? Text(decimal? value) => value is { } number ? Text(number) : null;

    /// <summary>
    /// Writes a number with a fixed count of decimals and a dot, as the Laravel "decimal:4" cast does.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <param name="scale">The decimal places.</param>
    /// <returns>The text, for example "12.5000" for a scale of four.</returns>
    public static string Text(decimal value, int scale) =>
        Round(value, scale).ToString("F" + scale.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>
    /// Writes an optional number with a fixed count of decimals.
    /// </summary>
    /// <param name="value">The number, or <see langword="null"/>.</param>
    /// <param name="scale">The decimal places.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? Text(decimal? value, int scale) => value is { } number ? Text(number, scale) : null;
}
