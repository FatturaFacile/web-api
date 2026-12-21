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

    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> LocalizedNames =
        new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal)
        {
            ["it"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["gluten"] = "Cereali contenenti glutine",
                ["crustaceans"] = "Crostacei",
                ["eggs"] = "Uova",
                ["fish"] = "Pesce",
                ["peanuts"] = "Arachidi",
                ["soy"] = "Soia",
                ["milk"] = "Latte e lattosio",
                ["nuts"] = "Frutta a guscio",
                ["celery"] = "Sedano",
                ["mustard"] = "Senape",
                ["sesame"] = "Semi di sesamo",
                ["sulphites"] = "Anidride solforosa e solfiti",
                ["lupin"] = "Lupini",
                ["molluscs"] = "Molluschi",
            },
            ["en"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["gluten"] = "Cereals containing gluten",
                ["crustaceans"] = "Crustaceans",
                ["eggs"] = "Eggs",
                ["fish"] = "Fish",
                ["peanuts"] = "Peanuts",
                ["soy"] = "Soy",
                ["milk"] = "Milk and lactose",
                ["nuts"] = "Tree nuts",
                ["celery"] = "Celery",
                ["mustard"] = "Mustard",
                ["sesame"] = "Sesame seeds",
                ["sulphites"] = "Sulphur dioxide and sulphites",
                ["lupin"] = "Lupin",
                ["molluscs"] = "Molluscs",
            },
            ["de"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["gluten"] = "Glutenhaltiges Getreide",
                ["crustaceans"] = "Krebstiere",
                ["eggs"] = "Eier",
                ["fish"] = "Fisch",
                ["peanuts"] = "Erdnüsse",
                ["soy"] = "Soja",
                ["milk"] = "Milch und Laktose",
                ["nuts"] = "Schalenfrüchte",
                ["celery"] = "Sellerie",
                ["mustard"] = "Senf",
                ["sesame"] = "Sesamsamen",
                ["sulphites"] = "Schwefeldioxid und Sulfite",
                ["lupin"] = "Lupinen",
                ["molluscs"] = "Weichtiere",
            },
            ["fr"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["gluten"] = "Céréales contenant du gluten",
                ["crustaceans"] = "Crustacés",
                ["eggs"] = "Œufs",
                ["fish"] = "Poissons",
                ["peanuts"] = "Arachides",
                ["soy"] = "Soja",
                ["milk"] = "Lait et lactose",
                ["nuts"] = "Fruits à coque",
                ["celery"] = "Céleri",
                ["mustard"] = "Moutarde",
                ["sesame"] = "Graines de sésame",
                ["sulphites"] = "Anhydride sulfureux et sulfites",
                ["lupin"] = "Lupin",
                ["molluscs"] = "Mollusques",
            },
        };

    private static readonly IReadOnlyDictionary<string, string> DefrostedNotices =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["it"] = "Decongelato",
            ["en"] = "Defrosted",
            ["de"] = "Aufgetaut",
            ["fr"] = "Décongelé",
        };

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

    /// <summary>Returns the legal allergen names in the requested locale ("it", "de", "fr", "en").</summary>
    /// <param name="locale">The target locale.</param>
    /// <returns>The allergen name map keyed by allergen code.</returns>
    public static IReadOnlyDictionary<string, string> Names(string locale) =>
        LocalizedNames.TryGetValue(locale, out var names) ? names : LocalizedNames["en"];

    /// <summary>Returns the mandatory defrosted notice in the requested locale.</summary>
    /// <param name="locale">The target locale.</param>
    /// <returns>The localized defrosted notice.</returns>
    public static string DefrostedNotice(string locale) =>
        DefrostedNotices.TryGetValue(locale, out var notice) ? notice : DefrostedNotices["en"];
}
