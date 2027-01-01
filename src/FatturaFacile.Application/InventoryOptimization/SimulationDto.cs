// <copyright file="SimulationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The simulation dto.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="Current">The current.</param>
/// <param name="Projected">The projected.</param>
/// <param name="DeltaWorkingCapital">The delta working capital.</param>
/// <param name="Quadrants">The quadrants.</param>
public sealed record SimulationDto(
    string Currency,
    InventoryValueDto Current,
    InventoryValueDto Projected,
    decimal DeltaWorkingCapital,
    IReadOnlyList<SimulationQuadrantDto> Quadrants);
