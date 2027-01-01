// <copyright file="DockSchedulingSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The tenant settings of the dock scheduling module.</summary>
public sealed class DockSchedulingSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets or sets the tenant id.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the grace period minutes.</summary>
    public int GracePeriodMinutes { get; set; } = 90;

    /// <summary>Gets or sets the late arrival tolerance minutes.</summary>
    public int LateArrivalToleranceMinutes { get; set; } = 15;

    /// <summary>Gets or sets the booking link ttl hours.</summary>
    public int BookingLinkTtlHours { get; set; } = 72;

    /// <summary>Assign tenant.</summary>
    /// <param name="tenantId">The tenant id.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
