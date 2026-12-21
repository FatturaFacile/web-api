// <copyright file="GelatoAutoBalanceTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Target composition for the constrained least-squares auto-balance solver.
/// </summary>
/// <param name="Weight">The target batch weight in grams.</param>
/// <param name="Pod">Optional target POD index.</param>
/// <param name="Pac">Optional target PAC index.</param>
/// <param name="TotalFat">Optional target total fat percentage.</param>
/// <param name="Slng">Optional target SLNG percentage.</param>
/// <param name="TotalSolids">Optional target total solids percentage.</param>
public sealed record GelatoAutoBalanceTargets(
    decimal Weight,
    decimal? Pod = null,
    decimal? Pac = null,
    decimal? TotalFat = null,
    decimal? Slng = null,
    decimal? TotalSolids = null);
