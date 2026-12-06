// <copyright file="LedgerDateFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// Dates and instants of the ledger payloads in one format (Laravel "LedgerDateFormat"): "yyyy-MM-dd" for dates and ISO 8601 with the
/// UTC offset for instants.
/// </summary>
public static class LedgerDateFormat
{
    private const string DayFormat = "yyyy-MM-dd";

    private const string InstantFormat = "yyyy-MM-dd'T'HH:mm:sszzz";

    /// <summary>
    /// Formats a calendar date.
    /// </summary>
    /// <param name="value">The date.</param>
    /// <returns>The date as "yyyy-MM-dd".</returns>
    public static string Day(DateOnly value) => value.ToString(DayFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats an instant (stored in UTC).
    /// </summary>
    /// <param name="value">The instant, or <see langword="null"/>.</param>
    /// <returns>The instant as ISO 8601 (for example "2026-03-31T10:00:00+00:00"), or <see langword="null"/> when empty.</returns>
    public static string? Instant(DateTime? value) =>
        value is null
            ? null
            : new DateTimeOffset(DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)).ToString(InstantFormat, CultureInfo.InvariantCulture);
}
