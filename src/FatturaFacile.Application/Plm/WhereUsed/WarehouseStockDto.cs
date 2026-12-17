// <copyright file="WarehouseStockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>The stock of an affected item.</summary>
public sealed record WarehouseStockDto
{
    /// <summary>Gets the stock record.</summary>
    public Guid StockQuantId { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the item name.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the lot number.</summary>
    public string? LotCode { get; init; }

    /// <summary>Gets a value indicating whether the lot is quarantined.</summary>
    public bool IsQuarantined { get; init; }

    /// <summary>Gets the quantity on hand.</summary>
    public decimal QuantityOnHand { get; init; }

    /// <summary>Gets the reserved quantity.</summary>
    public decimal QuantityReserved { get; init; }

    /// <summary>Gets the free quantity.</summary>
    public decimal QuantityAvailable { get; init; }
}
