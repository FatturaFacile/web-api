// <copyright file="AbcXyzClassification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The abc xyz classification.</summary>
public sealed class AbcXyzClassification : OptimizationRecord
{
    /// <summary>Gets or sets the stock item id.</summary>
    public Guid StockItemId { get; set; }

    /// <summary>Gets or sets the item sku.</summary>
    public string ItemSku { get; set; } = string.Empty;

    /// <summary>Gets or sets the item name.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Gets or sets the warehouse id.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the period year.</summary>
    public int PeriodYear { get; set; }

    /// <summary>Gets or sets the period month.</summary>
    public int PeriodMonth { get; set; }

    /// <summary>Gets or sets the abc class.</summary>
    public string AbcClass { get; set; } = "C";

    /// <summary>Gets or sets the xyz class.</summary>
    public string XyzClass { get; set; } = "Z";

    /// <summary>Gets or sets the combined quadrant.</summary>
    public string CombinedQuadrant { get; set; } = "CZ";

    /// <summary>Gets or sets the metric value.</summary>
    public decimal MetricValue { get; set; }

    /// <summary>Gets or sets the cumulative share pct.</summary>
    public double CumulativeSharePct { get; set; }

    /// <summary>Gets or sets the mean demand.</summary>
    public double MeanDemand { get; set; }

    /// <summary>Gets or sets the std dev demand.</summary>
    public double StdDevDemand { get; set; }

    /// <summary>Gets or sets the coefficient of variation.</summary>
    public double CoefficientOfVariation { get; set; }

    /// <summary>Gets or sets a value indicating whether is intermittent croston.</summary>
    public bool IsIntermittentCroston { get; set; }

    /// <summary>Gets or sets the croston demand rate.</summary>
    public double? CrostonDemandRate { get; set; }

    /// <summary>Gets or sets the target service level pct.</summary>
    public double TargetServiceLevelPct { get; set; }

    /// <summary>Gets or sets the z score.</summary>
    public double ZScore { get; set; }

    /// <summary>Gets or sets the stock value.</summary>
    public decimal StockValue { get; set; }
}
