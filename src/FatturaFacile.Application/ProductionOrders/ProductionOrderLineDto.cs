// <copyright file="ProductionOrderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>A component line of a production order.</summary>
public sealed record ProductionOrderLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the component.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the issue method.</summary>
    public string IssueMethod { get; init; } = string.Empty;

    /// <summary>Gets the consuming operation sequence.</summary>
    public int? OperationSequence { get; init; }

    /// <summary>Gets the quantity per unit.</summary>
    public decimal QuantityPerUnit { get; init; }

    /// <summary>Gets the required quantity.</summary>
    public decimal RequiredQuantity { get; init; }

    /// <summary>Gets the reserved quantity.</summary>
    public decimal ReservedQuantity { get; init; }

    /// <summary>Gets the issued quantity.</summary>
    public decimal IssuedQuantity { get; init; }

    /// <summary>Gets the quantity still to issue.</summary>
    public decimal OpenQuantity { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the standard unit cost.</summary>
    public decimal StandardUnitCost { get; init; }

    /// <summary>Gets the cost issued.</summary>
    public decimal IssuedCost { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }
}
