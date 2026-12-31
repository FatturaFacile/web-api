// <copyright file="DemandRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>One row of the replenishment grid.</summary>
public sealed record DemandRowDto
{
    /// <summary>Gets the forecast.</summary>
    public Guid ForecastId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the product code.</summary>
    public string Sku { get; init; } = string.Empty;

    /// <summary>Gets the product name.</summary>
    public string ProductName { get; init; } = string.Empty;

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the warehouse name.</summary>
    public string? WarehouseName { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public string PeriodStart { get; init; } = string.Empty;

    /// <summary>Gets the last day of the period.</summary>
    public string PeriodEnd { get; init; } = string.Empty;

    /// <summary>Gets the predicted demand.</summary>
    public decimal PredictedDemandQty { get; init; }

    /// <summary>Gets the lower bound.</summary>
    public decimal ConfidenceLowerBound { get; init; }

    /// <summary>Gets the upper bound.</summary>
    public decimal ConfidenceUpperBound { get; init; }

    /// <summary>Gets the stock on hand.</summary>
    public decimal CurrentStock { get; init; }

    /// <summary>Gets the reorder point in force.</summary>
    public decimal? CurrentReorderPoint { get; init; }

    /// <summary>Gets the safety stock in force.</summary>
    public decimal? CurrentSafetyStock { get; init; }

    /// <summary>Gets the recommended reorder point.</summary>
    public decimal RecommendedReorderPoint { get; init; }

    /// <summary>Gets the recommended safety stock.</summary>
    public decimal RecommendedSafetyStock { get; init; }

    /// <summary>Gets the seasonal factor.</summary>
    public decimal SeasonalityIndex { get; init; }

    /// <summary>Gets the average lead time.</summary>
    public decimal SupplierLeadTimeAvgDays { get; init; }

    /// <summary>Gets the standard deviation of the lead time.</summary>
    public decimal SupplierLeadTimeStdDevDays { get; init; }

    /// <summary>Gets the model.</summary>
    public string Model { get; init; } = string.Empty;

    /// <summary>Gets when the thresholds were applied.</summary>
    public DateTime? AppliedToWmsAt { get; init; }

    /// <summary>Gets the sales of the last 12 months.</summary>
    public IReadOnlyList<MonthlySalesDto> History { get; init; } = [];
}
