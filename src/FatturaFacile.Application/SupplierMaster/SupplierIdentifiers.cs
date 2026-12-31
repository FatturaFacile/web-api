// <copyright file="SupplierIdentifiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Common.Validation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Validates and normalises the Swiss and Italian fiscal and banking identifiers.</summary>
public static partial class SupplierIdentifiers
{
    private const string OddValues = "1,0,5,7,9,13,15,17,19,21,2,4,18,20,11,3,6,8,12,14,16,10,22,25,24,23";

    private static readonly int[] OddByPosition = [.. OddValues.Split(',').Select(v => int.Parse(v, System.Globalization.CultureInfo.InvariantCulture))];

    private static readonly int[] UidWeights = [5, 4, 3, 2, 7, 6, 5, 4];

    [GeneratedRegex(@"^CHE[-\s]?(?<a>\d{3})[.\s]?(?<b>\d{3})[.\s]?(?<c>\d{3})(?:\s*(?<s>MWST|TVA|IVA))?$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex UidPattern { get; }

    [GeneratedRegex(@"[\s.\-]", RegexOptions.None, 1000)]
    private static partial Regex Separators { get; }

    [GeneratedRegex("^[A-Z]{6}[0-9LMNPQRSTUV]{2}[A-EHLMPR-T][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]$", RegexOptions.None, 1000)]
    private static partial Regex CodicePattern { get; }

    [GeneratedRegex("^[A-Za-z0-9]{7}$", RegexOptions.None, 1000)]
    private static partial Regex SdiPattern { get; }

    /// <summary>Reads a Swiss UID (CHE-123.456.789, optionally with MWST, TVA or IVA).</summary>
    /// <param name="value">The raw value.</param>
    /// <returns>The identifier, or <see langword="null"/> when invalid.</returns>
    public static SwissUidValue? SwissUid(string? value)
    {
        var match = UidPattern.Match((value ?? string.Empty).Trim().ToUpperInvariant());
        if (!match.Success)
        {
            return null;
        }

        var digits = match.Groups["a"].Value + match.Groups["b"].Value + match.Groups["c"].Value;
        var sum = UidWeights.Select((weight, i) => weight * (digits[i] - '0')).Sum();
        var check = 11 - (sum % 11);
        check = check == 11 ? 0 : check;
        if (check == 10 || check != digits[8] - '0')
        {
            return null;
        }

        var suffix = match.Groups["s"].Success ? match.Groups["s"].Value : null;
        return new SwissUidValue($"CHE-{digits[..3]}.{digits[3..6]}.{digits[6..]}", suffix, digits);
    }

    /// <summary>Reads an Italian VAT number (11 digits with check digit, "IT" prefix accepted).</summary>
    /// <param name="value">The raw value.</param>
    /// <returns>The digits, or <see langword="null"/> when invalid.</returns>
    public static string? PartitaIva(string? value)
    {
        var digits = Separators.Replace(value ?? string.Empty, string.Empty).ToUpperInvariant();
        digits = digits.StartsWith("IT", StringComparison.Ordinal) ? digits[2..] : digits;
        return HasValidPartitaIvaChecksum(digits) ? digits : null;
    }

    /// <summary>Reads an Italian tax code (16 characters, or 11 digits for companies).</summary>
    /// <param name="value">The raw value.</param>
    /// <returns>The code, or <see langword="null"/> when invalid.</returns>
    public static string? CodiceFiscale(string? value)
    {
        var code = Separators.Replace(value ?? string.Empty, string.Empty).ToUpperInvariant();
        var valid = code.Length == 11
            ? HasValidPartitaIvaChecksum(code)
            : CodicePattern.IsMatch(code) && CheckLetter(code[..15]) == code[15];
        return valid ? code : null;
    }

    /// <summary>Reads an IBAN, with the national check letter of Italian accounts.</summary>
    /// <param name="value">The raw value.</param>
    /// <returns>The compact IBAN, or <see langword="null"/> when invalid.</returns>
    public static string? Iban(string? value)
    {
        var iban = IbanValidator.Normalize(value);
        if (!IbanValidator.IsValid(iban))
        {
            return null;
        }

        var italian = iban.StartsWith("IT", StringComparison.Ordinal);
        return italian && CheckLetter(iban[5..]) != iban[4] ? null : iban;
    }

    /// <summary>Gets the clearing number of a Swiss or Liechtenstein IBAN.</summary>
    /// <param name="iban">The compact IBAN.</param>
    /// <returns>The clearing number, or <see langword="null"/>.</returns>
    public static string? ClearingNumber(string iban)
    {
        ArgumentNullException.ThrowIfNull(iban);
        var swiss = iban.StartsWith("CH", StringComparison.Ordinal) || iban.StartsWith("LI", StringComparison.Ordinal);
        return swiss && iban.Length >= 9 ? iban[4..9] : null;
    }

    /// <summary>Determines whether a value is an SDI recipient code (7 letters or digits).</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool IsSdiCode(string? value) => value is not null && SdiPattern.IsMatch(value);

    private static bool HasValidPartitaIvaChecksum(string digits)
    {
        if (digits.Length != 11 || !digits.All(char.IsAsciiDigit) || digits.All(c => c == '0'))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 10; i++)
        {
            var digit = (digits[i] - '0') * (i % 2 != 0 ? 2 : 1);
            sum += digit > 9 ? digit - 9 : digit;
        }

        var expected = (10 - (sum % 10)) % 10;
        return expected == digits[10] - '0';
    }

    private static char CheckLetter(string characters)
    {
        var sum = 0;
        for (var i = 0; i < characters.Length; i++)
        {
            var position = char.IsAsciiDigit(characters[i]) ? characters[i] - '0' : characters[i] - 'A';
            sum += i % 2 == 0 ? OddByPosition[position] : position;
        }

        return (char)('A' + (sum % 26));
    }
}
