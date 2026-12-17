// <copyright file="CmmsSparePart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>A catalogue product kept as spare part of an asset, with the thresholds that drive its reorder.</summary>
public sealed class CmmsSparePart : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the catalogue product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the warehouse the stock is read from; all warehouses when absent.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the preferred supplier.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the quantity recommended for one intervention.</summary>
    public decimal RecommendedQuantity { get; set; } = 1m;

    /// <summary>Gets or sets a value indicating whether the asset stops without the part.</summary>
    public bool IsCritical { get; set; }

    /// <summary>Gets or sets the days the supplier takes to deliver.</summary>
    public int LeadTimeDays { get; set; }

    /// <summary>Gets or sets the stock at which the part is reordered.</summary>
    public decimal ReorderPoint { get; set; }

    /// <summary>Gets or sets the minimum stock.</summary>
    public decimal MinStock { get; set; }

    /// <summary>Gets or sets the safety stock.</summary>
    public decimal SafetyStock { get; set; }

    /// <summary>Gets or sets the quantity to order.</summary>
    public decimal ReorderQuantity { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
