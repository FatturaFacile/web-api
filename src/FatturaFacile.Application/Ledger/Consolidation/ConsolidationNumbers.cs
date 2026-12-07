// <copyright file="ConsolidationNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The rounding and formatting rules of the consolidation: amounts have four decimals, rates six, and every number is written with the
/// invariant culture.
/// </summary>
public static class ConsolidationNumbers
{
    /// <summary>
    /// Rounds an amount to four decimals, away from zero.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Amount(decimal value) => decimal.Round(value, ConsolidationRunBalance.AmountDecimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Rounds a rate to six decimals, away from zero.
    /// </summary>
    /// <param name="value">The rate.</param>
    /// <returns>The rounded rate.</returns>
    public static decimal Rate(decimal value) => decimal.Round(value, ConsolidationRunBalance.RateDecimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Writes an amount with four decimals.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>
    /// Writes a rate with six decimals.
    /// </summary>
    /// <param name="value">The rate.</param>
    /// <returns>The text.</returns>
    public static string RateText(decimal value) => value.ToString("0.000000", CultureInfo.InvariantCulture);

    /// <summary>
    /// Tells whether an amount is zero once it is rounded to four decimals.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns><see langword="true"/> when the rounded amount is zero.</returns>
    public static bool IsZero(decimal value) => Amount(value) == 0m;
}
