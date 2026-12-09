// <copyright file="QueryText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.AgentCommissions.Common;

/// <summary>
/// Reads the values of a query string the way Laravel does after "TrimStrings" and "ConvertEmptyStringsToNull": a blank value
/// is no value.
/// </summary>
public static class QueryText
{
    /// <summary>The format of a day.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>Trims a value and treats a blank one as missing.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The trimmed text, or <see langword="null"/> when it is blank.</returns>
    public static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>Reads a day written as "yyyy-MM-dd".</summary>
    /// <param name="value">The value.</param>
    /// <returns>The day, or <see langword="null"/> when the value is blank or not a day.</returns>
    public static DateOnly? Date(string? value) =>
        Clean(value) is { } text && DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>Reads a whole number.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The number, or <see langword="null"/> when the value is blank or not a whole number.</returns>
    public static int? WholeNumber(string? value) =>
        Clean(value) is { } text && int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>Reads an identifier.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The identifier, or <see langword="null"/> when the value is blank or not a UUID.</returns>
    public static Guid? Uuid(string? value) =>
        Clean(value) is { } text && Guid.TryParse(text, out var id) ? id : null;
}
