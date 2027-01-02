// <copyright file="AssociationShiftAvailability.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>Whether a volunteer is available for a shift ("assoc_shift_availabilities").</summary>
public sealed class AssociationShiftAvailability : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the shift.</summary>
    public Guid ShiftId { get; set; }

    /// <summary>Gets or sets the volunteer.</summary>
    public Guid VolunteerId { get; set; }

    /// <summary>Gets or sets a value indicating whether the volunteer is available.</summary>
    public bool IsAvailable { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
