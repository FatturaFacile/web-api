// <copyright file="DecimalText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.AgentCommissions.Common;

/// <summary>
/// Writes the decimals of the module as text with the fixed scale of the Laravel resources ("12.5000", "100.00").
/// </summary>
public static class DecimalText
{
    /// <summary>The scale of a rate.</summary>
    public const int RateScale = 4;

    /// <summary>The scale of an amount.</summary>
    public const int AmountScale = 2;

    /// <summary>Formats a decimal with a scale.</summary>
    /// <param name="value">The value.</param>
    /// <param name="scale">The number of decimals.</param>
    /// <returns>The text.</returns>
    public static string Format(decimal value, int scale) =>
        value.ToString("F" + scale.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>Formats an optional decimal with a scale.</summary>
    /// <param name="value">The value.</param>
    /// <param name="scale">The number of decimals.</param>
    /// <returns>The text, or <see langword="null"/> without a value.</returns>
    public static string? FormatOrNull(decimal? value, int scale) => value is null ? null : Format(value.Value, scale);
}
