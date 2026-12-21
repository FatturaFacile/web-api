// <copyright file="GelatoRecipeLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// A line of a balanced gelato recipe.
/// </summary>
public sealed record GelatoRecipeLineDto
{
    /// <summary>Gets or initializes the optional ingredient identifier.</summary>
    [JsonPropertyName("ingredient_id")]
    public Guid? IngredientId { get; init; }

    /// <summary>Gets or initializes the optional sub-recipe identifier.</summary>
    [JsonPropertyName("sub_recipe_id")]
    public Guid? SubRecipeId { get; init; }

    /// <summary>Gets or initializes the weight in grams.</summary>
    [JsonPropertyName("grams")]
    public decimal Grams { get; init; }

    /// <summary>Gets or initializes the display position.</summary>
    [JsonPropertyName("position")]
    public int Position { get; init; }
}
