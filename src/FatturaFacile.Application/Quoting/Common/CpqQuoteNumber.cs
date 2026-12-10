// <copyright file="CpqQuoteNumber.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Quoting.Common;

/// <summary>
/// The number of an interactive quote: "OFF-2026-00001.01" is the first revision of the first quote of 2026.
/// </summary>
public static class CpqQuoteNumber
{
    /// <summary>
    /// Formats a quote number.
    /// </summary>
    /// <param name="prefix">The prefix.</param>
    /// <param name="year">The year.</param>
    /// <param name="sequence">The sequence inside the year.</param>
    /// <param name="revision">The revision.</param>
    /// <returns>The number.</returns>
    public static string Format(string prefix, int year, int sequence, int revision = 1)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{prefix}-{year:0000}-{sequence:00000}.{revision:00}");
    }
}
