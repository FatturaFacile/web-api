// <copyright file="PayrollShortTimeClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The monthly claim of the compensation of a short-time work case.</summary>
public sealed class PayrollShortTimeClaim : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the case.</summary>
    public Guid CaseId { get; set; }

    /// <summary>Gets or sets the calendar year of the claim.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month of the claim (1-12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the status (see <see cref="PayrollShortTimeClaimStatuses"/>).</summary>
    public string Status { get; set; } = PayrollShortTimeClaimStatuses.Calculated;

    /// <summary>Gets or sets the hours of work lost by the employees who consented.</summary>
    public decimal TotalLostHours { get; set; }

    /// <summary>Gets or sets the compensation of the claim.</summary>
    public decimal TotalCompensation { get; set; }

    /// <summary>Gets or sets when the compensation was applied to the payroll.</summary>
    public DateTime? AppliedAt { get; set; }

    /// <summary>Gets or sets when the claim was submitted to the authority.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the compensation paid out by the authority.</summary>
    public decimal? ReimbursedAmount { get; set; }

    /// <summary>Gets or sets the date the authority paid the compensation.</summary>
    public DateOnly? ReimbursedOn { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
