// <copyright file="SeededDictionaryExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Exports the seeded UI dictionaries of the four languages ("it", "en", "de", "fr") as deterministic flat JSON files
/// ("docs/i18n/{language}.json": "GROUP.KEY" to text, ordinal sorted keys, LF line endings). The dictionary of a language is the
/// <see cref="FrontendTranslationCatalog"/> overlaid with the core and slice seeds of its locale, exactly what the translations
/// endpoint serves on a freshly seeded database. The Angular frontend reads these files in its specs.
/// </summary>
public static class SeededDictionaryExporter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// Gets the locale whose seeds complete the dictionary of a language.
    /// </summary>
    /// <param name="language">The language: "it", "en", "de" or "fr".</param>
    /// <returns>The locale: "it-IT", "en", "de-CH" or "fr-CH".</returns>
    /// <exception cref="ArgumentException">The language is not supported.</exception>
    public static LocaleCode LocaleOf(string language)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(language);
        return language switch
        {
            "it" => LocaleCode.ItalianItaly,
            "en" => LocaleCode.English,
            "de" => LocaleCode.GermanSwitzerland,
            "fr" => LocaleCode.FrenchSwitzerland,
            _ => throw new ArgumentException($"Unsupported frontend dictionary language '{language}'.", nameof(language)),
        };
    }

    /// <summary>
    /// Builds the dictionary of a language.
    /// </summary>
    /// <param name="language">The language: "it", "en", "de" or "fr".</param>
    /// <returns>The entries sorted by key (ordinal).</returns>
    public static SortedDictionary<string, string> Build(string language)
    {
        var locale = LocaleOf(language);
        var dictionary = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, value) in FrontendTranslationCatalog.Entries(locale))
        {
            dictionary[key] = value;
        }

        foreach (var (key, value) in SeedData.ReadCoreTranslations()[locale.Value])
        {
            dictionary[key] = value;
        }

        return dictionary;
    }

    /// <summary>
    /// Serializes a dictionary as the deterministic JSON of the export.
    /// </summary>
    /// <param name="dictionary">The dictionary.</param>
    /// <returns>The JSON text (2 space indentation, LF line endings, final newline).</returns>
    public static string Serialize(IReadOnlyDictionary<string, string> dictionary)
    {
        ArgumentNullException.ThrowIfNull(dictionary);
        var sorted = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, value) in dictionary)
        {
            sorted[key] = value;
        }

        return JsonSerializer.Serialize(sorted, JsonOptions).ReplaceLineEndings("\n") + "\n";
    }

    /// <summary>
    /// Writes the four dictionaries to a directory; a file whose content is already up to date is not touched.
    /// </summary>
    /// <param name="directory">The target directory (created when missing).</param>
    /// <returns>The paths of the files that were written.</returns>
    public static IReadOnlyList<string> Export(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _ = Directory.CreateDirectory(directory);
        var written = new List<string>();
        foreach (var language in FrontendTranslationCatalog.Languages)
        {
            var path = Path.Combine(directory, language + ".json");
            var json = Serialize(Build(language));
            if (File.Exists(path) && string.Equals(File.ReadAllText(path, Encoding.UTF8).ReplaceLineEndings("\n"), json, StringComparison.Ordinal))
            {
                continue;
            }

            File.WriteAllText(path, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            written.Add(path);
        }

        return written;
    }
}
