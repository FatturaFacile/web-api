// <copyright file="PayableInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Reads the raw text of the payables requests once the validators accepted it (the Laravel "date", "uuid", "boolean" and "size"
/// rules).
/// </summary>
public static class PayableInputs
{
    private static readonly string[] Booleans = ["1", "0", "true", "false"];

    /// <summary>
    /// Parses a date as the Laravel "date" rule does.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The day; <see langword="null"/> when the text is blank or not a date.</returns>
    public static DateOnly? Day(string? value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? DateOnly.FromDateTime(parsed) : null;

    /// <summary>
    /// Parses a UUID.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The identifier; <see langword="null"/> when the text is blank or not a UUID.</returns>
    public static Guid? Id(string? value) =>
        Guid.TryParseExact(value?.Trim(), "D", out var id) ? id : null;

    /// <summary>
    /// Determines whether a text is a boolean the Laravel "boolean" rule accepts.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> for 1, 0, true and false.</returns>
    public static bool IsBoolean(string? value) => Booleans.Contains(value?.Trim(), StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Reads a boolean accepted by <see cref="IsBoolean"/>.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The flag; <see langword="null"/> when the text is blank or not a boolean.</returns>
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

    /// <summary>
    /// Reads a whole number.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The number; <see langword="null"/> when the text is not an integer.</returns>
    public static int? Number(string? value) =>
        int.TryParse(value?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
}
