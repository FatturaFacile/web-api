// <copyright file="LeaveBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The hours of one leave type of an employee in one year.</summary>
public sealed class LeaveBalance : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the leave type.</summary>
    public Guid LeaveTypeId { get; set; }

    /// <summary>Gets or sets the year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the entitlement granted when the balance was opened.</summary>
    public decimal EntitlementHours { get; set; }

    /// <summary>Gets or sets the hours brought from the previous year.</summary>
    public decimal CarryoverHours { get; set; }

    /// <summary>Gets or sets the accrued hours.</summary>
    public decimal AccruedHours { get; set; }

    /// <summary>Gets or sets the hours of approved requests.</summary>
    public decimal UsedHours { get; set; }

    /// <summary>Gets or sets the hours reserved by pending requests.</summary>
    public decimal PendingHours { get; set; }

    /// <summary>Gets or sets the hours that can still be requested.</summary>
    public decimal AvailableHours { get; set; }

    /// <summary>Gets or sets the moment of the last accrual.</summary>
    public DateTime? LastAccruedAt { get; set; }

    /// <summary>Gets or sets the counter the persistence layer raises on every change, so concurrent changes of the hours fail.</summary>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
