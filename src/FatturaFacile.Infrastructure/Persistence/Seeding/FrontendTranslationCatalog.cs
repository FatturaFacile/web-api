// <copyright file="FrontendTranslationCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The frontend (Angular SPA) translation dictionaries in the four UI languages: "it", "en", "de" and "fr". The data lives in the
/// embedded files "Persistence/Seeding/Data/frontend/{language}.json" (flat "GROUP.KEY" to text maps, identical key sets across the
/// languages); the regional variants are derived from their language (Swiss German has no sharp s). The catalog is the lowest layer of
/// the bundles served by the translations endpoint: rows of the "translations" table (administrator edits, tenant overrides) win.
/// </summary>
public static class FrontendTranslationCatalog
{
    /// <summary>
    /// The prefix of the resources of the per-language dictionaries.
    /// </summary>
    public const string ResourcePrefix = "FatturaFacile.Infrastructure.Seeding.frontend.";

    private static readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> LanguageCache = new(StringComparer.Ordinal);
    private static readonly ConcurrentDictionary<string, ILookup<string, KeyValuePair<string, string>>> Groups = new(StringComparer.Ordinal);

    /// <summary>
    /// Gets the languages of the frontend dictionaries.
    /// </summary>
    public static IReadOnlyList<string> Languages { get; } = ["it", "en", "de", "fr"];

    /// <summary>
    /// Reads the dictionary of a language as written in the seed file.
    /// </summary>
    /// <param name="language">The language: "it", "en", "de" or "fr".</param>
    /// <returns>The "GROUP.KEY" to text map.</returns>
    /// <exception cref="ArgumentException">The language is not one of <see cref="Languages"/>.</exception>
    public static IReadOnlyDictionary<string, string> ReadLanguage(string language)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(language);
        return Languages.Contains(language, StringComparer.Ordinal)
            ? LanguageCache.GetOrAdd(language, static name => SeedData.Read<Dictionary<string, string>>(ResourcePrefix + name + ".json").AsReadOnly())
            : throw new ArgumentException($"Unsupported frontend dictionary language '{language}'.", nameof(language));
    }

    /// <summary>
    /// Derives the dictionary of a regional variant from the dictionary of its language: Swiss German is written with "ss" and "SS".
    /// </summary>
    /// <param name="locale">The locale.</param>
    /// <param name="text">The text in the language of the locale.</param>
    /// <returns>The text of the locale.</returns>
    public static string Derive(LocaleCode locale, string text)
    {
        ArgumentNullException.ThrowIfNull(locale);
        ArgumentNullException.ThrowIfNull(text);
        return string.Equals(locale.Value, LocaleCode.GermanSwitzerland.Value, StringComparison.Ordinal)
            ? text.Replace("ß", "ss", StringComparison.Ordinal).Replace("ẞ", "SS", StringComparison.Ordinal)
            : text;
    }

    /// <summary>
    /// Gets the catalog entries of a locale, optionally limited to a group.
    /// </summary>
    /// <param name="locale">The locale.</param>
    /// <param name="group">The group (the part of the key before the first dot), or null for every entry.</param>
    /// <returns>The entries as "GROUP.KEY" and text, with the regional spelling of the locale.</returns>
    public static IEnumerable<KeyValuePair<string, string>> Entries(LocaleCode locale, string? group = null)
    {
        ArgumentNullException.ThrowIfNull(locale);
        var lookup = Groups.GetOrAdd(locale.Value, static (_, l) => BuildLookup(l), locale);
        return group is null ? lookup.SelectMany(g => g) : lookup[group];
    }

    private static ILookup<string, KeyValuePair<string, string>> BuildLookup(LocaleCode locale) =>
        ReadLanguage(locale.Language)
            .Select(pair => new KeyValuePair<string, string>(pair.Key, Derive(locale, pair.Value)))
            .ToLookup(pair => TranslationSeeder.Split(pair.Key).Group, StringComparer.Ordinal);
}
