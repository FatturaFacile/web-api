// <copyright file="LeaveAccrualPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>How a leave type accrues, optionally only for one employment type.</summary>
public sealed class LeaveAccrualPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the leave type.</summary>
    public Guid LeaveTypeId { get; set; }

    /// <summary>Gets or sets the code, unique within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the employment type the policy is limited to.</summary>
    public string? EmploymentType { get; set; }

    /// <summary>Gets or sets the yearly entitlement in hours.</summary>
    public decimal AnnualEntitlementHours { get; set; }

    /// <summary>Gets or sets the accrual frequency, monthly or yearly.</summary>
    public string AccrualFrequency { get; set; } = LeaveAccrualFrequencies.Monthly;

    /// <summary>Gets or sets a value indicating whether the entitlement follows the full-time equivalent ratio.</summary>
    public bool ProrateByFte { get; set; } = true;

    /// <summary>Gets or sets the highest available balance the accrual may reach.</summary>
    public decimal? MaxBalanceHours { get; set; }

    /// <summary>Gets or sets the most hours that may pass to the next year.</summary>
    public decimal? MaxCarryoverHours { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the policy is applied.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets where the entitlement comes from (contract clause, agreement, law).</summary>
    public string? SourceReference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
