// <copyright file="ChildcareActivity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>An extracurricular activity on a weekday (table "cc_activities").</summary>
public sealed class ChildcareActivity : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the ISO weekday, 1 (Monday) to 7.</summary>
    public int Weekday { get; set; }

    /// <summary>Gets or sets the start.</summary>
    public TimeOnly StartsAt { get; set; }

    /// <summary>Gets or sets the end.</summary>
    public TimeOnly EndsAt { get; set; }

    /// <summary>Gets or sets the capacity; 0 means no limit.</summary>
    public int Capacity { get; set; }

    /// <summary>Gets or sets the monthly fee.</summary>
    public decimal MonthlyFee { get; set; }

    /// <summary>Gets or sets the tax rate in percent.</summary>
    public decimal TaxRate { get; set; }

    /// <summary>Gets or sets the version, raised when a place is taken.</summary>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
