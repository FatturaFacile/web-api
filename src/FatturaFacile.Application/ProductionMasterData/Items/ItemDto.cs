// <copyright file="ItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>A manufacturing item.</summary>
public sealed record ItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the type.</summary>
    public string ItemType { get; init; } = string.Empty;

    /// <summary>Gets the effective procurement type.</summary>
    public string ProcurementType { get; init; } = string.Empty;

    /// <summary>Gets the inventory item.</summary>
    public Guid? StockItemId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the released bill of materials.</summary>
    public Guid? DefaultBomId { get; init; }

    /// <summary>Gets the released routing.</summary>
    public Guid? DefaultRoutingId { get; init; }

    /// <summary>Gets the default warehouse.</summary>
    public Guid? DefaultWarehouseId { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the standard cost.</summary>
    public decimal StandardCost { get; init; }

    /// <summary>Gets the material cost.</summary>
    public decimal StandardMaterialCost { get; init; }

    /// <summary>Gets the labor cost.</summary>
    public decimal StandardLaborCost { get; init; }

    /// <summary>Gets the overhead cost.</summary>
    public decimal StandardOverheadCost { get; init; }

    /// <summary>Gets the subcontracting cost.</summary>
    public decimal StandardSubcontractCost { get; init; }

    /// <summary>Gets the time of the last rollup.</summary>
    public DateTime? StandardCostRolledUpAt { get; init; }

    /// <summary>Gets the safety stock.</summary>
    public decimal SafetyStock { get; init; }

    /// <summary>Gets the minimum lot size.</summary>
    public decimal MinLotSize { get; init; }

    /// <summary>Gets the maximum lot size.</summary>
    public decimal? MaxLotSize { get; init; }

    /// <summary>Gets the lot size multiple.</summary>
    public decimal? LotSizeMultiple { get; init; }

    /// <summary>Gets the lead time in days.</summary>
    public int LeadTimeDays { get; init; }

    /// <summary>Gets the origin status.</summary>
    public string OriginStatus { get; init; } = string.Empty;

    /// <summary>Gets the ex works price.</summary>
    public decimal ExwPrice { get; init; }

    /// <summary>Gets a value indicating whether the item is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
