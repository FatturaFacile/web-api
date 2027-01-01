// <copyright file="ParameterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The parameter dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="StockItemId">The stock item id.</param>
/// <param name="Sku">The sku.</param>
/// <param name="Name">The name.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="WarehouseName">The warehouse name.</param>
/// <param name="Quadrant">The quadrant.</param>
/// <param name="CalculationDate">The calculation date.</param>
/// <param name="AvgDailyDemand">The avg daily demand.</param>
/// <param name="SeasonalDailyDemand">The seasonal daily demand.</param>
/// <param name="DemandStdDev">The demand std dev.</param>
/// <param name="AvgLeadTimeDays">The avg lead time days.</param>
/// <param name="LeadTimeStdDevDays">The lead time std dev days.</param>
/// <param name="TargetServiceLevelPct">The target service level pct.</param>
/// <param name="ZScore">The z score.</param>
/// <param name="SafetyStockQty">The safety stock qty.</param>
/// <param name="ReorderPointQty">The reorder point qty.</param>
/// <param name="EconomicOrderQuantity">The economic order quantity.</param>
/// <param name="AnnualDemand">The annual demand.</param>
/// <param name="OrderingCost">The ordering cost.</param>
/// <param name="UnitHoldingCost">The unit holding cost.</param>
/// <param name="CurrentStockQty">The current stock qty.</param>
/// <param name="NeededQty">The needed qty.</param>
/// <param name="SuggestedPoQty">The suggested po qty.</param>
/// <param name="SuggestedAction">The suggested action.</param>
/// <param name="BelowRop">The below rop.</param>
public sealed record ParameterDto(
    Guid Id,
    Guid StockItemId,
    string Sku,
    string Name,
    Guid WarehouseId,
    string? WarehouseName,
    string Quadrant,
    DateOnly CalculationDate,
    double AvgDailyDemand,
    double SeasonalDailyDemand,
    double DemandStdDev,
    double AvgLeadTimeDays,
    double LeadTimeStdDevDays,
    double TargetServiceLevelPct,
    double ZScore,
    decimal SafetyStockQty,
    decimal ReorderPointQty,
    decimal EconomicOrderQuantity,
    decimal AnnualDemand,
    decimal OrderingCost,
    decimal UnitHoldingCost,
    decimal CurrentStockQty,
    decimal NeededQty,
    decimal SuggestedPoQty,
    string SuggestedAction,
    bool BelowRop);
