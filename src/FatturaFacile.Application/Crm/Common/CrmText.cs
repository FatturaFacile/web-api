// <copyright file="CrmText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Crm.Common;

/// <summary>Texts of the CRM: localized labels, lists stored as JSON and search terms.</summary>
public static class CrmText
{
    /// <summary>The locales of the translated labels.</summary>
    private static readonly string[] Locales = ["it-CH", "de-CH", "fr-CH", "en", "it-IT"];

    /// <summary>Picks the label of the request locale from a JSON map of translations.</summary>
    /// <param name="translations">The JSON map by locale.</param>
    /// <param name="fallback">The text used when no translation fits.</param>
    /// <returns>The label.</returns>
    public static string Label(string? translations, string fallback)
    {
        var map = Map(translations);
        if (map is null)
        {
            return fallback;
        }

        var culture = CultureInfo.CurrentUICulture.Name;
        var language = culture.Split('-')[0].ToUpperInvariant();
        var regional = language switch
        {
            "IT" => "it-CH",
            "DE" => "de-CH",
            "FR" => "fr-CH",
            _ => "en",
        };
        string[] candidates = [culture, regional, "en"];
        var found = candidates.Select(candidate => map.GetValueOrDefault(candidate)).FirstOrDefault(value => !string.IsNullOrEmpty(value));
        return found ?? fallback;
    }

    /// <summary>Reads a JSON map of translations.</summary>
    /// <param name="translations">The JSON text.</param>
    /// <returns>The map, or null.</returns>
    public static IReadOnlyDictionary<string, string>? Map(string? translations) =>
        string.IsNullOrEmpty(translations) ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(translations);

    /// <summary>Writes translations as JSON, keeping only the supported locales.</summary>
    /// <param name="translations">The translations.</param>
    /// <returns>The JSON text, or null.</returns>
    public static string? Json(IReadOnlyDictionary<string, string?>? translations)
    {
        if (translations is null)
        {
            return null;
        }

        var kept = translations
            .Where(pair => Locales.Contains(pair.Key, StringComparer.Ordinal) && !string.IsNullOrWhiteSpace(pair.Value))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        return kept.Count == 0 ? null : JsonSerializer.Serialize(kept);
    }

    /// <summary>Writes a list of tags as JSON.</summary>
    /// <param name="values">The tags.</param>
    /// <returns>The JSON text, or null.</returns>
    public static string? Tags(IReadOnlyList<string>? values) => values is null ? null : JsonSerializer.Serialize(values);

    /// <summary>Reads the stored tags.</summary>
    /// <param name="tags">The JSON text.</param>
    /// <returns>The tags, or null.</returns>
    public static IReadOnlyList<string>? ReadTags(string? tags) =>
        string.IsNullOrEmpty(tags) ? null : JsonSerializer.Deserialize<List<string>>(tags);

    /// <summary>Formats an amount with two decimals.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>The value of a deal weighted by its probability, rounded half up to cents.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="probability">The probability in percent.</param>
    /// <returns>The weighted value.</returns>
    public static decimal Weighted(decimal amount, decimal probability) =>
        Math.Round(amount * Math.Clamp(probability, 0m, 100m) / 100m, 2, MidpointRounding.AwayFromZero);
}
