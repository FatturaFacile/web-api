// <copyright file="GelatoExplosionRecipeLineNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// A line inside a <see cref="GelatoExplosionRecipeNode"/>.
/// </summary>
/// <param name="IngredientId">The optional ingredient identifier.</param>
/// <param name="SubRecipeId">The optional sub-recipe identifier.</param>
/// <param name="Grams">The weight in grams.</param>
public sealed record GelatoExplosionRecipeLineNode(Guid? IngredientId, Guid? SubRecipeId, decimal Grams);
