// <copyright file="ItalianTaxCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// Formal checks of the Italian tax identifiers written in the telematic files: check digit of the company codes, check
/// character and plausible birth date of the personal codes.
/// </summary>
public static partial class ItalianTaxCodes
{
    private const int CompanyCodeLength = 11;
    private const int ProgressiveLength = 7;
    private const int PersonCodeLength = 16;
    private const string Months = "ABCDEHLMPRST";
    private const string Omocodia = "LMNPQRSTUV";
    private const int FemaleOffset = 40;

    private static readonly int[] OddValues = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23];

    private static readonly int[] MonthDays = [31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

    [GeneratedRegex("^[A-Z]{6}[0-9LMNPQRSTUV]{2}[ABCDEHLMPRST][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PersonPattern { get; }

    /// <summary>Determines whether a value is a valid Partita IVA (11 digits, no prefix).</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValidVatNumber(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length == CompanyCodeLength
            && FiscalIdentifiers.IsValidItalianVat(value)
            && value[..ProgressiveLength].Any(c => c != '0');
    }

    /// <summary>Determines whether a value is a valid codice fiscale of a company (11 digits) or of a person (16 characters).</summary>
    /// <param name="value">The upper-case value without spaces.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValidTaxCode(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length switch
        {
            CompanyCodeLength => IsValidVatNumber(value),
            PersonCodeLength => IsValidPersonCode(value),
            _ => false,
        };
    }

    private static bool IsValidPersonCode(string code)
    {
        if (!PersonPattern.IsMatch(code))
        {
            return false;
        }

        var sum = 0;
        for (var index = 0; index < PersonCodeLength - 1; index++)
        {
            var character = code[index];
            var value = char.IsAsciiDigit(character) ? character - '0' : character - 'A';

            // Positions are 1-based in the specification: odd positions use the conversion table.
            sum += index % 2 == 0 ? OddValues[value] : value;
        }

        return (char)('A' + (sum % OddValues.Length)) == code[PersonCodeLength - 1] && HasPlausibleBirthDate(code);
    }

    private static bool HasPlausibleBirthDate(string code)
    {
        var month = Months.IndexOf(code[8], StringComparison.Ordinal);
        var day = (Digit(code[9]) * 10) + Digit(code[10]);
        if (day > FemaleOffset)
        {
            day -= FemaleOffset;
        }

        return day >= 1 && day <= MonthDays[month];
    }

    private static int Digit(char character) =>
        char.IsAsciiDigit(character) ? character - '0' : Omocodia.IndexOf(character, StringComparison.Ordinal);
}
