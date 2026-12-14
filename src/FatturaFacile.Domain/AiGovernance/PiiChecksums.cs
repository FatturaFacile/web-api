// <copyright file="PiiChecksums.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The check digits of the identifiers the detector recognises (Laravel "PiiChecksums"). A candidate that fails its check digit is
/// not an identifier (an order number, a reference), which keeps the false positives out of the prompts.
/// </summary>
public static class PiiChecksums
{
    private static readonly Dictionary<string, int> IbanLengths = new(StringComparer.Ordinal)
    {
        ["CH"] = 21,
        ["LI"] = 21,
        ["IT"] = 27,
        ["DE"] = 22,
        ["FR"] = 27,
        ["AT"] = 20,
        ["ES"] = 24,
        ["GB"] = 22,
        ["NL"] = 18,
        ["BE"] = 16,
        ["LU"] = 20,
        ["PT"] = 25,
        ["IE"] = 22,
        ["SM"] = 27,
        ["MC"] = 27,
        ["DK"] = 18,
        ["SE"] = 24,
        ["NO"] = 15,
        ["FI"] = 18,
        ["PL"] = 28,
        ["CZ"] = 24,
        ["HU"] = 28,
        ["GR"] = 27,
        ["MT"] = 31,
        ["CY"] = 28,
        ["HR"] = 21,
        ["SI"] = 19,
        ["SK"] = 24,
        ["RO"] = 24,
        ["BG"] = 22,
    };

    private static readonly Dictionary<char, int> CodiceFiscaleOdd = new()
    {
        ['0'] = 1,
        ['1'] = 0,
        ['2'] = 5,
        ['3'] = 7,
        ['4'] = 9,
        ['5'] = 13,
        ['6'] = 15,
        ['7'] = 17,
        ['8'] = 19,
        ['9'] = 21,
        ['A'] = 1,
        ['B'] = 0,
        ['C'] = 5,
        ['D'] = 7,
        ['E'] = 9,
        ['F'] = 13,
        ['G'] = 15,
        ['H'] = 17,
        ['I'] = 19,
        ['J'] = 21,
        ['K'] = 2,
        ['L'] = 4,
        ['M'] = 18,
        ['N'] = 20,
        ['O'] = 11,
        ['P'] = 3,
        ['Q'] = 6,
        ['R'] = 8,
        ['S'] = 12,
        ['T'] = 14,
        ['U'] = 16,
        ['V'] = 10,
        ['W'] = 22,
        ['X'] = 25,
        ['Y'] = 24,
        ['Z'] = 23,
    };

    private static readonly int[] UidWeights = [5, 4, 3, 2, 7, 6, 5, 4];

    /// <summary>Gets the length of the IBAN of a country.</summary>
    /// <param name="countryCode">The two letter country code.</param>
    /// <returns>The length, or null for a country the table does not know.</returns>
    public static int? IbanLength(string countryCode)
    {
        ArgumentNullException.ThrowIfNull(countryCode);
        return IbanLengths.TryGetValue(countryCode.ToUpperInvariant(), out var length) ? length : null;
    }

    /// <summary>Checks an IBAN (ISO 13616): shape, length of the country and the mod 97 check.</summary>
    /// <param name="iban">The IBAN, with or without spaces.</param>
    /// <returns>True when the IBAN is valid.</returns>
    public static bool IbanValid(string iban)
    {
        ArgumentNullException.ThrowIfNull(iban);
        var compact = new string([.. iban.Where(c => !char.IsWhiteSpace(c))]).ToUpperInvariant();
        if (compact.Length is < 15 or > 34
            || !compact.Take(2).All(IsAsciiLetter)
            || !compact.Skip(2).Take(2).All(char.IsAsciiDigit)
            || !compact.Skip(4).All(c => IsAsciiLetter(c) || char.IsAsciiDigit(c)))
        {
            return false;
        }

        if (IbanLength(compact[..2]) is { } expected && compact.Length != expected)
        {
            return false;
        }

        var remainder = 0;
        foreach (var character in compact[4..] + compact[..4])
        {
            foreach (var digit in IsAsciiLetter(character) ? (character - 55).ToString(CultureInfo.InvariantCulture) : character.ToString())
            {
                remainder = ((remainder * 10) + (digit - '0')) % 97;
            }
        }

        return remainder == 1;
    }

