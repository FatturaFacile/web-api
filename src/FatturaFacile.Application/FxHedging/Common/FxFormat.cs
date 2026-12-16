// <copyright file="FxFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>The rounding of the amounts and rates of the module (Laravel "Dec::money" and "Dec::round").</summary>
public static class FxFormat
{
    /// <summary>The decimals of an amount.</summary>
    public const int MoneyDecimals = 2;

    /// <summary>The decimals of a rate.</summary>
    public const int RateDecimals = 8;

    /// <summary>The decimals of a percentage.</summary>
    public const int PercentDecimals = 4;

    /// <summary>Rounds a value to a number of decimals, halves away from zero (Laravel "Dec::round").</summary>
    /// <param name="value">The value.</param>
    /// <param name="decimals">The decimals.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);

    /// <summary>Rounds an amount to cents, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Money(decimal value) => Math.Round(value, MoneyDecimals, MidpointRounding.AwayFromZero);

    /// <summary>Writes an amount with two decimals, as the messages of the errors show it.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text, with a dot as the decimal separator.</returns>
    public static string Text(decimal value) => Money(value).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Rounds a rate to eight decimals, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Rate(decimal value) => Math.Round(value, RateDecimals, MidpointRounding.AwayFromZero);
}
