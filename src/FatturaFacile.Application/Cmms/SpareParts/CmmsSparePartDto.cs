// <copyright file="CmmsSparePartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Plans;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>A spare part of an asset with its stock.</summary>
public sealed record CmmsSparePartDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset identifier.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset.</summary>
    public CmmsAssetReferenceDto? Asset { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the SKU.</summary>
    public string? Sku { get; init; }

    /// <summary>Gets the product name.</summary>
    public string? ProductName { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the recommended quantity.</summary>
    public decimal RecommendedQuantity { get; init; }

    /// <summary>Gets a value indicating whether the part is critical.</summary>
    public bool IsCritical { get; init; }

    /// <summary>Gets the delivery days.</summary>
    public int LeadTimeDays { get; init; }

    /// <summary>Gets the reorder point.</summary>
    public decimal ReorderPoint { get; init; }

    /// <summary>Gets the minimum stock.</summary>
    public decimal MinStock { get; init; }

    /// <summary>Gets the safety stock.</summary>
    public decimal SafetyStock { get; init; }

    /// <summary>Gets the quantity to order.</summary>
    public decimal ReorderQuantity { get; init; }

    /// <summary>Gets the stock on hand.</summary>
    public decimal OnHand { get; init; }

    /// <summary>Gets the stock state: ok, low or critical.</summary>
    public string Health { get; init; } = string.Empty;

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