    /// <summary>Checks a Swiss AHV / AVS number: 756 and nine digits, the last one the EAN-13 check digit.</summary>
    /// <param name="number">The number.</param>
    /// <returns>True when the number is valid.</returns>
    public static bool AvsValid(string number)
    {
        var digits = Digits(number);
        return digits.Length == 13 && digits.StartsWith("756", StringComparison.Ordinal) && Ean13(digits);
    }

    /// <summary>Checks an EAN-13 check digit.</summary>
    /// <param name="digits">Thirteen digits.</param>
    /// <returns>True when the last digit is the check digit of the first twelve.</returns>
    public static bool Ean13(string digits)
    {
        ArgumentNullException.ThrowIfNull(digits);
        if (digits.Length != 13 || !digits.All(char.IsAsciiDigit))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 12; i++)
        {
            sum += (digits[i] - '0') * (i % 2 == 0 ? 1 : 3);
        }

        return (10 - (sum % 10)) % 10 == digits[12] - '0';
    }

    /// <summary>Checks a Swiss UID (CHE and nine digits): modulo 11 check digit with the weights 5 4 3 2 7 6 5 4.</summary>
    /// <param name="uid">The UID.</param>
    /// <returns>True when the check digit is right.</returns>
    public static bool UidValid(string uid)
    {
        var digits = Digits(uid);
        if (digits.Length != 9)
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < UidWeights.Length; i++)
        {
            sum += (digits[i] - '0') * UidWeights[i];
        }

        var check = 11 - (sum % 11);
        return check != 10 && (check == 11 ? 0 : check) == digits[8] - '0';
    }

    /// <summary>Checks an Italian personal Codice Fiscale: sixteen characters with the check character of the odd and even table (omocodia letters are accepted).</summary>
    /// <param name="code">The code.</param>
    /// <returns>True when the check character is right.</returns>
    public static bool CodiceFiscaleValid(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        var upper = code.Trim().ToUpperInvariant();
        if (upper.Length != 16 || !upper.All(c => IsAsciiLetter(c) || char.IsAsciiDigit(c)))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 15; i++)
        {
            var character = upper[i];
            sum += i % 2 == 0 ? CodiceFiscaleOdd.GetValueOrDefault(character) : EvenValue(character);
        }

        return (char)('A' + (sum % 26)) == upper[15];
    }

    /// <summary>Checks an Italian Partita IVA, also the numeric Codice Fiscale of a company: eleven digits, Luhn variant on the first ten.</summary>
    /// <param name="number">The number, with or without the IT prefix.</param>
    /// <returns>True when the check digit is right.</returns>
    public static bool PartitaIvaValid(string number)
    {
        ArgumentNullException.ThrowIfNull(number);
        var trimmed = number.TrimStart();
        var digits = Digits(trimmed.StartsWith("IT", StringComparison.OrdinalIgnoreCase) ? trimmed[2..] : trimmed);
        if (digits.Length != 11 || digits.All(c => c == '0'))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 10; i++)
        {
            var digit = digits[i] - '0';
            if (i % 2 != 0)
            {
                digit *= 2;
                digit = digit > 9 ? digit - 9 : digit;
            }

            sum += digit;
        }

        var expected = (10 - (sum % 10)) % 10;
        return expected == digits[10] - '0';
    }

    /// <summary>Checks the Luhn digit of a payment card number (13 to 19 digits, not all equal).</summary>
    /// <param name="number">The number.</param>
    /// <returns>True when the number passes the check.</returns>
    public static bool LuhnValid(string number)
    {
        var digits = Digits(number);
        if (digits.Length is < 13 or > 19 || digits.All(c => c == digits[0]))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < digits.Length; i++)
        {
            var digit = digits[digits.Length - 1 - i] - '0';
            if (i % 2 != 0)
            {
                digit *= 2;
                digit = digit > 9 ? digit - 9 : digit;
            }

            sum += digit;
        }

        var remainder = sum % 10;
        return remainder == 0;
    }

    private static int EvenValue(char character) => char.IsAsciiDigit(character) ? character - '0' : character - 'A';

    private static string Digits(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new string([.. value.Where(char.IsAsciiDigit)]);
    }

    private static bool IsAsciiLetter(char character) => char.IsAsciiLetter(character);
}
