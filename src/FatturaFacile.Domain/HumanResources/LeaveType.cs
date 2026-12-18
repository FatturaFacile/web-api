// <copyright file="LeaveType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A kind of absence of the tenant and its yearly rules, entered by the company.</summary>
public sealed class LeaveType : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the category, see <see cref="LeaveCategories"/>.</summary>
    public string Category { get; set; } = "vacation";

    /// <summary>Gets or sets a value indicating whether the absence is paid.</summary>
    public bool IsPaid { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a request waits for a decision.</summary>
    public bool RequiresApproval { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a certificate is expected.</summary>
    public bool RequiresAttachment { get; set; }

    /// <summary>Gets or sets the yearly entitlement in hours.</summary>
    public decimal AnnualEntitlementHours { get; set; } = 160m;

    /// <summary>Gets or sets the accrual frequency, see <see cref="LeaveAccrualFrequencies"/>.</summary>
    public string AccrualFrequency { get; set; } = LeaveAccrualFrequencies.Monthly;

    /// <summary>Gets or sets the most hours that may pass to the next year.</summary>
    public decimal MaxCarryoverHours { get; set; } = 80m;

    /// <summary>Gets or sets a value indicating whether the type is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
