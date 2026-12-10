// <copyright file="PricingMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// The fixed-scale arithmetic of the price resolution. The Laravel engine computes with BC Math strings, which truncate
/// at the scale of every operation; these helpers truncate the same way so the figures match.
/// </summary>
public static class PricingMath
{
    /// <summary>
    /// Truncates a number towards zero at a number of decimals.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <param name="scale">The decimals to keep (0 to 8).</param>
    /// <returns>The truncated number.</returns>
    public static decimal Truncate(decimal value, int scale)
    {
        var factor = Factor(scale);
        return Math.Truncate(value * factor) / factor;
    }

    /// <summary>
    /// Formats a number with a fixed number of decimals, truncating the excess (the "bcadd($x, '0', scale)" of the Laravel engine).
    /// </summary>
    /// <param name="value">The number.</param>
    /// <param name="scale">The decimals.</param>
    /// <returns>The text, with a decimal point.</returns>
    public static string Format(decimal value, int scale) =>
        Truncate(value, scale).ToString("F" + scale.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats an optional number.
    /// </summary>
    /// <param name="value">The number, or <see langword="null"/>.</param>
    /// <param name="scale">The decimals.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? Format(decimal? value, int scale) => value is { } number ? Format(number, scale) : null;

    private static decimal Factor(int scale)
    {
        var factor = 1m;
        for (var i = 0; i < scale; i++)
        {
            factor *= 10m;
        }

        return factor;
    }
}
