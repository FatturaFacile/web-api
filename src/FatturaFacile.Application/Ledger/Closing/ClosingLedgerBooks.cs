// <copyright file="ClosingLedgerBooks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Accounting;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The ledger books a year-end closing request can name (Laravel "LedgerBook::accepted" and "LedgerBook::resolve"): the book codes
/// "01" statutory, "02" tax and "03" ifrs or the ledger types "statutory", "tax" and "ifrs"; the statutory book when none is given.
/// </summary>
public static class ClosingLedgerBooks
{
    /// <summary>
    /// Gets the accepted values.
    /// </summary>
    public static IReadOnlyList<string> Accepted { get; } = ["01", "02", "03", "statutory", "tax", "ifrs"];

    /// <summary>
    /// Determines whether a value names a ledger book; an empty value is accepted (it means the statutory book).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is empty or accepted.</returns>
    public static bool IsAccepted(string? value) => string.IsNullOrEmpty(value) || Accepted.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Resolves the book a request names.
    /// </summary>
    /// <param name="value">The value; an unknown or empty value is the statutory book.</param>
    /// <returns>The book.</returns>
    public static LedgerBook Resolve(string? value) => LedgerBookCodes.FromApi(value);
}
