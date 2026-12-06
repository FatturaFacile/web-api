// <copyright file="ReceivablesText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Formats the amounts of the receivables responses as the Laravel API does: a string with two decimals.
/// </summary>
public static class ReceivablesText
{
    private const string TwoDecimals = "F2";

    /// <summary>
    /// Formats an amount rounded to cents.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text, for example "1250.00".</returns>
    public static string Money(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero).ToString(TwoDecimals, CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats an optional amount.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? MoneyOrNull(decimal? amount) => amount is { } value ? Money(value) : null;

    /// <summary>
    /// Formats a day as "yyyy-MM-dd".
    /// </summary>
    /// <param name="date">The day.</param>
    /// <returns>The text.</returns>
    public static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
