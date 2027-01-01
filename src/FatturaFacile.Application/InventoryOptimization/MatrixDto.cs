// <copyright file="MatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The matrix dto.</summary>
/// <param name="PeriodYear">The period year.</param>
/// <param name="PeriodMonth">The period month.</param>
/// <param name="CalculatedAt">The calculated at.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="Quadrants">The quadrants.</param>
/// <param name="Items">The items.</param>
/// <param name="StockValue">The stock value.</param>
/// <param name="IntermittentCount">The intermittent count.</param>
public sealed record MatrixDto(
    int? PeriodYear,
    int? PeriodMonth,
    DateTime? CalculatedAt,
    Guid? WarehouseId,
    IReadOnlyList<MatrixQuadrantDto> Quadrants,
    int Items,
    decimal StockValue,
    int IntermittentCount);
