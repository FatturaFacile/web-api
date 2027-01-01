// <copyright file="InventoryValueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The inventory value dto.</summary>
/// <param name="SafetyStockValue">The safety stock value.</param>
/// <param name="AverageInventoryValue">The average inventory value.</param>
public sealed record InventoryValueDto(decimal SafetyStockValue, decimal AverageInventoryValue);
