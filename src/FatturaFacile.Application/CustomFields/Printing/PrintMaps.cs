// <copyright file="PrintMaps.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Builds the variable maps of the templates.</summary>
public static class PrintMaps
{
    /// <summary>Builds a map.</summary>
    /// <param name="entries">The entries.</param>
    /// <returns>The map.</returns>
    public static IReadOnlyDictionary<string, object?> Of(params (string Key, object? Value)[] entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        return entries.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal);
    }

    /// <summary>Formats a day the way the templates read it.</summary>
    /// <param name="value">The day.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? Day(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Builds the lines of an address: street, place and country.</summary>
    /// <param name="street">The street.</param>
    /// <param name="number">The house number.</param>
    /// <param name="postalCode">The postal code.</param>
    /// <param name="city">The city.</param>
    /// <param name="country">The country.</param>
    /// <returns>The lines that hold text.</returns>
    public static IReadOnlyList<object?> Address(string? street, string? number, string? postalCode, string? city, string? country) =>
        [.. new[] { $"{street} {number}".Trim(), $"{postalCode} {city}".Trim(), country ?? string.Empty }.Where(l => l.Length > 0)];
}
