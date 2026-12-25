// <copyright file="DssProfitabilityInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Revenue and cost of one entity of a profitability dimension.</summary>
public sealed record DssProfitabilityInput
{
    /// <summary>Gets the entity key.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the entity name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the revenue before discounts.</summary>
    public decimal GrossRevenue { get; init; }

    /// <summary>Gets the discounts.</summary>
    public decimal Discounts { get; init; }

    /// <summary>Gets the cost of goods sold.</summary>
    public decimal Cogs { get; init; }

    /// <summary>Gets the operating expense booked on the entity.</summary>
    public decimal DirectOpex { get; init; }

    /// <summary>Gets the share of the remaining operating expense.</summary>
    public decimal AllocatedOverhead { get; init; }

    /// <summary>Gets the depreciation.</summary>
    public decimal Depreciation { get; init; }

    /// <summary>Gets the average days paid late.</summary>
    public decimal AveragePaymentDelayDays { get; init; }
}
