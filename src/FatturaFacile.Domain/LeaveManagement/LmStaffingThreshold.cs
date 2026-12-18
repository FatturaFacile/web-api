// <copyright file="LmStaffingThreshold.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The minimum staffing of a department.</summary>
public sealed class LmStaffingThreshold : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the department.</summary>
    public Guid DepartmentId { get; set; }

    /// <summary>Gets or sets the fewest people who must be present.</summary>
    public int MinPresentCount { get; set; }

    /// <summary>Gets or sets the smallest share of the department who must be present, in percent.</summary>
    public decimal MinPresentPercent { get; set; }

    /// <summary>Gets or sets a value indicating whether a request that breaks the minimum is refused.</summary>
    public bool EnforceHardBlock { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? EffectiveFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets a value indicating whether the threshold is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
