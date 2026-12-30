// <copyright file="SkuDemandForecast.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Forecasting;

/// <summary>The demand forecast of a product in a warehouse and the replenishment thresholds that follow from it.</summary>
public sealed class SkuDemandForecast : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the forecast.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid WarehouseId { get; set; }

    /// <summary>Gets or sets the first day of the forecast period.</summary>
    public DateOnly ForecastPeriodStart { get; set; }

    /// <summary>Gets or sets the last day of the forecast period.</summary>
    public DateOnly ForecastPeriodEnd { get; set; }

    /// <summary>Gets or sets the predicted demand of the period.</summary>
    public decimal PredictedDemandQty { get; set; }

    /// <summary>Gets or sets the lower bound of the 80% interval.</summary>
    public decimal ConfidenceLowerBound { get; set; }

    /// <summary>Gets or sets the upper bound of the 80% interval.</summary>
    public decimal ConfidenceUpperBound { get; set; }

    /// <summary>Gets or sets the recommended reorder point.</summary>
    public decimal RecommendedReorderPoint { get; set; }

    /// <summary>Gets or sets the recommended safety stock.</summary>
    public decimal RecommendedSafetyStock { get; set; }

    /// <summary>Gets or sets the seasonal factor of the first forecast month.</summary>
    public decimal SeasonalityIndex { get; set; }

    /// <summary>Gets or sets the average supplier lead time in days.</summary>
    public decimal SupplierLeadTimeAvgDays { get; set; }

    /// <summary>Gets or sets the standard deviation of the supplier lead time in days.</summary>
    public decimal SupplierLeadTimeStdDevDays { get; set; }

    /// <summary>Gets or sets the model that won the selection.</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>Gets or sets when the thresholds were written to the warehouse and planning data.</summary>
    public DateTime? AppliedToWmsAt { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
