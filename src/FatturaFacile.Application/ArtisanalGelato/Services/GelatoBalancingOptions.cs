// <copyright file="GelatoBalancingOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Optional parameters controlling yield, density and portion costing during recipe balancing.
/// </summary>
/// <param name="OverrunPercent">The overrun percentage (default 0).</param>
/// <param name="MixDensity">The liquid mix density in kg/L (default 1.09).</param>
/// <param name="ServingPortionGrams">The serving portion weight in grams (default 80).</param>
/// <param name="TubWeightGrams">The tub weight in grams (default 2500).</param>
public sealed record GelatoBalancingOptions(
    decimal OverrunPercent = 0m,
    decimal MixDensity = 1.09m,
    decimal ServingPortionGrams = 80m,
    decimal TubWeightGrams = 2500m);
