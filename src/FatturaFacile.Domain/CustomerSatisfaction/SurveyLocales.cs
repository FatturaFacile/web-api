// <copyright file="SurveyLocales.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The locales of the survey texts, with a fallback to the language and then to English.
/// </summary>
public static class SurveyLocales
{
    private const string English = "en";

    /// <summary>Gets the supported locales.</summary>
    public static IReadOnlyList<string> Supported { get; } = ["it-CH", "de-CH", "fr-CH", English, "it-IT"];

    /// <summary>The supported locale closest to a code.</summary>
    /// <param name="locale">The code.</param>
    /// <returns>A supported locale.</returns>
    public static string Normalize(string? locale)
    {
        var code = (locale ?? string.Empty).Trim().Replace('_', '-');
        var exact = Supported.FirstOrDefault(s => string.Equals(s, code, StringComparison.OrdinalIgnoreCase));
        return exact ?? Language(code) switch
        {
            "IT" => "it-IT",
            "DE" => "de-CH",
            "FR" => "fr-CH",
            _ => English,
        };
    }

    /// <summary>The locale of the customers of a country.</summary>
    /// <param name="country">The ISO 3166-1 alpha-2 code.</param>
    /// <returns>A supported locale.</returns>
    public static string ForCountry(string? country) => country?.ToUpperInvariant() switch
    {
        "IT" => "it-IT",
        "CH" => "it-CH",
        "DE" or "AT" => "de-CH",
        "FR" => "fr-CH",
        _ => English,
    };

    /// <summary>The text of a locale: exact, then another variant of the language, then English, then the first one.</summary>
    /// <typeparam name="T">The text type.</typeparam>
    /// <param name="texts">The texts by locale.</param>
    /// <param name="locale">The wanted locale.</param>
    /// <returns>The text, or null when there is none.</returns>
    public static T? Pick<T>(IReadOnlyDictionary<string, T>? texts, string locale)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(locale);
        if (texts is null || texts.Count == 0)
        {
            return null;
        }

        if (texts.TryGetValue(locale, out var exact))
        {
            return exact;
        }

        var language = Language(locale);
        var sameLanguage = texts.Where(t => string.Equals(Language(t.Key), language, StringComparison.Ordinal)).Select(t => t.Value).FirstOrDefault();
        return sameLanguage ?? (texts.TryGetValue(English, out var english) ? english : texts.Values.First());
    }

    private static string Language(string locale) => (locale.Length < 2 ? locale : locale[..2]).ToUpperInvariant();
}
