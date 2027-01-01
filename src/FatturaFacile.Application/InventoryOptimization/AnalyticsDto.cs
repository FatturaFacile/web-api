// <copyright file="AnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The analytics dto.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="ImmobilizedCapital">The immobilized capital.</param>
/// <param name="InventoryTurnoverRatio">The inventory turnover ratio.</param>
/// <param name="DaysSalesOfInventory">The days sales of inventory.</param>
/// <param name="CogsAnnual">The cogs annual.</param>
/// <param name="AverageInventoryValue">The average inventory value.</param>
/// <param name="Slob">The slob.</param>
/// <param name="SafetyStockValue">The safety stock value.</param>
public sealed record AnalyticsDto(
    string Currency,
    decimal ImmobilizedCapital,
    decimal InventoryTurnoverRatio,
    decimal DaysSalesOfInventory,
    decimal CogsAnnual,
    decimal AverageInventoryValue,
    SlobDto Slob,
    decimal SafetyStockValue);
