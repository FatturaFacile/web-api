// <copyright file="ApportionmentSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// A step-down schedule of the analytical accounting (Mod 018): the ordered cascade of sending centers, each with the driver that
/// splits its cost over the receivers. The Laravel table "apportionment_schedules".
/// </summary>
public sealed class ApportionmentSchedule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name, unique among the schedules of the tenant.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets a value indicating whether the schedule can be used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
