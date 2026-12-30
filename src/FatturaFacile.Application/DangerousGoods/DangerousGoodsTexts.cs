// <copyright file="DangerousGoodsTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The translated "ADR." texts, with their {placeholders} filled.</summary>
/// <param name="translator">The translator.</param>
public sealed class DangerousGoodsTexts(ITranslator translator)
{
    /// <summary>Picks the document language: the requested one, else the one of the company's country, else Italian.</summary>
    /// <param name="requested">The requested language.</param>
    /// <param name="country">The country of the company.</param>
    /// <returns>The language.</returns>
    public static string Language(string? requested, string? country)
    {
        var wanted = requested?.ToLowerInvariant();
        return wanted is not null && AdrValues.Languages.Contains(wanted, StringComparer.Ordinal) ? wanted : LanguageOf(country);
    }

    private static string LanguageOf(string? country)
    {
        var current = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var fallback = AdrValues.Languages.Contains(current, StringComparer.Ordinal) ? current : "it";
        return country?.ToUpperInvariant() switch
        {
            "IT" => "it",
            "DE" or "AT" or "CH" => "de",
            "FR" => "fr",
            _ => fallback,
        };
    }

    /// <summary>Translates a key into a language.</summary>
    /// <param name="language">The language.</param>
    /// <param name="key">The qualified key.</param>
    /// <param name="values">The placeholder values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text, or the key when it is not seeded.</returns>
    public async Task<string> TextAsync(string language, string key, IReadOnlyDictionary<string, object?>? values, CancellationToken cancellationToken)
    {
        var locale = language switch
        {
            "de" => LocaleCode.GermanSwitzerland,
            "fr" => LocaleCode.FrenchSwitzerland,
            "en" => LocaleCode.English,
            _ => LocaleCode.ItalianSwitzerland,
        };
        var text = await translator.TranslateAsync(key, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? key;
        foreach (var (name, value) in values ?? new Dictionary<string, object?>(StringComparer.Ordinal))
        {
            text = text.Replace("{" + name + "}", Convert.ToString(value, CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        return text;
    }
}
