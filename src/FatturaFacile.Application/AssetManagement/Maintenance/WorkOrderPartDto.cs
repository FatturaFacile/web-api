// <copyright file="WorkOrderPartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>A spare part issued to a work order; amounts are decimal strings.</summary>
public sealed record WorkOrderPartDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the work order.</summary>
    public Guid WorkOrderId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public string Quantity { get; init; } = string.Empty;

    /// <summary>Gets the unit cost.</summary>
    public string UnitCost { get; init; } = string.Empty;

    /// <summary>Gets the total cost.</summary>
    public string TotalCost { get; init; } = string.Empty;

    /// <summary>Gets the stock movement.</summary>
    public Guid? StockMovementId { get; init; }

    /// <summary>Gets when the part was issued.</summary>
    public DateTime ConsumedAt { get; init; }
}
