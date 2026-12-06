// <copyright file="FiscalIdentifiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// Format and checksum rules of the fiscal identifiers of the supported countries: the Italian VAT number (partita
/// IVA, 11 digits with a check digit) and the Swiss UID ("CHE" followed by 9 digits, the last one a modulo 11 check
/// digit).
/// </summary>
public static partial class FiscalIdentifiers
{
    /// <summary>
    /// The country code of Italy.
    /// </summary>
    public const string Italy = "IT";

    /// <summary>
    /// The country code of Switzerland.
    /// </summary>
    public const string Switzerland = "CH";

    private static readonly int[] SwissWeights = [5, 4, 3, 2, 7, 6, 5, 4];

    [GeneratedRegex(@"^\d{11}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ItalianVatPattern { get; }

    [GeneratedRegex(@"^CHE(?<digits>\d{9})(MWST|TVA|IVA|VAT|HR)?$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SwissUidPattern { get; }

    /// <summary>
    /// Determines whether a country has fiscal identifier rules.
    /// </summary>
    /// <param name="country">The ISO 3166-1 alpha-2 code, upper case.</param>
    /// <returns><see langword="true"/> for "IT" and "CH".</returns>
    public static bool IsSupportedCountry(string? country) =>
        string.Equals(country, Italy, StringComparison.Ordinal) || string.Equals(country, Switzerland, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether an identifier is well formed for a country.
    /// </summary>
    /// <param name="country">The country code ("IT" or "CH"); any other country has no valid format.</param>
    /// <param name="identifier">The identifier, in any notation.</param>
    /// <returns><see langword="true"/> when the format and the check digit are valid.</returns>
    public static bool IsValid(string? country, string? identifier)
    {
        var normalized = Contact.NormalizeIdentifier(identifier);
        return normalized is not null && country switch
        {
            Italy => IsValidItalianVat(normalized),
            Switzerland => IsValidSwissUid(normalized),
            _ => false,
        };
    }

    /// <summary>
    /// Determines whether a normalized value is an Italian VAT number (an optional "IT" prefix is accepted).
    /// </summary>
    /// <param name="normalized">The normalized identifier.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValidItalianVat(string normalized)
    {
        ArgumentNullException.ThrowIfNull(normalized);
        var digits = normalized.StartsWith(Italy, StringComparison.Ordinal) ? normalized[2..] : normalized;
        if (!ItalianVatPattern.IsMatch(digits))
        {
            return false;
        }

        var sum = 0;
        for (var index = 0; index < 10; index++)
        {
            var digit = digits[index] - '0';
            if (index % 2 != 0)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
        }

        var remainder = sum % 10;
        return (remainder == 0 ? 0 : 10 - remainder) == digits[10] - '0';
    }

    /// <summary>
    /// Determines whether a normalized value is a Swiss UID ("CHE" and 9 digits, optionally followed by the tax suffix
    /// MWST, TVA, IVA, VAT or HR).
    /// </summary>
    /// <param name="normalized">The normalized identifier.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValidSwissUid(string normalized)
    {
        ArgumentNullException.ThrowIfNull(normalized);
        var match = SwissUidPattern.Match(normalized);
        if (!match.Success)
        {
            return false;
        }

        var digits = match.Groups["digits"].Value;
        var sum = 0;
        for (var index = 0; index < SwissWeights.Length; index++)
        {
            sum += (digits[index] - '0') * SwissWeights[index];
        }

        var check = 11 - (sum % 11);
        if (check == 11)
        {
            check = 0;
        }

        return check != 10 && check == digits[8] - '0';
    }

}
