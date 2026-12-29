// <copyright file="ChildcareWeeklyPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>The planned weekly attendance of a child from a date on (table "cc_weekly_plans").</summary>
public sealed class ChildcareWeeklyPlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the child.</summary>
    public Guid ChildId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the planned days as JSON, keyed by weekday.</summary>
    public string DaysJson { get; set; } = "{}";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
