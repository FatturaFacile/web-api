// <copyright file="ManufacturingBomCoProduct.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A co-product or by-product of a bill of materials revision.</summary>
public sealed class ManufacturingBomCoProduct : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The co-product type.</summary>
    public const string CoProduct = "co_product";

    /// <summary>The by-product type.</summary>
    public const string ByProduct = "by_product";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the revision.</summary>
    public Guid BomId { get; set; }

    /// <summary>Gets or sets the secondary output item.</summary>
    public Guid ProductItemId { get; set; }

    /// <summary>Gets or sets the output type.</summary>
    public string ProductType { get; set; } = CoProduct;

    /// <summary>Gets or sets the quantity produced per base quantity.</summary>
    public decimal OutputRatioQty { get; set; }

    /// <summary>Gets or sets the share of the production cost, in percent.</summary>
    public decimal CostAllocationPercentage { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
