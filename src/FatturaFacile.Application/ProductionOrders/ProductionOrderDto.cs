// <copyright file="ProductionOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>A production order.</summary>
public sealed record ProductionOrderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the produced item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the bill of materials.</summary>
    public Guid BomId { get; init; }

    /// <summary>Gets the routing.</summary>
    public Guid? RoutingId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>Gets the component warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the output warehouse.</summary>
    public Guid? ReceiptWarehouseId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the quantity to produce.</summary>
    public decimal TargetQuantity { get; init; }

    /// <summary>Gets the quantity received.</summary>
    public decimal CompletedQuantity { get; init; }

    /// <summary>Gets the quantity scrapped.</summary>
    public decimal ScrappedQuantity { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the planned start.</summary>
    public DateOnly PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly PlannedEndDate { get; init; }

    /// <summary>Gets the actual start.</summary>
    public DateTime? ActualStartDate { get; init; }

    /// <summary>Gets the actual end.</summary>
    public DateTime? ActualEndDate { get; init; }

    /// <summary>Gets the frozen standard unit cost.</summary>
    public decimal StandardUnitCost { get; init; }

    /// <summary>Gets the total standard cost.</summary>
    public decimal StandardCostTotal { get; init; }

    /// <summary>Gets the material charged.</summary>
    public decimal ActualMaterialCost { get; init; }

    /// <summary>Gets the labour charged.</summary>
    public decimal ActualLaborCost { get; init; }

    /// <summary>Gets the overhead charged.</summary>
    public decimal ActualOverheadCost { get; init; }

    /// <summary>Gets the subcontracting charged.</summary>
    public decimal ActualSubcontractCost { get; init; }

    /// <summary>Gets the value received out of work in progress.</summary>
    public decimal ReceivedValue { get; init; }

    /// <summary>Gets the work in progress balance, zero once closed.</summary>
    public decimal WipBalance { get; init; }

    /// <summary>Gets the actual cost at the close.</summary>
    public decimal ActualCostTotal { get; init; }

    /// <summary>Gets the settled variance.</summary>
    public decimal VarianceTotal { get; init; }

    /// <summary>Gets the material variance.</summary>
    public decimal MaterialVariance { get; init; }

    /// <summary>Gets the labour variance.</summary>
    public decimal LaborVariance { get; init; }

    /// <summary>Gets the overhead variance.</summary>
    public decimal OverheadVariance { get; init; }

    /// <summary>Gets the subcontracting variance.</summary>
    public decimal SubcontractVariance { get; init; }

    /// <summary>Gets the variance journal entry.</summary>
    public Guid? VarianceJournalEntryId { get; init; }

    /// <summary>Gets the release instant.</summary>
    public DateTime? ReleasedAt { get; init; }

    /// <summary>Gets the close instant.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the component lines, not in lists.</summary>
    public IReadOnlyList<ProductionOrderLineDto>? Lines { get; init; }

    /// <summary>Gets the operations, not in lists.</summary>
    public IReadOnlyList<ProductionOrderOperationDto>? Operations { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
