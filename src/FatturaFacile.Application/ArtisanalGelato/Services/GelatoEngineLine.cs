// <copyright file="GelatoEngineLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// An exploded raw ingredient line with its effective grams and technical composition.
/// </summary>
/// <param name="IngredientId">The ingredient identifier.</param>
/// <param name="Grams">The effective weight in grams.</param>
/// <param name="WaterPercent">The water percentage.</param>
/// <param name="SugarPercent">The sugar percentage.</param>
/// <param name="SoluteClass">The dissolved solute class.</param>
public sealed record GelatoEngineLine(
    Guid IngredientId,
    decimal Grams,
    decimal WaterPercent,
    decimal SugarPercent,
    string SoluteClass);
