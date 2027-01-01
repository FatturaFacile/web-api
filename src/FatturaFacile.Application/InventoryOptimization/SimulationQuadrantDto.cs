// <copyright file="SimulationQuadrantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The simulation quadrant dto.</summary>
/// <param name="Quadrant">The quadrant.</param>
/// <param name="CurrentServiceLevelPct">The current service level pct.</param>
/// <param name="NewServiceLevelPct">The new service level pct.</param>
/// <param name="CurrentSafetyStockValue">The current safety stock value.</param>
/// <param name="ProjectedSafetyStockValue">The projected safety stock value.</param>
/// <param name="Delta">The delta.</param>
public sealed record SimulationQuadrantDto(
    string Quadrant,
    double CurrentServiceLevelPct,
    double NewServiceLevelPct,
    decimal CurrentSafetyStockValue,
    decimal ProjectedSafetyStockValue,
    decimal Delta);
