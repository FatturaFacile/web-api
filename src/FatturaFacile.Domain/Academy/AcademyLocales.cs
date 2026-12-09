// <copyright file="AcademyLocales.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// The languages and regions of the Academy content (Laravel "AcademyLocale"). The fallback chain of a locale ends in
/// English; the two Italian variants fall back to each other first.
/// </summary>
public static class AcademyLocales
{
    /// <summary>Italian (Switzerland).</summary>
    public const string ItalianSwitzerland = "it-CH";

    /// <summary>German (Switzerland).</summary>
    public const string GermanSwitzerland = "de-CH";

    /// <summary>French (Switzerland).</summary>
    public const string FrenchSwitzerland = "fr-CH";

    /// <summary>English.</summary>
    public const string English = "en";

    /// <summary>Italian (Italy).</summary>
    public const string ItalianItaly = "it-IT";

    /// <summary>Gets the content locales.</summary>
    public static IReadOnlyList<string> All { get; } = [ItalianSwitzerland, GermanSwitzerland, FrenchSwitzerland, English, ItalianItaly];

    /// <summary>Gets the values a request may send: the content locales and the bare application languages.</summary>
    public static IReadOnlyList<string> Accepted { get; } = [.. All, "it", "de", "fr"];

    /// <summary>
    /// Resolves a content locale from a full tag or a bare language; anything unknown is English.
    /// </summary>
    /// <param name="value">The tag or language, or <see langword="null"/>.</param>
    /// <returns>The content locale.</returns>
    public static string FromInput(string? value)
    {
        var text = value?.Trim() ?? string.Empty;
        if (All.Contains(text, StringComparer.Ordinal))
        {
            return text;
        }

        var language = text.Length >= 2 ? text[..2] : text;
        return language.ToUpperInvariant() switch
        {
            "IT" => ItalianSwitzerland,
            "DE" => GermanSwitzerland,
            "FR" => FrenchSwitzerland,
            _ => English,
        };
    }

    /// <summary>
    /// Gets the locale itself followed by each fallback, ending in English.
    /// </summary>
    /// <param name="locale">A content locale.</param>
    /// <returns>The chain.</returns>
    public static IReadOnlyList<string> FallbackChain(string locale) => locale switch
    {
        ItalianSwitzerland => [ItalianSwitzerland, ItalianItaly, English],
        ItalianItaly => [ItalianItaly, ItalianSwitzerland, English],
        GermanSwitzerland => [GermanSwitzerland, English],
        FrenchSwitzerland => [FrenchSwitzerland, English],
        _ => [English],
    };
}
