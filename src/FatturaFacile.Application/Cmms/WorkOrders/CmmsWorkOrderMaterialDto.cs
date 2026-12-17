// <copyright file="CmmsWorkOrderMaterialDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>A spare part of a work order.</summary>
public sealed record CmmsWorkOrderMaterialDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the product code.</summary>
    public string? Sku { get; init; }

    /// <summary>Gets the product name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the planned quantity.</summary>
    public decimal QuantityPlanned { get; init; }

    /// <summary>Gets the consumed quantity.</summary>
    public decimal QuantityConsumed { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets when it was last consumed.</summary>
    public DateTime? ConsumedAt { get; init; }
}
