// <copyright file="GelatoLotConsumptionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// A raw material or parent base lot consumption line in <see cref="StartGelatoLotCommand"/>.
/// </summary>
/// <param name="IngredientId">The optional technical ingredient identifier.</param>
/// <param name="SourceLotId">The optional parent base lot identifier.</param>
/// <param name="RawLotCode">The optional supplier raw lot code.</param>
/// <param name="Grams">The consumed weight in grams.</param>
public sealed record GelatoLotConsumptionInput(
    Guid? IngredientId,
    Guid? SourceLotId,
    string? RawLotCode,
    decimal Grams);
