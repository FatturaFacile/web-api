// <copyright file="AllocationDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// An allocation driver of the management accounting (Mod 018): the numeric key (area, headcount, machine hours, revenue, fixed
/// percentages or a custom key) that apportionment steps use to split a cost center over its targets. The Laravel table
/// "analytical_allocation_drivers".
/// </summary>
public sealed class AllocationDriver : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the driver type (AREA_SQM, HEADCOUNT_FTE, MACHINE_HOURS, REVENUE_VOLUME, FIXED_PERCENTAGE or CUSTOM).</summary>
    public string DriverType { get; set; } = "CUSTOM";

    /// <summary>Gets or sets the unit of measure.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets a value indicating whether the driver is one of the system drivers every company starts with.</summary>
    public bool IsSystem { get; set; }

    /// <summary>Gets or sets a value indicating whether the driver can be used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
