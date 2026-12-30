// <copyright file="RunAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The text form of the amounts of a run.</summary>
public static class RunAmounts
{
    /// <summary>Formats an amount with two decimals.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public static string Format(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);
}
