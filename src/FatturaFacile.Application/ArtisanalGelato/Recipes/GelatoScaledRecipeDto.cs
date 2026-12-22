// <copyright file="GelatoScaledRecipeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Result of scaling a balanced recipe to a target batch weight.
/// </summary>
public sealed record GelatoScaledRecipeDto
{
    /// <summary>Gets or initializes the target batch weight in grams.</summary>
    [JsonPropertyName("batch_weight_grams")]
    public decimal BatchWeightGrams { get; init; }

    /// <summary>Gets or initializes the scaling factor applied to each line.</summary>
    [JsonPropertyName("factor")]
    public decimal Factor { get; init; }

    /// <summary>Gets or initializes the scaled recipe lines.</summary>
    [JsonPropertyName("lines")]
    public IReadOnlyList<GelatoScaledLineDto> Lines { get; init; } = [];

    /// <summary>Gets or initializes the total batch food cost.</summary>
    [JsonPropertyName("cost")]
    public decimal Cost { get; init; }
}
