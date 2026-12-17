// <copyright file="ProductionCostVarianceBreakdown.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ManufacturingCosting;

/// <summary>The variances of a settled order (scope order) or of one of its lines; a positive amount is unfavorable.</summary>
public sealed class ProductionCostVarianceBreakdown : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the ledger.</summary>
    public Guid CostLedgerId { get; set; }

    /// <summary>Gets or sets the production order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public Guid? MfgItemId { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid? WorkCenterId { get; set; }

    /// <summary>Gets or sets the scope, order or line.</summary>
    public string Scope { get; set; } = string.Empty;

    /// <summary>Gets or sets the line.</summary>
    public string? LineReference { get; set; }

    /// <summary>Gets or sets the label.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets the department.</summary>
    public string? DepartmentCode { get; set; }

    /// <summary>Gets or sets the settlement date.</summary>
    public DateOnly SettledOn { get; set; }

    /// <summary>Gets or sets the standard cost of the output.</summary>
    public decimal StandardCostForOutput { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal ActualCost { get; set; }

    /// <summary>Gets or sets the material usage variance.</summary>
    public decimal MaterialUsageVariance { get; set; }

    /// <summary>Gets or sets the material price variance.</summary>
    public decimal MaterialPriceVariance { get; set; }

    /// <summary>Gets or sets the scrap yield variance.</summary>
    public decimal ScrapYieldVariance { get; set; }

    /// <summary>Gets or sets the labor efficiency variance.</summary>
    public decimal LaborEfficiencyVariance { get; set; }

    /// <summary>Gets or sets the labor rate variance.</summary>
    public decimal LaborRateVariance { get; set; }

    /// <summary>Gets or sets the machine efficiency variance.</summary>
    public decimal MachineEfficiencyVariance { get; set; }

    /// <summary>Gets or sets the machine rate variance.</summary>
    public decimal MachineRateVariance { get; set; }

    /// <summary>Gets or sets the subcontracting variance.</summary>
    public decimal SubcontractingVariance { get; set; }

    /// <summary>Gets or sets the overhead absorption variance.</summary>
    public decimal OverheadAbsorptionVariance { get; set; }

    /// <summary>Gets or sets the total variance.</summary>
    public decimal TotalVariance { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
