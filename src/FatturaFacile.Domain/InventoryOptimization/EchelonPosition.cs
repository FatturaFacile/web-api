// <copyright file="EchelonPosition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The echelon position.</summary>
/// <param name="StockItemId">The stock item id.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="IsHub">The is hub.</param>
/// <param name="Available">The available.</param>
/// <param name="ReorderPoint">The reorder point.</param>
/// <param name="SafetyStock">The safety stock.</param>
/// <param name="EconomicOrderQuantity">The economic order quantity.</param>
/// <param name="SeasonalDailyDemand">The seasonal daily demand.</param>
/// <param name="ExcessDays">The excess days.</param>
/// <param name="OrderingCost">The ordering cost.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="UnitHoldingCost">The unit holding cost.</param>
public sealed record EchelonPosition(
    Guid StockItemId,
    Guid WarehouseId,
    bool IsHub,
    double Available,
    double ReorderPoint,
    double SafetyStock,
    double EconomicOrderQuantity,
    double SeasonalDailyDemand,
    int ExcessDays,
    double OrderingCost,
    double UnitCost,
    double UnitHoldingCost);
