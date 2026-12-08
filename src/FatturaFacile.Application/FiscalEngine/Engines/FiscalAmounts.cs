// <copyright file="FiscalAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.FiscalEngine.Engines;

/// <summary>
/// Two-decimal amounts and percentages as the engine answers them.
/// </summary>
public static class FiscalAmounts
{
    /// <summary>Rounds half away from zero to the cent.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Formats with exactly two decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Format(decimal value) => Round(value).ToString("0.00", CultureInfo.InvariantCulture);
}
