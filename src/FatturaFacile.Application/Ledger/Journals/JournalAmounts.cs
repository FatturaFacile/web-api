// <copyright file="JournalAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The scale and the text format of the journal amounts (Laravel "decimal:4" and "decimal:6" casts).
/// </summary>
public static class JournalAmounts
{
    /// <summary>
    /// The widest conversion residual of one entry that a rounding line may absorb.
    /// </summary>
    public const decimal MaxConversionRounding = 0.01m;

    /// <summary>
    /// Rounds an amount to the scale of the ledger columns (4 decimals, half away from zero).
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Ledger(decimal value) => decimal.Round(value, JournalLine.AmountDecimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Rounds an exchange rate to the scale of the column (6 decimals, half away from zero).
    /// </summary>
    /// <param name="value">The rate.</param>
    /// <returns>The rounded rate.</returns>
    public static decimal Rate(decimal value) => decimal.Round(value, JournalLine.RateDecimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Formats an amount with four decimals (the "decimal:4" cast of Laravel).
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, as "1234.5000".</returns>
    public static string Text(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);
}
