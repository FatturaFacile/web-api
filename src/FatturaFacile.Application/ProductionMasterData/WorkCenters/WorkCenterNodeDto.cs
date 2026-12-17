// <copyright file="WorkCenterNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>A work center with its sub work centers.</summary>
/// <param name="Id">The work center.</param>
/// <param name="WorkCenterCode">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Status">The status.</param>
/// <param name="Machines">The machines.</param>
/// <param name="Children">The sub work centers.</param>
public sealed record WorkCenterNodeDto(
    Guid Id,
    string WorkCenterCode,
    string Name,
    string Status,
    IReadOnlyList<WorkCenterMachineDto> Machines,
    IReadOnlyList<WorkCenterNodeDto> Children);
