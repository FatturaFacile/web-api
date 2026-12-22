// <copyright file="GelatoBalancingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Raw ingredient technical snapshot and weight in grams for <see cref="GelatoRecipeBalancingEngine"/>.
/// </summary>
/// <param name="IngredientId">The ingredient identifier.</param>
/// <param name="Grams">The weight in grams.</param>
/// <param name="Pod">The sweetening power (POD).</param>
/// <param name="Pac">The anti-freezing power (PAC).</param>
/// <param name="MilkFatPercent">The milk fat percentage.</param>
/// <param name="OtherFatPercent">The non-milk fat percentage.</param>
/// <param name="SlngPercent">The SLNG percentage.</param>
/// <param name="TotalSolidsPercent">The total solids percentage.</param>
/// <param name="WaterPercent">The water percentage.</param>
/// <param name="FiberPercent">The fiber percentage.</param>
/// <param name="CostPerKg">The cost per kilogram.</param>
/// <param name="MinGrams">Optional minimum grams bound for auto-balancing.</param>
/// <param name="MaxGrams">Optional maximum grams bound for auto-balancing.</param>
public sealed record GelatoBalancingLine(
    Guid IngredientId,
    decimal Grams,
    decimal Pod,
    decimal Pac,
    decimal MilkFatPercent,
    decimal OtherFatPercent,
    decimal SlngPercent,
    decimal TotalSolidsPercent,
    decimal? WaterPercent,
    decimal FiberPercent,
    decimal CostPerKg,
    decimal? MinGrams = null,
    decimal? MaxGrams = null);
