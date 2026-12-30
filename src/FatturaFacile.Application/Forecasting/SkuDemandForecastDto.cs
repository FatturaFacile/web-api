// <copyright file="SkuDemandForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>A generated demand forecast.</summary>
public sealed record SkuDemandForecastDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public string ForecastPeriodStart { get; init; } = string.Empty;

    /// <summary>Gets the last day of the period.</summary>
    public string ForecastPeriodEnd { get; init; } = string.Empty;

    /// <summary>Gets the predicted demand.</summary>
    public decimal PredictedDemandQty { get; init; }

    /// <summary>Gets the lower bound.</summary>
    public decimal ConfidenceLowerBound { get; init; }

    /// <summary>Gets the upper bound.</summary>
    public decimal ConfidenceUpperBound { get; init; }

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
}
