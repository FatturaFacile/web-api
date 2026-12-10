// <copyright file="CpqLocales.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The languages of the CPQ documents (Laravel "Translation::SUPPORTED_LOCALES"): the customer reads a quote in one of the
/// two-letter languages, which are mapped to the supported locales of the translations.
/// </summary>
public static class CpqLocales
{
    /// <summary>
    /// The language of a link created without a valid one.
    /// </summary>
    public const string Default = "it";

    /// <summary>
    /// Gets the two-letter languages a signature link or a preview may use.
    /// </summary>
    public static IReadOnlyList<string> Supported { get; } = ["it", "de", "fr", "en"];

    /// <summary>
    /// Tells whether a language is supported.
    /// </summary>
    /// <param name="locale">The two-letter language.</param>
    /// <returns>True when supported.</returns>
    public static bool IsSupported(string? locale) => locale is not null && Supported.Contains(locale, StringComparer.Ordinal);

    /// <summary>
    /// Maps a two-letter language to the locale of the translations; an unknown language gives the default one.
    /// </summary>
    /// <param name="locale">The two-letter language.</param>
    /// <returns>The locale code.</returns>
    public static LocaleCode ToLocaleCode(string? locale) => locale switch
    {
        "de" => LocaleCode.GermanSwitzerland,
        "fr" => LocaleCode.FrenchSwitzerland,
        "en" => LocaleCode.English,
        _ => LocaleCode.ItalianSwitzerland,
    };
}
