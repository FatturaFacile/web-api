// <copyright file="OptimizationViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization views.</summary>
public static class OptimizationViews
{
    /// <summary>Tells whether a value passes an optional filter.</summary>
    /// <param name="wanted">The filter, or none.</param>
    /// <param name="actual">The value.</param>
    /// <returns>True when there is no filter or the value equals it.</returns>
    public static bool Same(string? wanted, string actual) => wanted is null || string.Equals(actual, wanted, StringComparison.Ordinal);

    /// <summary>Runs the policy operation.</summary>
    /// <param name="p">The p.</param>
    /// <returns>The result.</returns>
    public static PolicyDto Policy(OptimizationPolicy p)
    {
        ArgumentNullException.ThrowIfNull(p);
        return new PolicyDto(p.Id, p.WarehouseId, p.AbcCriterion, p.AbcAPct, p.AbcBPct, p.AbcCPct, p.LookbackMonths, p.XyzXMaxCv, p.XyzYMaxCv, p.IntermittentZeroRatio, p.CrostonAlpha, OptimizationPolicyStore.Levels(p), p.ExcessStockDays, p.OrderingCost, p.HoldingCostRatePct, p.ReviewPeriodDays, p.DefaultLeadTimeDays, p.IsActive);
    }

    /// <summary>Runs the classification operation.</summary>
    /// <param name="c">The c.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <returns>The result.</returns>
    public static ClassificationDto Classification(AbcXyzClassification c, IReadOnlyDictionary<Guid, string> warehouses)
    {
        ArgumentNullException.ThrowIfNull(c);
        ArgumentNullException.ThrowIfNull(warehouses);
        var warehouse = c.WarehouseId is { } id ? warehouses.GetValueOrDefault(id) : null;
        return new ClassificationDto(c.Id, c.StockItemId, c.ItemSku, c.ItemName, c.WarehouseId, warehouse, c.AbcClass, c.XyzClass, c.CombinedQuadrant, c.MetricValue, c.CumulativeSharePct, c.MeanDemand, c.StdDevDemand, c.CoefficientOfVariation, c.IsIntermittentCroston, c.CrostonDemandRate, c.TargetServiceLevelPct, c.ZScore, c.StockValue);
    }

    /// <summary>Runs the seasonal operation.</summary>
    /// <param name="s">The s.</param>
    /// <returns>The result.</returns>
    public static SeasonalIndexDto Seasonal(SeasonalIndex s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return new SeasonalIndexDto(s.StockItemId, s.WarehouseId, s.Month, s.SeasonalityIndex, s.HistoricalAvgDemand, s.DeSeasonalizedDemand, s.IsDefault, s.CreatedAt);
    }

    /// <summary>Runs the parameter operation.</summary>
    /// <param name="c">The c.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <returns>The result.</returns>
    public static ParameterDto Parameter(SafetyStockCalculation c, IReadOnlyDictionary<Guid, string> warehouses)
    {
        ArgumentNullException.ThrowIfNull(c);
        ArgumentNullException.ThrowIfNull(warehouses);
        return new ParameterDto(c.Id, c.StockItemId, c.ItemSku, c.ItemName, c.WarehouseId, warehouses.GetValueOrDefault(c.WarehouseId), c.CombinedQuadrant, c.CalculationDate, c.AvgDailyDemand, c.SeasonalDailyDemand, c.DemandStdDev, c.AvgLeadTimeDays, c.LeadTimeStdDevDays, c.TargetServiceLevelPct, c.ZScore, c.SafetyStockQty, c.ReorderPointQty, c.EconomicOrderQuantity, c.AnnualDemand, c.OrderingCost, c.UnitHoldingCost, c.CurrentStockQty, c.NeededQty, c.SuggestedPoQty, c.SuggestedAction, c.IsBelowReorderPoint());
    }

    /// <summary>Runs the transfer operation.</summary>
    /// <param name="s">The s.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <returns>The result.</returns>
    public static TransferSuggestionDto Transfer(TransferSuggestion s, IReadOnlyDictionary<Guid, string> warehouses)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(warehouses);
        return new TransferSuggestionDto(s.Id, s.StockItemId, s.ItemSku, s.ItemName, s.SourceWarehouseId, warehouses.GetValueOrDefault(s.SourceWarehouseId), s.DestinationWarehouseId, warehouses.GetValueOrDefault(s.DestinationWarehouseId), s.SuggestedQty, s.SourceAvailableQty, s.SourceExcessQty, s.DestinationCurrentQty, s.DestinationRop, s.EstimatedTransferCost, s.EstimatedPoSavings, s.Status, s.GeneratedTransferOrderId, s.GeneratedTransferNumber, s.RejectionReason, s.ApprovedAt, s.CreatedAt);
    }

    /// <summary>Runs the matches operation.</summary>
    /// <param name="sku">The sku.</param>
    /// <param name="name">The name.</param>
    /// <param name="search">The search.</param>
    /// <returns>The result.</returns>
    public static bool Matches(string sku, string name, string? search)
    {
        ArgumentNullException.ThrowIfNull(sku);
        ArgumentNullException.ThrowIfNull(name);
        return string.IsNullOrWhiteSpace(search)
            || sku.Contains(search, StringComparison.OrdinalIgnoreCase)
            || name.Contains(search, StringComparison.OrdinalIgnoreCase);
    }
}
