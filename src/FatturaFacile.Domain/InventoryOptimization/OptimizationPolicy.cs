// <copyright file="OptimizationPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The optimization policy.</summary>
public sealed class OptimizationPolicy : OptimizationRecord
{
    /// <summary>Gets or sets the warehouse id.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the abc criterion.</summary>
    public string AbcCriterion { get; set; } = OptimizationVocabulary.Revenue;

    /// <summary>Gets or sets the abc a pct.</summary>
    public double AbcAPct { get; set; } = 80;

    /// <summary>Gets or sets the abc b pct.</summary>
    public double AbcBPct { get; set; } = 15;

    /// <summary>Gets or sets the abc c pct.</summary>
    public double AbcCPct { get; set; } = 5;

    /// <summary>Gets or sets the lookback months.</summary>
    public int LookbackMonths { get; set; } = 12;

    /// <summary>Gets or sets the xyz x max cv.</summary>
    public double XyzXMaxCv { get; set; } = 0.5;

    /// <summary>Gets or sets the xyz y max cv.</summary>
    public double XyzYMaxCv { get; set; } = 1.0;

    /// <summary>Gets or sets the intermittent zero ratio.</summary>
    public double IntermittentZeroRatio { get; set; } = 0.6;

    /// <summary>Gets or sets the croston alpha.</summary>
    public double CrostonAlpha { get; set; } = 0.2;

    /// <summary>Gets or sets the service levels.</summary>
    public string ServiceLevels { get; set; } = string.Empty;

    /// <summary>Gets or sets the excess stock days.</summary>
    public int ExcessStockDays { get; set; } = 60;

    /// <summary>Gets or sets the ordering cost.</summary>
    public decimal OrderingCost { get; set; } = 50m;

    /// <summary>Gets or sets the holding cost rate pct.</summary>
    public decimal HoldingCostRatePct { get; set; } = 20m;

    /// <summary>Gets or sets the review period days.</summary>
    public int ReviewPeriodDays { get; set; } = 30;

    /// <summary>Gets or sets the default lead time days.</summary>
    public int DefaultLeadTimeDays { get; set; } = 14;

    /// <summary>Gets or sets a value indicating whether is active.</summary>
    public bool IsActive { get; set; } = true;
}
