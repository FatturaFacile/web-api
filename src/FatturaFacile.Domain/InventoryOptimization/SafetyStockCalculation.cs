// <copyright file="SafetyStockCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The safety stock calculation.</summary>
public sealed class SafetyStockCalculation : OptimizationRecord
{
    /// <summary>Gets or sets the stock item id.</summary>
    public Guid StockItemId { get; set; }

    /// <summary>Gets or sets the item sku.</summary>
    public string ItemSku { get; set; } = string.Empty;

    /// <summary>Gets or sets the item name.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Gets or sets the warehouse id.</summary>
    public Guid WarehouseId { get; set; }

    /// <summary>Gets or sets the calculation date.</summary>
    public DateOnly CalculationDate { get; set; }

    /// <summary>Gets or sets the combined quadrant.</summary>
    public string CombinedQuadrant { get; set; } = "CZ";

    /// <summary>Gets or sets the avg daily demand.</summary>
    public double AvgDailyDemand { get; set; }

    /// <summary>Gets or sets the seasonal daily demand.</summary>
    public double SeasonalDailyDemand { get; set; }

    /// <summary>Gets or sets the demand std dev.</summary>
    public double DemandStdDev { get; set; }

    /// <summary>Gets or sets the avg lead time days.</summary>
    public double AvgLeadTimeDays { get; set; }

    /// <summary>Gets or sets the lead time std dev days.</summary>
    public double LeadTimeStdDevDays { get; set; }

    /// <summary>Gets or sets the lead time source.</summary>
    public string LeadTimeSource { get; set; } = "policy";

    /// <summary>Gets or sets the lead time sample size.</summary>
    public int LeadTimeSampleSize { get; set; }

    /// <summary>Gets or sets the target service level pct.</summary>
    public double TargetServiceLevelPct { get; set; }

    /// <summary>Gets or sets the z score.</summary>
    public double ZScore { get; set; }

    /// <summary>Gets or sets the safety stock qty.</summary>
    public decimal SafetyStockQty { get; set; }

    /// <summary>Gets or sets the reorder point qty.</summary>
    public decimal ReorderPointQty { get; set; }

    /// <summary>Gets or sets the economic order quantity.</summary>
    public decimal EconomicOrderQuantity { get; set; }

    /// <summary>Gets or sets the annual demand.</summary>
    public decimal AnnualDemand { get; set; }

    /// <summary>Gets or sets the ordering cost.</summary>
    public decimal OrderingCost { get; set; }

    /// <summary>Gets or sets the unit holding cost.</summary>
    public decimal UnitHoldingCost { get; set; }

    /// <summary>Gets or sets the unit cost.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the current stock qty.</summary>
    public decimal CurrentStockQty { get; set; }

    /// <summary>Gets or sets the available stock qty.</summary>
    public decimal AvailableStockQty { get; set; }

    /// <summary>Gets or sets the needed qty.</summary>
    public decimal NeededQty { get; set; }

    /// <summary>Gets or sets the suggested po qty.</summary>
    public decimal SuggestedPoQty { get; set; }

    /// <summary>Gets or sets the suggested action.</summary>
    public string SuggestedAction { get; set; } = OptimizationVocabulary.ActionOk;

    /// <summary>Runs the is below reorder point operation.</summary>
    /// <returns>The result.</returns>
    public bool IsBelowReorderPoint() => ReorderPointQty > 0m && AvailableStockQty <= ReorderPointQty;
}
