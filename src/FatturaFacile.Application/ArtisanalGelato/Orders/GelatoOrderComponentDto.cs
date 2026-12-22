// <copyright file="GelatoOrderComponentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// A component inside a gelato pre-order (either a balanced recipe portion or a unit-cost item).
/// </summary>
public sealed record GelatoOrderComponentDto
{
    /// <summary>Gets or initializes the optional balanced recipe identifier.</summary>
    [JsonPropertyName("recipe_id")]
    public Guid? RecipeId { get; init; }

    /// <summary>Gets or initializes the optional component label.</summary>
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>Gets or initializes the optional weight in grams.</summary>
    [JsonPropertyName("grams")]
    public decimal? Grams { get; init; }

    /// <summary>Gets or initializes the optional unit quantity.</summary>
    [JsonPropertyName("quantity")]
    public decimal? Quantity { get; init; }

    /// <summary>Gets or initializes the optional unit cost.</summary>
    [JsonPropertyName("unit_cost")]
    public decimal? UnitCost { get; init; }
}
