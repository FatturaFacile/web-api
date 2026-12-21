// <copyright file="GelatoAutoBalancePoolItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// A candidate ingredient in the auto-balance pool with optional min/max gram bounds.
/// </summary>
/// <param name="IngredientId">The technical ingredient identifier.</param>
/// <param name="MinGrams">Optional minimum grams constraint.</param>
/// <param name="MaxGrams">Optional maximum grams constraint.</param>
public sealed record GelatoAutoBalancePoolItemInput(
    Guid? IngredientId,
    decimal? MinGrams,
    decimal? MaxGrams);
