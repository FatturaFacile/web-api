// <copyright file="MassReplaceResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The replacement report.</summary>
/// <param name="ObsoleteItemId">The replaced item.</param>
/// <param name="SubstituteItemId">The substitute.</param>
/// <param name="DryRun">Whether nothing was changed.</param>
/// <param name="Replaced">The affected revisions.</param>
/// <param name="Skipped">The revisions left alone.</param>
public sealed record MassReplaceResultDto(
    Guid ObsoleteItemId,
    Guid SubstituteItemId,
    bool DryRun,
    IReadOnlyList<MassReplacedBomDto> Replaced,
    IReadOnlyList<MassReplaceSkippedDto> Skipped);
