// <copyright file="ClassificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The classification dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="StockItemId">The stock item id.</param>
/// <param name="Sku">The sku.</param>
/// <param name="Name">The name.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="WarehouseName">The warehouse name.</param>
/// <param name="AbcClass">The abc class.</param>
/// <param name="XyzClass">The xyz class.</param>
/// <param name="Quadrant">The quadrant.</param>
/// <param name="MetricValue">The metric value.</param>
/// <param name="CumulativeSharePct">The cumulative share pct.</param>
/// <param name="MeanDemand">The mean demand.</param>
/// <param name="StdDevDemand">The std dev demand.</param>
/// <param name="CoefficientOfVariation">The coefficient of variation.</param>
/// <param name="IsIntermittentCroston">The is intermittent croston.</param>
/// <param name="CrostonDemandRate">The croston demand rate.</param>
/// <param name="TargetServiceLevelPct">The target service level pct.</param>
/// <param name="ZScore">The z score.</param>
/// <param name="StockValue">The stock value.</param>
public sealed record ClassificationDto(
    Guid Id,
    Guid StockItemId,
    string Sku,
    string Name,
    Guid? WarehouseId,
    string? WarehouseName,
    string AbcClass,
    string XyzClass,
    string Quadrant,
    decimal MetricValue,
    double CumulativeSharePct,
    double MeanDemand,
    double StdDevDemand,
    double CoefficientOfVariation,
    bool IsIntermittentCroston,
    double? CrostonDemandRate,
    double TargetServiceLevelPct,
    double ZScore,
    decimal StockValue);
