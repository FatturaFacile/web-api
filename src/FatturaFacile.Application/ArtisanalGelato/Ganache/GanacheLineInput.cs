// <copyright file="GanacheLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// A single ingredient or sub-recipe line in a ganache calculation request.
/// </summary>
/// <param name="IngredientId">The optional ingredient identifier.</param>
/// <param name="SubRecipeId">The optional sub-recipe identifier.</param>
/// <param name="Grams">The weight in grams.</param>
public sealed record GanacheLineInput(Guid? IngredientId, Guid? SubRecipeId, decimal Grams);
