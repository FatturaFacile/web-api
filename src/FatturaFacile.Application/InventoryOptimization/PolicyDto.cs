// <copyright file="PolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The policy dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="AbcCriterion">The abc criterion.</param>
/// <param name="AbcAPct">The abc a pct.</param>
/// <param name="AbcBPct">The abc b pct.</param>
/// <param name="AbcCPct">The abc c pct.</param>
/// <param name="LookbackMonths">The lookback months.</param>
/// <param name="XyzXMaxCv">The xyz x max cv.</param>
/// <param name="XyzYMaxCv">The xyz y max cv.</param>
/// <param name="IntermittentZeroRatio">The intermittent zero ratio.</param>
/// <param name="CrostonAlpha">The croston alpha.</param>
/// <param name="ServiceLevels">The service levels.</param>
/// <param name="ExcessStockDays">The excess stock days.</param>
/// <param name="OrderingCost">The ordering cost.</param>
/// <param name="HoldingCostRatePct">The holding cost rate pct.</param>
/// <param name="ReviewPeriodDays">The review period days.</param>
/// <param name="DefaultLeadTimeDays">The default lead time days.</param>
/// <param name="IsActive">The is active.</param>
public sealed record PolicyDto(
    Guid Id,
    Guid? WarehouseId,
    string AbcCriterion,
    double AbcAPct,
    double AbcBPct,
    double AbcCPct,
    int LookbackMonths,
    double XyzXMaxCv,
    double XyzYMaxCv,
    double IntermittentZeroRatio,
    double CrostonAlpha,
    IReadOnlyDictionary<string, double> ServiceLevels,
    int ExcessStockDays,
    decimal OrderingCost,
    decimal HoldingCostRatePct,
    int ReviewPeriodDays,
    int DefaultLeadTimeDays,
    bool IsActive);
