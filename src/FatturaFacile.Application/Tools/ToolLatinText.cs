// <copyright file="ToolLatinText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Tools;

/// <summary>
/// Rewrites a text with the Latin-1 characters the plain PDF writers can print, so that what is printed is what a QR code
/// holds. Letters such as "č" or "ł" lose their mark; a text with another script cannot be rewritten.
/// </summary>
public static class ToolLatinText
{
    private static readonly Dictionary<char, string> Replacements = new()
    {
        ['\u0110'] = "D",
        ['\u0111'] = "d",
        ['\u0126'] = "H",
        ['\u0127'] = "h",
        ['\u0131'] = "i",
        ['\u0132'] = "IJ",
        ['\u0133'] = "ij",
        ['\u0138'] = "k",
        ['\u013F'] = "L",
        ['\u0140'] = "l",
        ['\u0141'] = "L",
        ['\u0142'] = "l",
        ['\u0149'] = "'n",
        ['\u014A'] = "N",
        ['\u014B'] = "n",
        ['\u0152'] = "OE",
        ['\u0153'] = "oe",
        ['\u0166'] = "T",
        ['\u0167'] = "t",
        ['\u017F'] = "s",
        ['\u20AC'] = "EUR",
    };

    /// <summary>Rewrites a text on one line, with single spaces.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The printable text, or <see langword="null"/> when a character cannot be represented.</returns>
    public static string? Transliterate(string? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        // Emoji and other characters beyond the basic plane have no printable form.
        if (value.Any(char.IsSurrogate))
        {
            return null;
        }

        var text = new StringBuilder(value.Length);
        foreach (var character in ToolPdfText.Clean(value.Normalize(NormalizationForm.FormC)))
        {
            if (IsPrintable(character))
            {
                _ = text.Append(character);
                continue;
            }

            var replacement = Replacements.TryGetValue(character, out var known) ? known : WithoutMarks(character);
            if (replacement is null)
            {
                return null;
            }

            _ = text.Append(replacement);
        }

        return string.Join(' ', text.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    private static bool IsPrintable(char character) => character is (>= ' ' and <= '~') or (>= '\u00A1' and <= '\u00FF');

    private static string? WithoutMarks(char character)
    {
        var letters = string.Concat(character.ToString()
            .Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
        return letters.Length > 0 && letters.All(IsPrintable) ? letters : null;
    }
}
