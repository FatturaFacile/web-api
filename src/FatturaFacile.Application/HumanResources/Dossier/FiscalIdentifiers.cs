// <copyright file="FiscalIdentifiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Check digit rules of the Swiss AHV number, the Italian tax code and the IBAN.</summary>
public static partial class FiscalIdentifiers
{
    /// <summary>Values of the odd positions of the Italian tax code for the digits.</summary>
    private static readonly int[] OddDigits = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21];

    /// <summary>Values of the odd positions of the Italian tax code for the letters.</summary>
    private static readonly int[] OddLetters = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23];

    [GeneratedRegex("^[A-Z]{6}[0-9LMNPQRSTUV]{2}[ABCDEHLMPRST][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]$", RegexOptions.None, 1000)]
    private static partial Regex TaxCodePattern { get; }

    [GeneratedRegex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$", RegexOptions.None, 1000)]
    private static partial Regex IbanPattern { get; }

    /// <summary>Checks an AHV number (756, 13 digits, EAN check digit).</summary>
    /// <param name="value">The number, with or without separators.</param>
    /// <returns>True when valid.</returns>
    public static bool IsSwissAhv(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var digits = string.Concat(value.Where(char.IsAsciiDigit));
        if (digits.Length != 13 || !digits.StartsWith("756", StringComparison.Ordinal))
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

    /// <summary>Checks the format and the control letter of an Italian tax code.</summary>
    /// <param name="value">The code.</param>
    /// <returns>True when valid.</returns>
    public static bool IsItalianTaxCode(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var code = value.Trim().ToUpperInvariant();
        if (!TaxCodePattern.IsMatch(code))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 15; i++)
        {
            var c = code[i];
            var digit = char.IsAsciiDigit(c);
            var index = digit ? c - '0' : c - 'A';
            if (i % 2 == 0)
            {
                sum += digit ? OddDigits[index] : OddLetters[index];
            }
            else
            {
                sum += index;
            }
        }

        return code[15] == (char)('A' + (sum % 26));
    }

    /// <summary>Checks an IBAN with the modulo 97 rule.</summary>
    /// <param name="value">The IBAN, spaces allowed.</param>
    /// <returns>True when valid.</returns>
    public static bool IsIban(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var iban = Compact(value);
        if (!IbanPattern.IsMatch(iban))
        {
            return false;
        }

        var remainder = 0;
        foreach (var c in iban[4..] + iban[..4])
        {
            remainder = char.IsAsciiDigit(c)
                ? ((remainder * 10) + c - '0') % 97
                : ((remainder * 100) + c - 'A' + 10) % 97;
        }

        return remainder == 1;
    }

    /// <summary>Removes the spaces and upper-cases an identifier.</summary>
    /// <param name="value">The identifier.</param>
    /// <returns>The compact form.</returns>
    public static string Compact(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return string.Concat(value.Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
    }
}
