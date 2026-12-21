// <copyright file="GelatoAllergenCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// The 14 allergens of Annex II of EU Regulation 1169/2011 and Swiss OIDAI Annex 6.
/// </summary>
public static class GelatoAllergenCatalog
{
    private static readonly HashSet<string> CodeSet =
    [
        with(StringComparer.Ordinal),
        "gluten",
        "crustaceans",
        "eggs",
        "fish",
        "peanuts",
        "soy",
        "milk",
        "nuts",
        "celery",
        "mustard",
        "sesame",
        "sulphites",
        "lupin",
        "molluscs",
    ];

    /// <summary>Gets the canonical allergen codes in regulatory order.</summary>
    public static IReadOnlyList<string> Codes { get; } =
    [
        "gluten",
        "crustaceans",
        "eggs",
        "fish",
        "peanuts",
        "soy",
        "milk",
        "nuts",
        "celery",
        "mustard",
        "sesame",
        "sulphites",
        "lupin",
        "molluscs",
    ];

    /// <summary>Determines whether the given code is a recognized allergen code.</summary>
    /// <param name="code">The allergen code.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? code) => code is not null && CodeSet.Contains(code);
}
