// <copyright file="BomMultiLevelExplosionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A multi-level explosion.</summary>
/// <param name="BomId">The revision.</param>
/// <param name="Quantity">The exploded quantity.</param>
/// <param name="Date">The date of the sub level revisions.</param>
/// <param name="MultiLevel">Whether all levels were exploded.</param>
/// <param name="FlattenPhantoms">Whether phantoms were replaced by their components.</param>
/// <param name="TotalLeadTimeDays">The cumulated lead time.</param>
/// <param name="Lines">The lines.</param>
public sealed record BomMultiLevelExplosionDto(
    Guid BomId,
    decimal Quantity,
    DateOnly Date,
    bool MultiLevel,
    bool FlattenPhantoms,
    int TotalLeadTimeDays,
    IReadOnlyList<BomMultiLevelLineDto> Lines);
