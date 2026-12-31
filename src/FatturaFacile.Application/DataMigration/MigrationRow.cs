// <copyright file="MigrationRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.DataMigration;

/// <summary>A validated row ready to be written.</summary>
/// <param name="Id">The staged row.</param>
/// <param name="Index">The row number.</param>
/// <param name="Values">The mapped values.</param>
public sealed record MigrationRow(Guid Id, int Index, IReadOnlyDictionary<string, string> Values)
{
    /// <summary>Gets a value.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The text, or null when empty.</returns>
    public string? Text(string field) => Values.GetValueOrDefault(field) is { Length: > 0 } value ? value : null;

    /// <summary>Gets an amount.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The number, zero when empty.</returns>
    public decimal Amount(string field) => decimal.TryParse(Text(field), NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : 0m;

    /// <summary>Gets a date.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The date, or null when empty.</returns>
    public DateOnly? Date(string field) =>
        DateOnly.TryParseExact(Text(field), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
}
