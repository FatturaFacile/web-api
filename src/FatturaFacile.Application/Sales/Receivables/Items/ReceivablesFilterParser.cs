// <copyright file="ReceivablesFilterParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Reads the raw text of <see cref="ReceivablesFilter"/> once the validator accepted it.
/// </summary>
public static class ReceivablesFilterParser
{
    /// <summary>
    /// Parses a day.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The day; <see langword="null"/> when the text is empty or not a date.</returns>
    public static DateOnly? Day(string? value) =>
        DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>
    /// Parses a boolean written as 1, 0, true or false.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The flag; <see langword="null"/> when the text is not a boolean.</returns>
    public static bool? Flag(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "1" or "true" => true,
        "0" or "false" => false,
        _ => null,
    };

    /// <summary>
    /// Trims a text and turns a blank into <see langword="null"/>.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The trimmed text.</returns>
    public static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
