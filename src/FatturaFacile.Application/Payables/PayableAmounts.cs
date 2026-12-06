// <copyright file="PayableAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Amount helpers shared by the payables presenters: cent arithmetic and the two-decimal text of the client contract.
/// </summary>
public static class PayableAmounts
{
    /// <summary>
    /// Subtracts two amounts and rounds the result to the cent.
    /// </summary>
    /// <param name="left">The minuend.</param>
    /// <param name="right">The subtrahend.</param>
    /// <returns>The difference.</returns>
    public static decimal Subtract(decimal left, decimal right) => PayableMoney.Round(left - right);

    /// <summary>
    /// Adds two amounts and rounds the result to the cent.
    /// </summary>
    /// <param name="left">The first amount.</param>
    /// <param name="right">The second amount.</param>
    /// <returns>The sum.</returns>
    public static decimal Add(decimal left, decimal right) => PayableMoney.Round(left + right);

    /// <summary>
    /// Writes an amount with two decimals and a dot, as the client contract carries money.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal amount) => amount.ToString("F2", CultureInfo.InvariantCulture);

    /// <summary>
    /// Writes a moment as an ISO 8601 instant with a numeric offset ("2026-06-01T10:00:00+00:00").
    /// </summary>
    /// <param name="moment">The moment, in UTC.</param>
    /// <returns>The text.</returns>
    public static string Instant(DateTime moment) =>
        new DateTimeOffset(DateTime.SpecifyKind(moment, DateTimeKind.Utc)).ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture);
}
