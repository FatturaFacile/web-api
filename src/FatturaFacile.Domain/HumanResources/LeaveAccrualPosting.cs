// <copyright file="LeaveAccrualPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>One accrual written on a balance for a period; a period is accrued once.</summary>
public sealed class LeaveAccrualPosting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the balance.</summary>
    public Guid LeaveBalanceId { get; set; }

    /// <summary>Gets or sets the policy applied, if any.</summary>
    public Guid? AccrualPolicyId { get; set; }

    /// <summary>Gets or sets the period: "yyyy-MM", or "yyyy-YR" for a yearly grant.</summary>
    public string Period { get; set; } = string.Empty;

    /// <summary>Gets or sets the hours added.</summary>
    public decimal Hours { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
