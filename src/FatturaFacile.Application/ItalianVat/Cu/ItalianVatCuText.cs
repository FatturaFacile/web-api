// <copyright file="ItalianVatCuText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Transliterates text to the character set of the CU supply. A fixed table is used so that the result does not depend
/// on the globalization settings of the host.
/// </summary>
public static class ItalianVatCuText
{
    private const string Allowed = " .,&@_+/-";

    private const string Accented = "ÀÁÂÃÄÅĀĂĄÇĆĈĊČĎĐÈÉÊËĒĔĖĘĚĜĞĠĢĤĦÌÍÎÏĨĪĬĮİĴĶĹĻĽĿŁÑŃŅŇÒÓÔÕÖØŌŎŐŔŖŘŚŜŞŠȘŢŤŦȚÙÚÛÜŨŪŬŮŰŲŴÝŸŶŹŻŽ";

    private const string Plain = "AAAAAAAAACCCCCDDEEEEEEEEEGGGGHHIIIIIIIIIJKLLLLLNNNNOOOOOOOOORRRSSSSSTTTTUUUUUUUUUUWYYYZZZ";

    /// <summary>Gets the upper case text limited to the supply characters, with single spaces.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The sanitized text.</returns>
    public static string Sanitize(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var builder = new StringBuilder(text.Length);
        foreach (var character in text.ToUpperInvariant())
        {
            foreach (var c in Transliterate(character))
            {
                var keep = char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c) || Allowed.Contains(c, StringComparison.Ordinal);
                var next = keep ? c : ' ';
                if (next != ' ' || (builder.Length > 0 && builder[^1] != ' '))
                {
                    _ = builder.Append(next);
                }
            }
        }

        return builder.ToString().TrimEnd();
    }

    private static string Transliterate(char character)
    {
        if (char.IsAscii(character))
        {
            return character.ToString();
        }

        var index = Accented.IndexOf(character, StringComparison.Ordinal);
        return index >= 0 ? Plain[index].ToString() : Expand(character);
    }

    private static string Expand(char character) => character switch
    {
        'Æ' => "AE",
        'Œ' => "OE",
        'ß' or 'ẞ' => "SS",
        'Þ' => "TH",
        _ => string.Empty,
    };
}
