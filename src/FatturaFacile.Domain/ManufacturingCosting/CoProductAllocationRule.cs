// <copyright file="CoProductAllocationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ManufacturingCosting;

/// <summary>The joint cost allocation rule of one output of a bill of materials.</summary>
public sealed class CoProductAllocationRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the bill of materials.</summary>
    public Guid BomId { get; set; }

    /// <summary>Gets or sets the output item.</summary>
    public Guid ProductItemId { get; set; }

    /// <summary>Gets or sets the output type.</summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>Gets or sets the allocation method.</summary>
    public string AllocationMethod { get; set; } = string.Empty;

    /// <summary>Gets or sets the output quantity per base quantity.</summary>
    public decimal OutputRatioQty { get; set; }

    /// <summary>Gets or sets the unit sales price.</summary>
    public decimal UnitSalesPrice { get; set; }

    /// <summary>Gets or sets the further processing cost per unit.</summary>
    public decimal FurtherProcessingCostUnit { get; set; }

    /// <summary>Gets or sets the selling cost per unit.</summary>
    public decimal SellingCostUnit { get; set; }

    /// <summary>Gets or sets the physical basis per unit.</summary>
    public decimal PhysicalBasisUnit { get; set; }

    /// <summary>Gets or sets the fixed share of the joint cost.</summary>
    public decimal? FixedPercentage { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule applies.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
