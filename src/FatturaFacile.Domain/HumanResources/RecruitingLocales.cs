// <copyright file="RecruitingLocales.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The locales of the recruiting texts.</summary>
public static class RecruitingLocales
{
    /// <summary>Italian, Switzerland.</summary>
    public const string ItalianSwitzerland = "it-CH";

    /// <summary>German, Switzerland.</summary>
    public const string GermanSwitzerland = "de-CH";

    /// <summary>French, Switzerland.</summary>
    public const string FrenchSwitzerland = "fr-CH";

    /// <summary>Italian, Italy.</summary>
    public const string ItalianItaly = "it-IT";

    /// <summary>English.</summary>
    public const string English = "en";

    /// <summary>Gets every locale, in the order the API lists them.</summary>
    public static IReadOnlyList<string> All { get; } = [ItalianSwitzerland, GermanSwitzerland, FrenchSwitzerland, ItalianItaly, English];

    /// <summary>Gets the language of a locale.</summary>
    /// <param name="locale">The locale.</param>
    /// <returns>The two-letter language.</returns>
    public static string LanguageOf(string locale) => locale switch
    {
        ItalianSwitzerland or ItalianItaly => "it",
        GermanSwitzerland => "de",
        FrenchSwitzerland => "fr",
        _ => "en",
    };
}
