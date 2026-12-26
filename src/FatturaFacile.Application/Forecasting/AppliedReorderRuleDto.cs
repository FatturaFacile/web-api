// <copyright file="AppliedReorderRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The thresholds written for a forecast.</summary>
public sealed record AppliedReorderRuleDto
{
    /// <summary>Gets the forecast.</summary>
    public Guid ForecastId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the reorder point.</summary>
    public decimal ReorderPoint { get; init; }

    /// <summary>Gets the safety stock.</summary>
    public decimal SafetyStock { get; init; }

    /// <summary>Gets the reorder rule.</summary>
    public Guid ReorderRuleId { get; init; }

    /// <summary>Gets the manufacturing items whose safety stock was updated.</summary>
    public int PlanningItemsUpdated { get; init; }
}
