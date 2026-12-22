// <copyright file="GelatoExplodedIngredient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// A raw ingredient share produced by exploding a recipe tree.
/// </summary>
/// <param name="IngredientId">The ingredient identifier.</param>
/// <param name="Grams">The normalized weight share.</param>
/// <param name="Percent">The percentage of the total weight.</param>
public sealed record GelatoExplodedIngredient(Guid IngredientId, decimal Grams, decimal Percent);
