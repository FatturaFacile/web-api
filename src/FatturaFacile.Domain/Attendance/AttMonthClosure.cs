// <copyright file="AttMonthClosure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>The monthly closure of an employee: the totals and the payroll-ready payload for the payroll modules.</summary>
public sealed class AttMonthClosure : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month (1 to 12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the labour regime, CH or IT.</summary>
    public string Jurisdiction { get; set; } = AttJurisdictions.Switzerland;

    /// <summary>Gets or sets the totals of the month, as JSON.</summary>
    public string Totals { get; set; } = "{}";

    /// <summary>Gets or sets the payload for the payroll, as JSON.</summary>
    public string PayrollPayload { get; set; } = "{}";

    /// <summary>Gets or sets who closed the month.</summary>
    public Guid? ClosedByUserId { get; set; }

    /// <summary>Gets or sets the instant of the closing, in UTC.</summary>
    public DateTime ClosedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
