// <copyright file="GelatoRecipeLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// A single ingredient or sub-recipe line in a recipe save or balance request.
/// </summary>
/// <param name="IngredientId">The raw ingredient identifier, if applicable.</param>
/// <param name="SubRecipeId">The sub-recipe identifier, if applicable.</param>
/// <param name="Grams">The weight in grams.</param>
public sealed record GelatoRecipeLineInput(
    Guid? IngredientId,
    Guid? SubRecipeId,
    decimal Grams);
