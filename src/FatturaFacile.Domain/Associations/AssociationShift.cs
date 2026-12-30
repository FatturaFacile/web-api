// <copyright file="AssociationShift.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A service shift to be covered by volunteers ("assoc_shifts").</summary>
public sealed class AssociationShift : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the service.</summary>
    public string? Service { get; set; }

    /// <summary>Gets or sets the place.</summary>
    public string? Location { get; set; }

    /// <summary>Gets or sets the start (UTC).</summary>
    public DateTime StartsAt { get; set; }

    /// <summary>Gets or sets the end (UTC).</summary>
    public DateTime EndsAt { get; set; }

    /// <summary>Gets or sets the number of volunteers needed.</summary>
    public int RequiredVolunteers { get; set; } = 1;

    /// <summary>Gets or sets the status ("planned", "cancelled").</summary>
    public string Status { get; set; } = "planned";

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
