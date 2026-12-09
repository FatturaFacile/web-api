// <copyright file="SwissQrText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Normalizes free text for a QR-bill: typographic characters are replaced, characters outside the SIX character set are
/// transliterated or dropped, white space is collapsed and the value is cut to the field length.
/// </summary>
public static class SwissQrText
{
    private static readonly (int First, int Last)[] Supported = [(0x20, 0x7E), (0xA0, 0x017F), (0x0218, 0x021B), (0x20AC, 0x20AC)];

    /// <summary>
    /// Cleans a value.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <param name="maxLength">The length of the field.</param>
    /// <returns>The text that fits the field.</returns>
    public static string Clean(string? value, int maxLength)
    {
        var text = new StringBuilder();
        var rest = (value ?? string.Empty).AsSpan();
        while (!rest.IsEmpty)
        {
            _ = Rune.DecodeFromUtf16(rest, out var rune, out var consumed);
            _ = text.Append(Replacement(rune));
            rest = rest[consumed..];
        }

        var collapsed = string.Join(' ', text.ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return collapsed.Length > maxLength ? collapsed[..maxLength].TrimEnd() : collapsed;
    }

    private static string Replacement(Rune rune) => rune.Value switch
    {
        0x2013 or 0x2014 => "-",
        0x2018 or 0x2019 => "'",
        0x201C or 0x201D => "\"",
        0x2026 => "...",
        0x00A0 => " ",
        _ when Rune.IsWhiteSpace(rune) => " ",
        _ when IsSupported(rune.Value) => rune.ToString(),
        _ => Transliterate(rune),
    };

    private static bool IsSupported(int code) => Array.Exists(Supported, range => code >= range.First && code <= range.Last);

    private static string Transliterate(Rune rune) =>
        string.Concat(rune.ToString().Normalize(NormalizationForm.FormKD)
            .Where(c => c is >= ' ' and <= '~' && CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
}
