// <copyright file="GelatoLotGenealogyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Full genealogy response for a gelato lot: the lot itself, its ancestor base lots and its descendant flavor lots.
/// </summary>
/// <param name="Lot">The target lot node.</param>
/// <param name="Ancestors">The ancestor base lots.</param>
/// <param name="Descendants">The descendant flavor lots.</param>
public sealed record GelatoLotGenealogyDto(
    [property: JsonPropertyName("lot")] GelatoLotGenealogyNodeDto Lot,
    [property: JsonPropertyName("ancestors")] IReadOnlyList<GelatoLotGenealogyNodeDto> Ancestors,
    [property: JsonPropertyName("descendants")] IReadOnlyList<GelatoLotGenealogyNodeDto> Descendants);
