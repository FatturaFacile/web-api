// <copyright file="TaxTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Reads the JSON texts of the reference data.</summary>
public static class TaxTexts
{
    /// <summary>Reads a JSON object of texts by language.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The texts.</returns>
    public static IReadOnlyDictionary<string, string> Map(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [with(StringComparer.Ordinal)];

    /// <summary>Reads a JSON array of strings.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The values.</returns>
    public static IReadOnlyList<string> List(string json) => JsonSerializer.Deserialize<List<string>>(json) ?? [];

    /// <summary>Gets the text of a language, falling back to English.</summary>
    /// <param name="texts">The texts.</param>
    /// <param name="language">The language.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? Pick(IReadOnlyDictionary<string, string> texts, string language)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return texts.GetValueOrDefault(language) ?? texts.GetValueOrDefault("en");
    }
}
