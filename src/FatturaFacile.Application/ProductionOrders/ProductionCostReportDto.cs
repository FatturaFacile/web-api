// <copyright file="ProductionCostReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Standard against actual cost of an order.</summary>
public sealed record ProductionCostReportDto
{
    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the accounting currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the planned quantity.</summary>
    public decimal TargetQuantity { get; init; }

    /// <summary>Gets the received quantity.</summary>
    public decimal ReceivedQuantity { get; init; }

    /// <summary>Gets the scrapped quantity.</summary>
    public decimal ScrappedQuantity { get; init; }

    /// <summary>Gets the standard unit cost.</summary>
    public decimal StandardUnitCost { get; init; }

    /// <summary>Gets the cost elements.</summary>
    public CostElementsDto? Elements { get; init; }

    /// <summary>Gets the totals.</summary>
    public CostTotalsDto? Totals { get; init; }

    /// <summary>Gets the journal entries of the order.</summary>
    public IReadOnlyList<Guid> JournalEntryIds { get; init; } = [];

    /// <summary>Gets a value indicating whether the variances are settled.</summary>
    public bool IsClosed { get; init; }
}
