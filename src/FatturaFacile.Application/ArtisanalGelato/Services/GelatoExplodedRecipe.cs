// <copyright file="GelatoExplodedRecipe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// The flattened ingredient list, allergen codes and dietary flags of an exploded recipe.
/// </summary>
/// <param name="Ingredients">The ingredients sorted by descending weight.</param>
/// <param name="Allergens">The canonical allergen codes.</param>
/// <param name="GlutenFree">Whether the recipe is gluten-free.</param>
/// <param name="LactoseFree">Whether the recipe is lactose-free.</param>
/// <param name="Vegan">Whether the recipe is vegan.</param>
/// <param name="Defrosted">Whether any ingredient or sub-recipe is defrosted.</param>
public sealed record GelatoExplodedRecipe(
    IReadOnlyList<GelatoExplodedIngredient> Ingredients,
    IReadOnlyList<string> Allergens,
    bool GlutenFree,
    bool LactoseFree,
    bool Vegan,
    bool Defrosted);
