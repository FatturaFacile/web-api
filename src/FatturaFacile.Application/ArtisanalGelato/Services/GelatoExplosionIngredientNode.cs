// <copyright file="GelatoExplosionIngredientNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Technical ingredient node used during recipe explosion.
/// </summary>
/// <param name="Id">The ingredient identifier.</param>
/// <param name="Allergens">The allergen codes.</param>
/// <param name="IsVegan">Whether the ingredient is vegan.</param>
/// <param name="IsDefrosted">Whether the ingredient is defrosted.</param>
/// <param name="WaterPercent">The water percentage.</param>
/// <param name="SugarPercent">The sugar percentage.</param>
/// <param name="SoluteClass">The solute class.</param>
public sealed record GelatoExplosionIngredientNode(
    Guid Id,
    IReadOnlyList<string> Allergens,
    bool IsVegan,
    bool IsDefrosted,
    decimal WaterPercent,
    decimal SugarPercent,
    string SoluteClass);
