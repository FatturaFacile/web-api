// <copyright file="CrmMdfClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A claim against a market development fund.</summary>
public sealed class CrmMdfClaim : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the fund.</summary>
    public Guid FundId { get; set; }

    /// <summary>Gets or sets the marketing activity.</summary>
    public string Activity { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the day of the activity.</summary>
    public DateOnly? ActivityDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CrmMdfClaimStatuses.Submitted;

    /// <summary>Gets or sets who approved or rejected.</summary>
    public Guid? DecidedByUserId { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the reason of a rejection.</summary>
    public string? DecisionReason { get; set; }

    /// <summary>Gets or sets when it was paid.</summary>
    public DateTime? PaidAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
