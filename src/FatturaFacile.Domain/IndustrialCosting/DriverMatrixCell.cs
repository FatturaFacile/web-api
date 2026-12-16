// <copyright file="DriverMatrixCell.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>How much of a driver a center supplies to another in a period (Laravel "cost_center_driver_matrices").</summary>
public sealed class DriverMatrixCell : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year.</summary>
    public int PeriodYear { get; set; }

    /// <summary>Gets or sets the month.</summary>
    public int PeriodMonth { get; set; }

    /// <summary>Gets or sets the supplying center.</summary>
    public Guid SourceCostCenterId { get; set; }

    /// <summary>Gets or sets the receiving center.</summary>
    public Guid TargetCostCenterId { get; set; }

    /// <summary>Gets or sets the driver.</summary>
    public Guid? DriverId { get; set; }

    /// <summary>Gets or sets the supplied volume.</summary>
    public decimal DriverQuantity { get; set; }

    /// <summary>Gets or sets the fixed percentage, which wins over the volume.</summary>
    public decimal? AllocationPercentage { get; set; }

    /// <summary>Gets or sets a value indicating whether the cell was set by hand.</summary>
    public bool IsOverride { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
