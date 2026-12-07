// <copyright file="GeneralLedgerDateFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// The date formats of the general ledger listing (Laravel "GeneralLedgerExportService::DATE_*").
/// </summary>
public static class GeneralLedgerDateFormats
{
    /// <summary>
    /// The ISO format "yyyy-MM-dd".
    /// </summary>
    public const string Iso = "iso";

    /// <summary>
    /// The European format "dd/MM/yyyy".
    /// </summary>
    public const string European = "european";

    /// <summary>
    /// Gets every date format.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Iso, European];

    /// <summary>
    /// Formats a day.
    /// </summary>
    /// <param name="value">The day.</param>
    /// <param name="dateFormat">The format; ISO when empty or unknown.</param>
    /// <returns>The day as text.</returns>
    public static string Format(DateOnly value, string? dateFormat) =>
        string.Equals(dateFormat, European, StringComparison.Ordinal)
            ? value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            : LedgerDateFormat.Day(value);
}
