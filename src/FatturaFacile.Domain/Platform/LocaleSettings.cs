// <copyright file="LocaleSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The languages a company works in and its optional number and date conventions.</summary>
/// <param name="ActiveLocales">The active locale codes.</param>
/// <param name="DefaultLocale">The default locale, one of the active ones.</param>
/// <param name="NumberFormat">The number override.</param>
/// <param name="DateFormat">The date pattern override.</param>
public sealed record LocaleSettings(IReadOnlyList<string> ActiveLocales, string DefaultLocale, NumberFormatSettings? NumberFormat, string? DateFormat)
{
    /// <summary>Gets the settings of a company that never chose: by country.</summary>
    /// <param name="country">The ISO country.</param>
    /// <returns>The defaults.</returns>
    public static LocaleSettings DefaultFor(string? country) => country?.ToUpperInvariant() switch
    {
        "CH" => new(["it-CH", "de-CH", "fr-CH", "en"], "it-CH", NumberFormat: null, DateFormat: null),
        "IT" => new(["it-IT", "en"], "it-IT", NumberFormat: null, DateFormat: null),
        _ => new(["en", "it-IT"], "en", NumberFormat: null, DateFormat: null),
    };
}
