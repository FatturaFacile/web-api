// <copyright file="ToolDocumentLanguages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Tools.Documents;

/// <summary>The languages a document of the tools can be written in, independent of the language of the interface.</summary>
public static class ToolDocumentLanguages
{
    /// <summary>Gets the language codes.</summary>
    public static IReadOnlyList<string> All { get; } = ["it", "de", "fr", "en"];

    /// <summary>Tells whether a language is offered; none stands for English.</summary>
    /// <param name="language">The language.</param>
    /// <returns>Whether it is accepted.</returns>
    public static bool IsKnown(string? language) => language is null || All.Contains(language, StringComparer.Ordinal);

    /// <summary>Gets the language, English when none or unknown.</summary>
    /// <param name="language">The language.</param>
    /// <returns>"it", "de", "fr" or "en".</returns>
    public static string OrEnglish(string? language) => language is not null && All.Contains(language, StringComparer.Ordinal) ? language : "en";

    /// <summary>Gets the locale the texts of a document are translated to.</summary>
    /// <param name="language">The language of the document.</param>
    /// <returns>The Swiss locale of the language, or English.</returns>
    public static LocaleCode LocaleOf(string? language) => language switch
    {
        "it" => LocaleCode.ItalianSwitzerland,
        "de" => LocaleCode.GermanSwitzerland,
        "fr" => LocaleCode.FrenchSwitzerland,
        _ => LocaleCode.English,
    };
}
