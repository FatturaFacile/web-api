// <copyright file="MaterialMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>A material movement of a production order.</summary>
public sealed record MaterialMovementDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the component line.</summary>
    public Guid? ProductionOrderLineId { get; init; }

    /// <summary>Gets the type: issue, backflush or receipt.</summary>
    public string MovementType { get; init; } = string.Empty;

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the value.</summary>
    public decimal TotalCost { get; init; }

    /// <summary>Gets the stock movement.</summary>
    public Guid? StockMovementId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the serial numbers received.</summary>
    public IList<Guid> SerialNumberIds { get; init; } = [];

    /// <summary>Gets the posting date.</summary>
    public DateOnly PostingDate { get; init; }

    /// <summary>Gets the journal entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
