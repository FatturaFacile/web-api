// <copyright file="AssociationAreaPresence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Tracks a member currently inside an access area ("assoc_area_presences").
/// </summary>
public sealed class AssociationAreaPresence : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the access area identifier.</summary>
    public Guid AreaId { get; set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets when the member entered the area.</summary>
    public DateTime EnteredAt { get; set; }

    /// <summary>Gets or sets when the member left the area, or <see langword="null"/> if still inside.</summary>
    public DateTime? LeftAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
