// <copyright file="GelatoScaledLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// A single scaled recipe line in <see cref="GelatoScaledRecipeDto"/>.
/// </summary>
public sealed record GelatoScaledLineDto
{
    /// <summary>Gets or initializes the raw ingredient identifier, if applicable.</summary>
    [JsonPropertyName("ingredient_id")]
    public Guid? IngredientId { get; init; }

    /// <summary>Gets or initializes the sub-recipe identifier, if applicable.</summary>
    [JsonPropertyName("sub_recipe_id")]
    public Guid? SubRecipeId { get; init; }

    /// <summary>Gets or initializes the scaled weight in grams.</summary>
    [JsonPropertyName("grams")]
    public decimal Grams { get; init; }
}
