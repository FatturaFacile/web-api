// <copyright file="LeaseMoney.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.LeaseAccounting.Common;

/// <summary>Rounding and formatting of lease amounts and rates.</summary>
public static class LeaseMoney
{
    /// <summary>Rounds to two decimals, half away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Formats an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal value) => Round(value).ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>Formats an optional amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? OptionalText(decimal? value) => value is { } amount ? Text(amount) : null;

    /// <summary>Formats a rate with six decimals.</summary>
    /// <param name="value">The rate.</param>
    /// <returns>The text.</returns>
    public static string Rate(decimal value) => Math.Round(value, 6, MidpointRounding.AwayFromZero).ToString("0.000000", CultureInfo.InvariantCulture);
}
