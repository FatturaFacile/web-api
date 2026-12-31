// <copyright file="ChildcareAttendanceCorrection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>A change of an attendance, never altered afterwards (table "cc_attendance_corrections"). Values are stored encrypted.</summary>
public sealed class ChildcareAttendanceCorrection : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the attendance.</summary>
    public Guid AttendanceId { get; set; }

    /// <summary>Gets or sets the field changed.</summary>
    public string Field { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted previous value.</summary>
    public string? OldValueProtected { get; set; }

    /// <summary>Gets or sets the encrypted new value.</summary>
    public string? NewValueProtected { get; set; }

    /// <summary>Gets or sets the reason of the change.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the user who changed the value.</summary>
    public Guid? CorrectedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
