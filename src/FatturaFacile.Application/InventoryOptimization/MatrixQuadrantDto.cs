// <copyright file="MatrixQuadrantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The matrix quadrant dto.</summary>
/// <param name="Quadrant">The quadrant.</param>
/// <param name="AbcClass">The abc class.</param>
/// <param name="XyzClass">The xyz class.</param>
/// <param name="ItemCount">The item count.</param>
/// <param name="StockValue">The stock value.</param>
/// <param name="SharePct">The share pct.</param>
/// <param name="ServiceLevelPct">The service level pct.</param>
/// <param name="ZScore">The z score.</param>
/// <param name="IntermittentCount">The intermittent count.</param>
public sealed record MatrixQuadrantDto(
    string Quadrant,
    string AbcClass,
    string XyzClass,
    int ItemCount,
    decimal StockValue,
    decimal SharePct,
    double ServiceLevelPct,
    double ZScore,
    int IntermittentCount);
