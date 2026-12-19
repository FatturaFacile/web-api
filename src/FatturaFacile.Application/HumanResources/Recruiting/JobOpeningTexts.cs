// <copyright file="JobOpeningTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Reads and writes the languages and the texts of a job opening, which are stored as JSON.</summary>
public static class JobOpeningTexts
{
    private static readonly JsonSerializerOptions WriteOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Reads the languages an opening is published in, leaving out any that is not a known locale.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The locales, in the order they were stored.</returns>
    public static IReadOnlyList<string> Languages(string? json)
    {
        var languages = new List<string>();
        foreach (var element in ParseArray(json))
        {
            if (element.ValueKind == JsonValueKind.String && element.GetString() is { } locale && RecruitingLocales.All.Contains(locale, StringComparer.Ordinal) && !languages.Contains(locale, StringComparer.Ordinal))
            {
                languages.Add(locale);
            }
        }

        return languages;
    }

    /// <summary>Writes the languages of an opening.</summary>
    /// <param name="languages">The locales.</param>
    /// <returns>The JSON array, without duplicates.</returns>
    public static string WriteLanguages(IEnumerable<string> languages)
    {
        ArgumentNullException.ThrowIfNull(languages);
        return JsonSerializer.Serialize(languages.Distinct(StringComparer.Ordinal).ToList());
    }

    /// <summary>Reads the texts of an opening by locale.</summary>
    /// <param name="json">The JSON object.</param>
    /// <returns>The texts by locale; a value that is not an object is left out.</returns>
    public static IReadOnlyDictionary<string, JobOpeningTranslation> Translations(string? json)
    {
        var translations = new Dictionary<string, JobOpeningTranslation>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json))
        {
            return translations;
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
            foreach (var (locale, value) in parsed?.Where(x => x.Value.ValueKind == JsonValueKind.Object) ?? [])
            {
                translations[locale] = ReadTranslation(value);
            }
        }
        catch (JsonException)
        {
            translations.Clear();
        }

        return translations;
    }

    /// <summary>Writes the texts of an opening.</summary>
    /// <param name="translations">The texts by locale.</param>
    /// <returns>The JSON object.</returns>
    public static string WriteTranslations(IReadOnlyDictionary<string, JobOpeningTranslation> translations)
    {
        ArgumentNullException.ThrowIfNull(translations);
        return JsonSerializer.Serialize(translations, WriteOptions);
    }

    /// <summary>Reads the texts a client sent, keeping the known locales only and trimming the titles.</summary>
    /// <param name="element">The JSON object sent.</param>
    /// <returns>The texts by locale.</returns>
    public static IReadOnlyDictionary<string, JobOpeningTranslation> ParseSent(JsonElement element)
    {
        var translations = new Dictionary<string, JobOpeningTranslation>(StringComparer.Ordinal);
        if (element.ValueKind != JsonValueKind.Object)
        {
            return translations;
        }

        var sent = element.Deserialize<Dictionary<string, JsonElement>>();
        foreach (var (locale, value) in sent?.Where(x => x.Value.ValueKind == JsonValueKind.Object && RecruitingLocales.All.Contains(x.Key, StringComparer.Ordinal)) ?? [])
        {
            var read = ReadTranslation(value);
            translations[locale] = read with { Title = read.Title?.Trim() };
        }

        return translations;
    }

    /// <summary>Tells whether a language of an opening has a title and a description.</summary>
    /// <param name="translations">The texts by locale.</param>
    /// <param name="locale">The locale.</param>
    /// <param name="field">The field: title or description.</param>
    /// <returns><see langword="true"/> when the text is written.</returns>
    public static bool IsWritten(IReadOnlyDictionary<string, JobOpeningTranslation> translations, string locale, string field)
    {
        ArgumentNullException.ThrowIfNull(translations);
        if (!translations.TryGetValue(locale, out var translation))
        {
            return false;
        }

        var text = string.Equals(field, "title", StringComparison.Ordinal) ? translation.Title : translation.Description;
        return !string.IsNullOrWhiteSpace(text);
    }

    /// <summary>Chooses the texts to show: the language asked for, then English, then the first language published.</summary>
    /// <param name="opening">The opening.</param>
    /// <param name="requestedLocale">The language asked for, or <see langword="null"/>.</param>
    /// <returns>The locale chosen and its texts.</returns>
    public static (string Locale, JobOpeningTranslation Texts) Localized(JobOpening opening, string? requestedLocale)
    {
        ArgumentNullException.ThrowIfNull(opening);
        var translations = Translations(opening.Translations);
        var published = Languages(opening.PublishedLanguages);
        List<string> eligible = [.. published.Count > 0 ? published : translations.Keys];
        var candidates = new List<string>();
        if (!string.IsNullOrEmpty(requestedLocale))
        {
            candidates.Add(requestedLocale);
        }

        candidates.Add(RecruitingLocales.English);
        candidates.AddRange(eligible);
        foreach (var locale in candidates.Distinct(StringComparer.Ordinal))
        {
            if (eligible.Contains(locale, StringComparer.Ordinal) && translations.TryGetValue(locale, out var texts) && !string.IsNullOrWhiteSpace(texts.Title))
            {
                return (locale, texts);
            }
        }

        return (requestedLocale ?? RecruitingLocales.English, new JobOpeningTranslation { Title = opening.Reference, Description = string.Empty });
    }

    /// <summary>Gets the seats of an opening that are not filled yet.</summary>
    /// <param name="opening">The opening.</param>
    /// <returns>The unfilled seats.</returns>
    public static int Remaining(JobOpening opening)
    {
        ArgumentNullException.ThrowIfNull(opening);
        return Math.Max(0, opening.OpeningsCount - opening.HiresCount);
    }

    /// <summary>Formats a number the way the feeds write it.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The number with two decimals.</returns>
    public static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static JobOpeningTranslation ReadTranslation(JsonElement value) => new()
    {
        Title = ReadText(value, "title"),
        Description = ReadText(value, "description"),
        Requirements = ReadText(value, "requirements"),
        Benefits = ReadText(value, "benefits"),
    };

    private static string? ReadText(JsonElement value, string name) =>
        value.TryGetProperty(name, out var property) && property.ValueKind == JsonValueKind.String ? property.GetString() : null;

    private static List<JsonElement> ParseArray(string? json)
    {
        try
        {
            return string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<JsonElement>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
