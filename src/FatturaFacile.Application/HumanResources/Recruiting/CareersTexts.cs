// <copyright file="CareersTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Reads the texts a company writes by locale (a JSON object of locale to text).</summary>
public static class CareersTexts
{
    /// <summary>Reads the texts that are filled in.</summary>
    /// <param name="json">The JSON object.</param>
    /// <returns>The texts by locale.</returns>
    public static IReadOnlyDictionary<string, string> Read(string? json)
    {
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json))
        {
            return texts;
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
            foreach (var (locale, value) in parsed?.AsEnumerable() ?? [])
            {
                if (value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text)
                {
                    texts[locale] = text;
                }
            }
        }
        catch (JsonException)
        {
            texts.Clear();
        }

        return texts;
    }

    /// <summary>Picks the text in a locale, else in English, else the first one written.</summary>
    /// <param name="json">The JSON object.</param>
    /// <param name="locale">The locale, or <see langword="null"/>.</param>
    /// <returns>The text, empty when none is written.</returns>
    public static string Localized(string? json, string? locale)
    {
        var texts = Read(json);
        var chosen = locale is not null && texts.TryGetValue(locale, out var asked) ? asked : null;
        chosen ??= texts.TryGetValue(RecruitingLocales.English, out var english) ? english : texts.Values.FirstOrDefault();
        return chosen ?? string.Empty;
    }
}
