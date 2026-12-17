// <copyright file="SubcontractOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>A subcontract order.</summary>
public sealed record SubcontractOrderDto
{
    /// <summary>Gets the subcontract order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string SubcontractNumber { get; init; } = string.Empty;

    /// <summary>Gets the production order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the operation.</summary>
    public Guid ProductionOrderOperationId { get; init; }

    /// <summary>Gets the subcontractor.</summary>
    public Guid SubcontractorContactId { get; init; }

    /// <summary>Gets the source warehouse.</summary>
    public Guid SourceWarehouseId { get; init; }

    /// <summary>Gets the warehouse of the subcontractor.</summary>
    public Guid SubcontractWarehouseId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the quantity to process.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the good quantity received.</summary>
    public decimal ReceivedQuantity { get; init; }

    /// <summary>Gets the scrapped quantity.</summary>
    public decimal ScrappedQuantity { get; init; }

    /// <summary>Gets the agreed unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the service cost accrued.</summary>
    public decimal TotalCost { get; init; }

    /// <summary>Gets when the components were sent.</summary>
    public DateTime SentAt { get; init; }

    /// <summary>Gets the last receipt.</summary>
    public DateTime? ReceivedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the components.</summary>
    public IReadOnlyList<SubcontractLineDto> Lines { get; init; } = [];
}
