// <copyright file="ItalianTaxCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// The check characters of the Italian Partita IVA and Codice Fiscale.
/// </summary>
public static class ItalianTaxCodes
{
    private const int VatLength = 11;
    private const int PersonLength = 16;
    private const int Letters = 26;
    private const int Decimals = 10;

    /// <summary>The value of a character in an odd position, indexed by digit value or letter position.</summary>
    private static readonly int[] OddValues = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23];

    /// <summary>
    /// Checks a Partita IVA of eleven digits.
    /// </summary>
    /// <param name="value">The value; characters other than digits are ignored.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValidVatNumber(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var digits = value.Where(char.IsAsciiDigit).Select(c => c - '0').ToArray();
        if (digits.Length != VatLength || digits.All(d => d == 0))
        {
            return false;
        }

        var sum = 0;
        for (var index = 0; index < VatLength - 1; index++)
        {
            var doubled = index % 2 != 0 ? digits[index] * 2 : digits[index];
            sum += doubled >= Decimals ? doubled - 9 : doubled;
        }

        return (Decimals - (sum % Decimals)) % Decimals == digits[VatLength - 1];
    }

    /// <summary>
    /// Checks a Codice Fiscale: sixteen characters for a person, or the Partita IVA of a legal entity.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValidFiscalCode(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var clean = value.Trim().ToUpperInvariant();
        if (clean.Length == VatLength && clean.All(char.IsAsciiDigit))
        {
            return IsValidVatNumber(clean);
        }

        if (clean.Length != PersonLength || !clean.All(c => char.IsAsciiDigit(c) || char.IsAsciiLetterUpper(c)))
        {
            return false;
        }

        var sum = 0;
        for (var index = 0; index < PersonLength - 1; index++)
        {
            var position = char.IsAsciiDigit(clean[index]) ? clean[index] - '0' : clean[index] - 'A';
            sum += index % 2 == 0 ? OddValues[position] : position;
        }

        return clean[PersonLength - 1] == (char)('A' + (sum % Letters));
    }
}
