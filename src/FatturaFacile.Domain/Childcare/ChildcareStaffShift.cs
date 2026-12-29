// <copyright file="ChildcareStaffShift.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>Hours worked by a member of the staff on a day (table "cc_staff_shifts").</summary>
public sealed class ChildcareStaffShift : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the staff member.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the group.</summary>
    public Guid? GroupId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly Date { get; set; }

    /// <summary>Gets or sets the start.</summary>
    public TimeOnly StartsAt { get; set; }

    /// <summary>Gets or sets the end.</summary>
    public TimeOnly EndsAt { get; set; }

    /// <summary>Gets or sets the unpaid break in minutes.</summary>
    public int BreakMinutes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
