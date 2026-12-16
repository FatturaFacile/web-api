// <copyright file="ManufacturingItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A manufactured or purchased item of the production master data.</summary>
public sealed class ManufacturingItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string ItemCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the type, one of <see cref="ManufacturingVocabulary.ItemTypes"/>.</summary>
    public string ItemType { get; set; } = string.Empty;

    /// <summary>Gets or sets the explicit procurement type.</summary>
    public string? ProcurementType { get; set; }

    /// <summary>Gets or sets the inventory item whose stock moves.</summary>
    public Guid? StockItemId { get; set; }

    /// <summary>Gets or sets the product of the inventory item.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the released bill of materials.</summary>
    public Guid? DefaultBomId { get; set; }

    /// <summary>Gets or sets the released routing.</summary>
    public Guid? DefaultRoutingId { get; set; }

    /// <summary>Gets or sets the default warehouse.</summary>
    public Guid? DefaultWarehouseId { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = "PCS";

    /// <summary>Gets or sets the standard unit cost.</summary>
    public decimal StandardCost { get; set; }

    /// <summary>Gets or sets the current unit cost.</summary>
    public decimal CurrentCost { get; set; }

    /// <summary>Gets or sets the material part of the rolled up standard cost.</summary>
    public decimal StandardMaterialCost { get; set; }

    /// <summary>Gets or sets the labor part of the rolled up standard cost.</summary>
    public decimal StandardLaborCost { get; set; }

    /// <summary>Gets or sets the overhead part of the rolled up standard cost.</summary>
    public decimal StandardOverheadCost { get; set; }

    /// <summary>Gets or sets the subcontracting part of the rolled up standard cost.</summary>
    public decimal StandardSubcontractCost { get; set; }

    /// <summary>Gets or sets the time of the last rollup.</summary>
    public DateTime? StandardCostRolledUpAt { get; set; }

    /// <summary>Gets or sets the safety stock.</summary>
    public decimal SafetyStock { get; set; }

    /// <summary>Gets or sets the minimum lot size.</summary>
    public decimal MinLotSize { get; set; } = 1m;

    /// <summary>Gets or sets the maximum lot size.</summary>
    public decimal? MaxLotSize { get; set; }

    /// <summary>Gets or sets the lot size multiple.</summary>
    public decimal? LotSizeMultiple { get; set; }

    /// <summary>Gets or sets the replenishment lead time in days.</summary>
    public int LeadTimeDays { get; set; } = 1;

    /// <summary>Gets or sets the preferential origin status.</summary>
    public string OriginStatus { get; set; } = ManufacturingVocabulary.NonOriginating;

    /// <summary>Gets or sets the ex works price.</summary>
    public decimal ExwPrice { get; set; }

    /// <summary>Gets or sets a value indicating whether the item is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets the procurement type: the explicit one, otherwise buy for raw materials and make for the rest.</summary>
    public string EffectiveProcurementType
    {
        get
        {
            var fallback = string.Equals(ItemType, ManufacturingVocabulary.RawMaterial, StringComparison.Ordinal) ? ManufacturingVocabulary.Buy : ManufacturingVocabulary.Make;
            return string.IsNullOrEmpty(ProcurementType) ? fallback : ProcurementType;
        }
    }

    /// <summary>Gets the unit cost: the sum of the rolled up parts when positive, otherwise the standard cost.</summary>
    public decimal StandardUnitCost
    {
        get
        {
            var breakdown = StandardMaterialCost + StandardLaborCost + StandardOverheadCost + StandardSubcontractCost;
            return breakdown > 0m ? breakdown : StandardCost;
        }
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
