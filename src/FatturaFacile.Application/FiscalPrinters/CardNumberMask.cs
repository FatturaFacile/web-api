// <copyright file="CardNumberMask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Keeps only the last four digits of a card number.</summary>
public static class CardNumberMask
{
    /// <summary>Masks a card number.</summary>
    /// <param name="pan">Whatever the terminal sends.</param>
    /// <returns>The masked number, or null without digits.</returns>
    public static string? Of(string? pan)
    {
        var digits = string.Concat((pan ?? string.Empty).Where(char.IsAsciiDigit));
        if (digits.Length == 0)
        {
            return null;
        }

        var last = digits.Length <= 4 ? digits : digits[^4..];
        return new string('*', Math.Min(digits.Length - last.Length, 15)) + last;
    }
}
