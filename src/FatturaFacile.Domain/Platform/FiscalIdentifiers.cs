// <copyright file="FiscalIdentifiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// Formal checks of the fiscal identifiers of a tenant (Laravel "FiscalIdentifiers" and "TaxIdentifier").
/// </summary>
public static partial class FiscalIdentifiers
{
    private const int MaxEoriLength = 17;

    private static readonly int[] SwissUidWeights = [5, 4, 3, 2, 7, 6, 5, 4];

    [GeneratedRegex(@"[\s.\-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SeparatorPattern { get; }

    [GeneratedRegex("^[A-Z]{2}[A-Z0-9]{1,16}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex EoriShapePattern { get; }

    [GeneratedRegex(@"^CHE\d{9}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SwissEoriPattern { get; }

    [GeneratedRegex(@"^IT(?:\d{11}|[A-Z0-9]{16})$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ItalianEoriPattern { get; }

    /// <summary>
    /// Removes spaces, dots and dashes, upper-cases the text and drops a leading "IT", so "IT 123" and "123" are the
    /// same VAT number.
    /// </summary>
    /// <param name="value">The VAT number as typed.</param>
    /// <returns>The compact form, empty when nothing is left.</returns>
    public static string CompactVatNumber(string? value)
    {
        var compact = SeparatorPattern.Replace(value ?? string.Empty, string.Empty).ToUpperInvariant();
        return compact.StartsWith("IT", StringComparison.Ordinal) ? compact[2..] : compact;
    }

    /// <summary>
    /// Determines whether a text is an EORI number (for example "IT12345678901" or "CHE123456788").
    /// </summary>
    /// <param name="value">The EORI number, separators allowed.</param>
    /// <returns><see langword="true"/> when the number is formally valid.</returns>
    public static bool IsValidEori(string? value)
    {
        var eori = SeparatorPattern.Replace(value ?? string.Empty, string.Empty).ToUpperInvariant();
        return EoriShapePattern.IsMatch(eori) && IsValidForCountry(eori);
    }

    private static bool IsValidForCountry(string eori) => eori switch
    {
        _ when eori.StartsWith("CHE", StringComparison.Ordinal) => SwissEoriPattern.IsMatch(eori) && HasValidSwissUidChecksum(eori[3..]),
        _ when eori.StartsWith("IT", StringComparison.Ordinal) => ItalianEoriPattern.IsMatch(eori),
        _ => eori.Length <= MaxEoriLength,
    };

    private static bool HasValidSwissUidChecksum(string digits)
    {
        var sum = 0;
        for (var i = 0; i < SwissUidWeights.Length; i++)
        {
            sum += (digits[i] - '0') * SwissUidWeights[i];
        }

        var check = 11 - (sum % 11);
        if (check == 11)
        {
            check = 0;
        }

        return check != 10 && check == int.Parse(digits[8].ToString(), CultureInfo.InvariantCulture);
    }
}
