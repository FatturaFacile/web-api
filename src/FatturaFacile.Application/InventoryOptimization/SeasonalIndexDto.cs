// <copyright file="SeasonalIndexDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The seasonal index dto.</summary>
/// <param name="StockItemId">The stock item id.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="Month">The month.</param>
/// <param name="SeasonalityIndex">The seasonality index.</param>
/// <param name="HistoricalAvgDemand">The historical avg demand.</param>
/// <param name="DeSeasonalizedDemand">The de seasonalized demand.</param>
/// <param name="IsDefault">The is default.</param>
/// <param name="CalculatedAt">The calculated at.</param>
public sealed record SeasonalIndexDto(
    Guid StockItemId,
    Guid WarehouseId,
    int Month,
    double SeasonalityIndex,
    double HistoricalAvgDemand,
    double DeSeasonalizedDemand,
    bool IsDefault,
    DateTime CalculatedAt);
