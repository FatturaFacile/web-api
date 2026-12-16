// <copyright file="CurrencyAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Currencies.Positions;

/// <summary>The rounding and the text of the amounts and rates of the currency resources.</summary>
public static class CurrencyAmounts
{
    /// <summary>Rounds an amount to the cent, away from zero.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Writes an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Money(decimal value) => Round(value).ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>Writes a balance in a currency with four decimals.</summary>
    /// <param name="value">The balance.</param>
    /// <returns>The text.</returns>
    public static string Balance(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero).ToString("0.0000", CultureInfo.InvariantCulture);
}
