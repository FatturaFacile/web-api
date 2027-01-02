// <copyright file="AssociationShiftAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A volunteer on a shift ("assoc_shift_assignments").</summary>
public sealed class AssociationShiftAssignment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the shift.</summary>
    public Guid ShiftId { get; set; }

    /// <summary>Gets or sets the volunteer.</summary>
    public Guid VolunteerId { get; set; }

    /// <summary>Gets or sets the status: assigned, substitution_requested or replaced.</summary>
    public string Status { get; set; } = "assigned";

    /// <summary>Gets or sets the assignment that took the place of this one.</summary>
    public Guid? ReplacedById { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
