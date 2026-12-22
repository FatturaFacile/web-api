// <copyright file="GelatoReferenceCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Reference recipe category with its default optimal bands and frozen flag.
/// </summary>
public sealed record GelatoReferenceCategoryDto
{
    /// <summary>Gets or initializes the category code.</summary>
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets or initializes the optimal [min, max] bands keyed by metric.</summary>
    [JsonPropertyName("bands")]
    public IReadOnlyDictionary<string, decimal[]> Bands { get; init; } =
        new Dictionary<string, decimal[]>(StringComparer.Ordinal);

    /// <summary>Gets or initializes a value indicating whether this category is served frozen.</summary>
    [JsonPropertyName("frozen")]
    public bool Frozen { get; init; }
}
