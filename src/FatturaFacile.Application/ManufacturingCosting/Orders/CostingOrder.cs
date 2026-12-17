// <copyright file="CostingOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Structure;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A production order as the costing reads it.</summary>
public sealed record CostingOrder
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the order number.</summary>
    public required string Number { get; init; }

    /// <summary>Gets the status: planned, released, in_progress, completed, closed or cancelled.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the produced item.</summary>
    public required Guid ItemId { get; init; }

    /// <summary>Gets the code of the produced item.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the name of the produced item.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the unit of measure.</summary>
    public string UnitOfMeasure { get; init; } = string.Empty;

    /// <summary>Gets the bill of materials of the order.</summary>
    public CostingBom? Bom { get; init; }

    /// <summary>Gets the planned start.</summary>
    public DateOnly PlannedStartDate { get; init; }

    /// <summary>Gets the target quantity.</summary>
    public decimal TargetQuantity { get; init; }

    /// <summary>Gets the completed quantity.</summary>
    public decimal CompletedQuantity { get; init; }

    /// <summary>Gets the scrapped quantity.</summary>
    public decimal ScrappedQuantity { get; init; }

    /// <summary>Gets the standard material cost per unit frozen on the order.</summary>
    public decimal StandardUnitMaterialCost { get; init; }

    /// <summary>Gets the standard labor cost per unit.</summary>
    public decimal StandardUnitLaborCost { get; init; }

    /// <summary>Gets the standard overhead per unit, machine cost included.</summary>
    public decimal StandardUnitOverheadCost { get; init; }

    /// <summary>Gets the standard subcontracting cost per unit.</summary>
    public decimal StandardUnitSubcontractCost { get; init; }

    /// <summary>Gets the material charged.</summary>
    public decimal ActualMaterialCost { get; init; }

    /// <summary>Gets the labor charged.</summary>
    public decimal ActualLaborCost { get; init; }

    /// <summary>Gets the overhead charged.</summary>
    public decimal ActualOverheadCost { get; init; }

    /// <summary>Gets the subcontracting charged.</summary>
    public decimal ActualSubcontractCost { get; init; }

    /// <summary>Gets the value of the output already received out of work in progress.</summary>
    public decimal ReceivedValue { get; init; }

    /// <summary>Gets the component lines.</summary>
    public IReadOnlyList<CostingOrderLine> Lines { get; init; } = [];

    /// <summary>Gets the operations.</summary>
    public IReadOnlyList<CostingOrderOperation> Operations { get; init; } = [];

    /// <summary>Gets the standard unit cost.</summary>
    public decimal StandardUnitCost => StandardUnitMaterialCost + StandardUnitLaborCost + StandardUnitOverheadCost + StandardUnitSubcontractCost;

    /// <summary>Gets the actual cost charged.</summary>
    public decimal ActualCost => ActualMaterialCost + ActualLaborCost + ActualOverheadCost + ActualSubcontractCost;

    /// <summary>Gets the work in progress balance.</summary>
    public decimal WipBalance => ActualCost - ReceivedValue;

    /// <summary>Gets a value indicating whether the order accepts postings.</summary>
    public bool IsOpen => string.Equals(Status, "released", StringComparison.Ordinal) || string.Equals(Status, "in_progress", StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether the order has no costs to settle yet.</summary>
    public bool IsNotStarted => string.Equals(Status, "planned", StringComparison.Ordinal) || string.Equals(Status, "cancelled", StringComparison.Ordinal);
}
