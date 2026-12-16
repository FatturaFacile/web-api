// <copyright file="CostCenterPeriodResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The result of a cost center in a run (Laravel "cost_center_period_results").</summary>
public sealed class CostCenterPeriodResult : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the center.</summary>
    public Guid CostCenterId { get; set; }

    /// <summary>Gets or sets the primary fixed costs.</summary>
    public decimal PrimaryFixedCosts { get; set; }

    /// <summary>Gets or sets the primary variable costs.</summary>
    public decimal PrimaryVariableCosts { get; set; }

    /// <summary>Gets or sets the imputed costs.</summary>
    public decimal KalkulatorischeCosts { get; set; }

    /// <summary>Gets or sets the costs received from other centers.</summary>
    public decimal SecondaryReceivedCosts { get; set; }

    /// <summary>Gets or sets the costs passed to other centers.</summary>
    public decimal SecondaryCededCosts { get; set; }

    /// <summary>Gets or sets the cost left on the center.</summary>
    public decimal TotalAllocatedCost { get; set; }

    /// <summary>Gets or sets the actual hours.</summary>
    public decimal ActualHours { get; set; }

    /// <summary>Gets or sets the standard hours allowed.</summary>
    public decimal StandardHoursAllowed { get; set; }

    /// <summary>Gets or sets the normal capacity in hours.</summary>
    public decimal CapacityNormalHours { get; set; }

    /// <summary>Gets or sets the actual hourly rate.</summary>
    public decimal ActualHourlyRate { get; set; }

    /// <summary>Gets or sets the standard hourly rate.</summary>
    public decimal StandardHourlyRate { get; set; }

    /// <summary>Gets or sets the spending variance.</summary>
    public decimal PriceVariance { get; set; }

    /// <summary>Gets or sets the efficiency variance.</summary>
    public decimal EfficiencyVariance { get; set; }

    /// <summary>Gets or sets the idle capacity variance.</summary>
    public decimal VolumeAbsorptionVariance { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
