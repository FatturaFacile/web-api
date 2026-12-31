// <copyright file="AssociationResource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A court, a room or anything else that can be assigned to a course and booked.</summary>
public sealed class AssociationResource : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the department.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = "room";

    /// <summary>Gets or sets the capacity.</summary>
    public int? Capacity { get; set; }

    /// <summary>Gets or sets a value indicating whether it can be booked.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the version that serialises the bookings of the resource.</summary>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
