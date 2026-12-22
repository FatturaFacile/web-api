// <copyright file="GelatoLotConsumptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// A material consumption record inside a lot genealogy node.
/// </summary>
/// <param name="IngredientId">The optional technical ingredient identifier.</param>
/// <param name="SourceLotId">The optional parent base lot identifier.</param>
/// <param name="RawLotCode">The optional supplier raw lot code.</param>
/// <param name="Grams">The consumed weight in grams.</param>
public sealed record GelatoLotConsumptionDto(
    [property: JsonPropertyName("ingredient_id")] Guid? IngredientId,
    [property: JsonPropertyName("source_lot_id")] Guid? SourceLotId,
    [property: JsonPropertyName("raw_lot_code")] string? RawLotCode,
    [property: JsonPropertyName("grams")] decimal Grams);
