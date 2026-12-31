// <copyright file="BulkChecksums.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Checksum validation of identifiers.</summary>
public static partial class BulkChecksums
{
    private const string FiscalControlLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private static readonly int[] FiscalOdd = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23];

    [GeneratedRegex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{10,30}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IbanShape { get; }

    [GeneratedRegex("^[A-Z]{6}[A-Z0-9]{2}[A-Z][A-Z0-9]{2}[A-Z][A-Z0-9]{3}[A-Z]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FiscalShape { get; }

    /// <summary>Checks an IBAN (ISO 7064 mod 97).</summary>
    /// <param name="value">The text.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool Iban(string value)
    {
        var iban = Compact(value);
        if (!IbanShape.IsMatch(iban))
        {
            return false;
        }

        var remainder = 0;
        foreach (var character in iban[4..] + iban[..4])
        {
            var digit = char.IsAsciiDigit(character) ? character - '0' : character - 'A' + 10;
            remainder = ((remainder * (digit > 9 ? 100 : 10)) + digit) % 97;
        }

        return remainder == 1;
    }

    /// <summary>Checks an eleven digit Italian VAT number.</summary>
    /// <param name="digits">The digits.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool ItalianVat(string digits)
    {
        ArgumentNullException.ThrowIfNull(digits);
        if (digits.Length != 11 || !digits.All(char.IsAsciiDigit))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 11; i++)
        {
            var digit = digits[i] - '0';
            if ((i & 1) == 1)
            {
                digit *= 2;
                digit = digit > 9 ? digit - 9 : digit;
            }

            sum += digit;
        }

        return sum % 10 == 0;
    }

    /// <summary>Checks the nine digits of a Swiss UID (mod 11).</summary>
    /// <param name="digits">The digits.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool SwissUid(string digits)
    {
        ArgumentNullException.ThrowIfNull(digits);
        if (digits.Length != 9 || !digits.All(char.IsAsciiDigit))
        {
            return false;
        }

        int[] weights = [5, 4, 3, 2, 7, 6, 5, 4];
        var check = 11 - (weights.Select((weight, i) => weight * (digits[i] - '0')).Sum() % 11);
        check = check == 11 ? 0 : check;
        return check < 10 && check == digits[8] - '0';
    }

    /// <summary>Checks an Italian personal fiscal code.</summary>
    /// <param name="value">The text.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool ItalianFiscalCode(string value)
    {
        var code = Compact(value);
        if (!FiscalShape.IsMatch(code))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 15; i++)
        {
            var index = char.IsAsciiDigit(code[i]) ? code[i] - '0' : code[i] - 'A';
            sum += i % 2 == 0 ? FiscalOdd[index] : index;
        }

        return FiscalControlLetters[sum % 26] == code[15];
    }

    /// <summary>Removes separators and upper-cases.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The compact text.</returns>
    public static string Compact(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new string([.. value.Where(c => !char.IsWhiteSpace(c) && c is not ('.' or '-'))]).ToUpper(CultureInfo.InvariantCulture);
    }
}
