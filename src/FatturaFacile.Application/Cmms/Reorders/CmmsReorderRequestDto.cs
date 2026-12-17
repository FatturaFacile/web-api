// <copyright file="CmmsReorderRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>A reorder request.</summary>
public sealed record CmmsReorderRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the spare part.</summary>
    public Guid SparePartId { get; init; }

    /// <summary>Gets the product identifier.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the product.</summary>
    public CmmsReorderProductDto? Product { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the trigger: work_order, threshold or manual.</summary>
    public string Trigger { get; init; } = string.Empty;

    /// <summary>Gets the work order.</summary>
    public Guid? WorkOrderId { get; init; }

    /// <summary>Gets the purchase requisition.</summary>
    public Guid? PurchaseRequisitionId { get; init; }

    /// <summary>Gets who asked.</summary>
    public Guid? RequestedBy { get; init; }

    /// <summary>Gets who decided.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets the time of the decision.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
