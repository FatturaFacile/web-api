// <copyright file="FiscalEngineFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.FiscalEngine;

/// <summary>
/// The input formats shared by the fiscal engine validators.
/// </summary>
public static partial class FiscalEngineFormats
{
    private const decimal MaxRuleValue = 9_999_999_999m;

    [GeneratedRegex(@"^[A-Za-z0-9_.\-]{1,60}\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }

    /// <summary>Whether the value is two letters.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a country code.</returns>
    public static bool IsCountry(string? value) => value is { Length: 2 } && value.All(char.IsAsciiLetter);

    /// <summary>Whether the value is a rule code.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a code.</returns>
    public static bool IsCode(string? value) => value is not null && CodePattern.IsMatch(value);

    /// <summary>Whether the numeric value of a rule fits the column.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when absent or in range.</returns>
    public static bool IsRuleValue(decimal? value) => value is null || Math.Abs(value.Value) <= MaxRuleValue;

    /// <summary>Parses a "yyyy-MM-dd" date.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The date, or <see langword="null"/>.</returns>
    public static DateOnly? Date(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
}
