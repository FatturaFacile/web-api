// <copyright file="GelatoReferenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Balancing workbench reference data: categories, 14 allergens in IT/DE/FR/EN, tempering curves and curve temperatures.
/// </summary>
public sealed record GelatoReferenceDto
{
    /// <summary>Gets or initializes the recipe categories and their optimal bands.</summary>
    [JsonPropertyName("categories")]
    public IReadOnlyList<GelatoReferenceCategoryDto> Categories { get; init; } = [];

    /// <summary>Gets or initializes the 14 legal allergens keyed by locale ("it", "de", "fr", "en") and code.</summary>
    [JsonPropertyName("allergens")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Allergens { get; init; } =
        new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);

    /// <summary>Gets or initializes the reference tempering curves keyed by chocolate type.</summary>
    [JsonPropertyName("tempering_curves")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal[]>> TemperingCurves { get; init; } =
        new Dictionary<string, IReadOnlyDictionary<string, decimal[]>>(StringComparer.Ordinal);

    /// <summary>Gets or initializes the standard freezing curve temperatures in degrees Celsius.</summary>
    [JsonPropertyName("curve_temperatures")]
    public IReadOnlyList<int> CurveTemperatures { get; init; } = [];
}
