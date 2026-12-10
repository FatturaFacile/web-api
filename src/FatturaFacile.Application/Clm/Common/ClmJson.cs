// <copyright file="ClmJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Reads and writes the JSON columns of the CLM tables (translations, snapshots, diffs, metadata) and picks the text of a
/// locale.
/// </summary>
public static class ClmJson
{
    private static readonly string[] Locales = ["it", "en", "de", "fr"];

    /// <summary>Gets the locales a clause template is translated into.</summary>
    public static IReadOnlyList<string> TranslationLocales => Locales;

    /// <summary>Gets the language of the current request ("it", "en", "de" or "fr").</summary>
    public static string CurrentLocale => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();

    /// <summary>Writes a value as JSON.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The JSON text.</returns>
    public static string Serialize(object? value) => JsonSerializer.Serialize(value);

    /// <summary>Reads a JSON column as an element.</summary>
    /// <param name="json">The JSON text, or null.</param>
    /// <returns>The element, or null when the column is empty or not valid JSON.</returns>
    public static JsonElement? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Reads a translations column.</summary>
    /// <param name="json">The JSON object, or null.</param>
    /// <returns>The texts per locale, or null when the column is empty or not an object of texts.</returns>
    public static IReadOnlyDictionary<string, string>? ParseMap(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Writes the translations of a form: only the supported locales with a text are kept.</summary>
    /// <param name="map">The texts per locale, or null.</param>
    /// <returns>The JSON object, or null when no text is left.</returns>
    public static string? SerializeMap(IReadOnlyDictionary<string, string?>? map)
    {
        if (map is null)
        {
            return null;
        }

        var kept = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var locale in Locales)
        {
            if (map.TryGetValue(locale, out var text) && !string.IsNullOrEmpty(text))
            {
                kept[locale] = text;
            }
        }

        return kept.Count == 0 ? null : JsonSerializer.Serialize(kept);
    }

    /// <summary>Picks the text of a locale: the locale itself, then English, then the default text.</summary>
    /// <param name="translations">The texts per locale, or null.</param>
    /// <param name="fallback">The default text.</param>
    /// <param name="locale">The locale.</param>
    /// <returns>The text.</returns>
    public static string Localize(IReadOnlyDictionary<string, string>? translations, string fallback, string locale)
    {
        if (translations is not null)
        {
            if (translations.TryGetValue(locale, out var text))
            {
                return text;
            }

            if (translations.TryGetValue("en", out var english))
            {
                return english;
            }
        }

        return fallback;
    }
}
