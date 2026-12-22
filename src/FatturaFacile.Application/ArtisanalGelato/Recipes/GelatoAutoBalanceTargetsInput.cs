// <copyright file="GelatoAutoBalanceTargetsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Target physico-chemical parameters for auto-balancing a recipe.
/// </summary>
/// <param name="Weight">The target batch weight in grams.</param>
/// <param name="Pod">Optional target POD index.</param>
/// <param name="Pac">Optional target PAC index.</param>
/// <param name="TotalFat">Optional target total fat percentage.</param>
/// <param name="Slng">Optional target SLNG percentage.</param>
/// <param name="TotalSolids">Optional target total solids percentage.</param>
public sealed record GelatoAutoBalanceTargetsInput(
    decimal? Weight,
    decimal? Pod,
    decimal? Pac,
    decimal? TotalFat,
    decimal? Slng,
    decimal? TotalSolids);
