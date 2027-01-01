// <copyright file="SeasonalIndex.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The seasonal index.</summary>
public sealed class SeasonalIndex : OptimizationRecord
{
    /// <summary>Gets or sets the stock item id.</summary>
    public Guid StockItemId { get; set; }

    /// <summary>Gets or sets the category id.</summary>
    public Guid? CategoryId { get; set; }

    /// <summary>Gets or sets the warehouse id.</summary>
    public Guid WarehouseId { get; set; }

    /// <summary>Gets or sets the month.</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the seasonality index.</summary>
    public double SeasonalityIndex { get; set; } = 1;

    /// <summary>Gets or sets the historical avg demand.</summary>
    public double HistoricalAvgDemand { get; set; }

    /// <summary>Gets or sets the de seasonalized demand.</summary>
    public double DeSeasonalizedDemand { get; set; }

    /// <summary>Gets or sets a value indicating whether is default.</summary>
    public bool IsDefault { get; set; }
}
