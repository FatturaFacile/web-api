// <copyright file="ItalianVatMoney.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ItalianVat;

/// <summary>
/// The rounding and the canonical text of the amounts of the Italian VAT module (Laravel "Decimal::round2": two decimals, half
/// away from zero).
/// </summary>
public static class ItalianVatMoney
{
    /// <summary>
    /// Rounds to two decimals, half away from zero.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round2(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Writes a value with two decimals.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal value) => Round2(value).ToString("F2", CultureInfo.InvariantCulture);
}
