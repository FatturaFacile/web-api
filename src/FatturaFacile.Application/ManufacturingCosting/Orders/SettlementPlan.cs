// <copyright file="SettlementPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>What the settlement of an order does.</summary>
public sealed record SettlementPlan
{
    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the order number.</summary>
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the effective valuation method.</summary>
    public string ValuationMethod { get; init; } = string.Empty;

    /// <summary>Gets the requested valuation method.</summary>
    public string RequestedMethod { get; init; } = string.Empty;

    /// <summary>Gets the output quantity.</summary>
    public decimal OutputQuantity { get; init; }

    /// <summary>Gets the target quantity.</summary>
    public decimal TargetQuantity { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public SettlementActual? Actual { get; init; }

    /// <summary>Gets the standard cost of the output.</summary>
    public decimal StandardForOutput { get; init; }

    /// <summary>Gets the value already received.</summary>
    public decimal ReceivedValue { get; init; }

    /// <summary>Gets the work in progress before the settlement.</summary>
    public decimal WipBefore { get; init; }

    /// <summary>Gets the work in progress after the co-products.</summary>
    public decimal ResidualAfterCoProducts { get; init; }

    /// <summary>Gets the actual unit cost.</summary>
    public decimal ActualUnitCost { get; init; }

    /// <summary>Gets the standard unit cost.</summary>
    public decimal StandardUnitCost { get; init; }

    /// <summary>Gets the value of the finished goods.</summary>
    public decimal FinishedGoodsValue { get; init; }

    /// <summary>Gets the total variance.</summary>
    public decimal TotalVariance { get; init; }

    /// <summary>Gets the co-products.</summary>
    public IReadOnlyList<CoProductShare> CoProducts { get; init; } = [];

    /// <summary>Gets the variance lines.</summary>
    public IReadOnlyList<VarianceLine> VarianceLines { get; init; } = [];

    /// <summary>Gets the variance totals.</summary>
    public VarianceLine? VarianceTotals { get; init; }

    /// <summary>Gets a value indicating whether standard plus variances equals actual.</summary>
    public bool IdentityHolds { get; init; }

    /// <summary>Gets the ledger.</summary>
    public Guid? LedgerId { get; init; }

    /// <summary>Gets the journal entry of the settlement.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets a value indicating whether nothing was posted.</summary>
    public bool Preview { get; init; }
}
