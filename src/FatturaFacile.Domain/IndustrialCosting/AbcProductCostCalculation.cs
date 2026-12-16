// <copyright file="AbcProductCostCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The activity based cost of a batch.</summary>
public sealed class AbcProductCostCalculation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the allocation run.</summary>
    public Guid? RunId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the production order.</summary>
    public Guid? ProductionOrderId { get; set; }

    /// <summary>Gets or sets the lot.</summary>
    public string? LotNumber { get; set; }

    /// <summary>Gets or sets the product family.</summary>
    public string? ProductFamily { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the accounting standard.</summary>
    public string ValuationStrategy { get; set; } = AccountingStandards.SwissBabFer;

    /// <summary>Gets or sets the quantity of the batch.</summary>
    public decimal BatchQuantity { get; set; }

    /// <summary>Gets or sets the direct material.</summary>
    public decimal DirectMaterialCost { get; set; }

    /// <summary>Gets or sets the direct labor.</summary>
    public decimal DirectLaborCost { get; set; }

    /// <summary>Gets or sets the direct machine cost.</summary>
    public decimal DirectMachineCost { get; set; }

    /// <summary>Gets or sets the activity costs as JSON.</summary>
    public string? IndirectActivitiesJson { get; set; }

    /// <summary>Gets or sets the inventory (industrial) cost.</summary>
    public decimal TotalIndustrialCost { get; set; }

    /// <summary>Gets or sets the commercial and administrative overhead.</summary>
    public decimal CommercialAdminOverheadCost { get; set; }

    /// <summary>Gets or sets the full cost.</summary>
    public decimal FullCommercialCost { get; set; }

    /// <summary>Gets or sets the industrial cost per unit.</summary>
    public decimal UnitIndustrialCost { get; set; }

    /// <summary>Gets or sets the full cost per unit.</summary>
    public decimal UnitFullCost { get; set; }

    /// <summary>Gets or sets the cost per unit with a volume based overhead.</summary>
    public decimal TraditionalUnitCost { get; set; }

    /// <summary>Gets or sets the selling price per unit.</summary>
    public decimal SellingPrice { get; set; }

    /// <summary>Gets or sets the margin after material and labor.</summary>
    public decimal ContributionMargin1 { get; set; }

    /// <summary>Gets or sets the margin after the machine cost.</summary>
    public decimal ContributionMargin2 { get; set; }

    /// <summary>Gets or sets the margin after the activity costs.</summary>
    public decimal ContributionMargin3 { get; set; }

    /// <summary>Gets or sets a value indicating whether the batch erodes the margin.</summary>
    public bool IsLowVolumeMarginErosion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
