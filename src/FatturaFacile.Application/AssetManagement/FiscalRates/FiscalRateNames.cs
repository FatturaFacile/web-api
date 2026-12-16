// <copyright file="FiscalRateNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.FiscalRates;

/// <summary>Picks the name of a fiscal rate category in a locale (Laravel "FiscalDepreciationRate::localizedCategoryName").</summary>
public static class FiscalRateNames
{
    /// <summary>Gets the category name in a locale, falling back along the language, then English, then the stored name.</summary>
    /// <param name="rate">The rate.</param>
    /// <param name="locale">The locale (it-CH, de-CH, fr-CH, en, it-IT, or a language).</param>
    /// <returns>The name.</returns>
    public static string Localized(FiscalDepreciationRate rate, string locale)
    {
        ArgumentNullException.ThrowIfNull(rate);
        ArgumentNullException.ThrowIfNull(locale);
        var translations = AssetFormat.Json(rate.TranslationsJson);
        if (translations is not { ValueKind: JsonValueKind.Object } map)
        {
            return rate.CategoryName;
        }

        var language = locale.Split('-')[0];
        string[] order = language switch
        {
            "it" => ["it-IT", "it-CH", "it", "en"],
            "de" => ["de-CH", "de", "en"],
            "fr" => ["fr-CH", "fr", "en"],
            _ => ["en"],
        };

        foreach (var candidate in new[] { locale }.Concat(order))
        {
            if (map.TryGetProperty(candidate, out var value) && value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text)
            {
                return text;
            }
        }

        return rate.CategoryName;
    }
}
