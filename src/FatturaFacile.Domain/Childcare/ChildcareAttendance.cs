// <copyright file="ChildcareAttendance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>The attendance of a child on a day (table "cc_attendances"). The temperature is stored encrypted.</summary>
public sealed class ChildcareAttendance : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the child.</summary>
    public Guid ChildId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly Date { get; set; }

    /// <summary>Gets or sets the status (see <see cref="ChildcareAttendanceStatuses"/>).</summary>
    public string Status { get; set; } = ChildcareAttendanceStatuses.Present;

    /// <summary>Gets or sets the reason of an absence.</summary>
    public string? AbsenceReason { get; set; }

    /// <summary>Gets or sets when the child arrived (UTC).</summary>
    public DateTime? CheckInAt { get; set; }

    /// <summary>Gets or sets when the child left (UTC).</summary>
    public DateTime? CheckOutAt { get; set; }

    /// <summary>Gets or sets the user who checked the child in.</summary>
    public Guid? CheckedInBy { get; set; }

    /// <summary>Gets or sets the user who checked the child out.</summary>
    public Guid? CheckedOutBy { get; set; }

    /// <summary>Gets or sets the reference person who picked the child up.</summary>
    public Guid? PickedUpBy { get; set; }

    /// <summary>Gets or sets the encrypted temperature.</summary>
    public string? TemperatureProtected { get; set; }

    /// <summary>Gets or sets the version, raised on each change.</summary>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
