// <copyright file="LoadUnitPutawaySuggestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// A bin proposed for a load unit.
/// </summary>
/// <param name="BinId">The bin.</param>
/// <param name="Code">The bin code.</param>
/// <param name="FullPathCode">The path of the bin.</param>
/// <param name="ZoneCode">The zone code.</param>
/// <param name="Score">The score, 0 to 100.</param>
/// <param name="Breakdown">The parts of the score.</param>
/// <param name="DistanceToDock">The distance to the dock, when known.</param>
/// <param name="Reasons">Why the bin was proposed.</param>
public sealed record LoadUnitPutawaySuggestionDto(
    Guid BinId,
    string Code,
    string FullPathCode,
    string ZoneCode,
    double Score,
    LoadUnitPutawayScoreDto Breakdown,
    double? DistanceToDock,
    IReadOnlyList<string> Reasons);
