// <copyright file="PresentationScale.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Accruals;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// How the amounts of a report are shown: in the accounting currency of the tenant, or translated into a presentation currency at one rate.
/// </summary>
/// <param name="Accounting">The accounting currency of the tenant.</param>
/// <param name="Currency">The currency the amounts are shown in.</param>
/// <param name="Rate">The accounting currency units per unit of the presentation currency (1 when nothing is translated).</param>
/// <param name="Converted">Whether the amounts are translated.</param>
public sealed record PresentationScale(string Accounting, string Currency, decimal Rate, bool Converted)
{
    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// Gets the rate as text with six decimals, or <see langword="null"/> when nothing is translated.
    /// </summary>
    public string? RateText => Converted ? Rate.ToString("0.000000", CultureInfo.InvariantCulture) : null;

    /// <summary>
    /// Builds the scale that leaves the amounts in the accounting currency.
    /// </summary>
    /// <param name="accounting">The accounting currency.</param>
    /// <returns>The scale.</returns>
    public static PresentationScale None(string accounting) => new(accounting, accounting, 1m, Converted: false);

    /// <summary>
    /// Translates an amount of the accounting currency.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The amount in the presentation currency.</returns>
    public decimal Apply(decimal amount) => Converted ? amount / Rate : amount;

    /// <summary>
    /// Translates an amount and writes it with four decimals.
    /// </summary>
    /// <param name="amount">The amount of the accounting currency.</param>
    /// <returns>The amount as text.</returns>
    public string Text(decimal amount) => AccrualAmounts.Text4(Apply(amount));
}
