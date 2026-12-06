// <copyright file="SubledgerAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Ledger.Subledgers;

/// <summary>
/// Formats the amounts of the subledgers like a Laravel "decimal:4" cast.
/// </summary>
public static class SubledgerAmounts
{
    /// <summary>
    /// Formats an amount with four decimals.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The amount as text.</returns>
    public static string Format(decimal amount) => amount.ToString("F4", CultureInfo.InvariantCulture);
}
