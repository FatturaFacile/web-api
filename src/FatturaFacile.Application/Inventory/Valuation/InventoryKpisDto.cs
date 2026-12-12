// <copyright file="InventoryKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The inventory KPIs of a period (the legacy "InventoryKpiService"): stock value, turnover, coverage, dead stock and count accuracy.
/// </summary>
/// <param name="From">The first day of the period.</param>
/// <param name="To">The last day of the period.</param>
/// <param name="WarehouseId">The warehouse the KPIs are limited to.</param>
/// <param name="PeriodDays">The length of the period in days.</param>
/// <param name="StockValueStart">The stock value at the start of the first day.</param>
/// <param name="StockValueEnd">The stock value at the end of the last day.</param>
/// <param name="AverageStockValue">The mean of the two.</param>
/// <param name="ConsumptionValue">The value of the goods consumed in the period.</param>
/// <param name="InventoryTurnover">The consumption divided by the average stock value, or <see langword="null"/> when that is 0.</param>
/// <param name="CoverageDays">How many days the closing stock lasts at the daily consumption, or <see langword="null"/> without consumption.</param>
/// <param name="DeadStock">The dead stock.</param>
/// <param name="Accuracy">The count accuracy.</param>
public sealed record InventoryKpisDto(
    DateOnly From,
    DateOnly To,
    Guid? WarehouseId,
    int PeriodDays,
    decimal StockValueStart,
    decimal StockValueEnd,
    decimal AverageStockValue,
    decimal ConsumptionValue,
    decimal? InventoryTurnover,
    decimal? CoverageDays,
    InventoryDeadStockDto DeadStock,
    InventoryCountAccuracyDto Accuracy);
