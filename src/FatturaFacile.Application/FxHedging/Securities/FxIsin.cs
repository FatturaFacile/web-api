// <copyright file="FxIsin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The ISIN format (ISO 6166): two letters, nine alphanumeric characters and a check digit (Luhn over the letters expanded to numbers).</summary>
public static class FxIsin
{
    private const int Length = 12;
    private const int LetterOffset = 55;

    /// <summary>Normalises an ISIN: trimmed and in capitals.</summary>
    /// <param name="isin">The text.</param>
    /// <returns>The normalised ISIN.</returns>
    public static string Normalise(string? isin) => (isin ?? string.Empty).Trim().ToUpperInvariant();

    /// <summary>Tells whether an ISIN is well formed and its check digit is right.</summary>
    /// <param name="isin">The ISIN.</param>
    /// <returns><see langword="true"/> for a valid ISIN.</returns>
    public static bool IsValid(string? isin)
    {
        var code = Normalise(isin);
        if (code.Length != Length || !char.IsAsciiLetterUpper(code[0]) || !char.IsAsciiLetterUpper(code[1]) || !char.IsAsciiDigit(code[^1]))
        {
            return false;
        }

        if (!code.All(c => char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c)))
        {
            return false;
        }

        var digits = string.Concat(code.Select(c => char.IsAsciiLetterUpper(c) ? (c - LetterOffset).ToString(System.Globalization.CultureInfo.InvariantCulture) : c.ToString()));
        var sum = 0;
        var doubled = false;
        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var value = digits[i] - '0';
            if (doubled)
            {
                value *= 2;
                value = value > 9 ? value - 9 : value;
            }

            sum += value;
            doubled = !doubled;
        }

        return sum % 10 == 0;
    }
}
