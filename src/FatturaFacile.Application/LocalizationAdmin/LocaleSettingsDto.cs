// <copyright file="LocaleSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The localization settings of a company.</summary>
/// <param name="ActiveLocales">The active locales.</param>
/// <param name="DefaultLocale">The default locale.</param>
/// <param name="NumberFormat">The number override.</param>
/// <param name="DateFormat">The date override.</param>
/// <param name="AvailableLocales">The locales that can be picked.</param>
public sealed record LocaleSettingsDto(
    IReadOnlyList<string> ActiveLocales,
    string DefaultLocale,
    NumberFormatSettings? NumberFormat,
    string? DateFormat,
    IReadOnlyList<LocaleOptionDto> AvailableLocales)
{
    private static readonly IReadOnlyList<LocaleOptionDto> Options =
    [
        new("it-CH", "it", "CH", "CHF", "it_IT"),
        new("de-CH", "de", "CH", "CHF", "de_DE"),
        new("fr-CH", "fr", "CH", "CHF", "fr_FR"),
        new("it-IT", "it", "IT", "EUR", "it_IT"),
        new("en", "en", Region: null, "EUR", "en_US"),
    ];

    /// <summary>Presents the settings.</summary>
    /// <param name="settings">The settings.</param>
    /// <returns>The view.</returns>
    public static LocaleSettingsDto From(LocaleSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new(settings.ActiveLocales, settings.DefaultLocale, settings.NumberFormat, settings.DateFormat, Options);
    }
}
