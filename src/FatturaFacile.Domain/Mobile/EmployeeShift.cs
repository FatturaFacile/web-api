// <copyright file="EmployeeShift.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// A planned shift of an employee (table "employee_shifts"), optionally at a work site.
/// </summary>
public sealed class EmployeeShift : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 500;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the work site, when the shift has one.</summary>
    public Guid? WorkSiteId { get; set; }

    /// <summary>Gets or sets when the shift starts (UTC).</summary>
    public DateTime StartsAt { get; set; }

    /// <summary>Gets or sets when the shift ends (UTC).</summary>
    public DateTime EndsAt { get; set; }

    /// <summary>Gets or sets the kind of the shift, one of <see cref="ShiftTypes"/>.</summary>
    public string ShiftType { get; set; } = ShiftTypes.Regular;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
