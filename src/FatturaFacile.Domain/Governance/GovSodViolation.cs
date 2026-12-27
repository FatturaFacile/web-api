// <copyright file="GovSodViolation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>A member who holds two conflicting duties (table "gov_sod_violations").</summary>
public sealed class GovSodViolation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the rule.</summary>
    public Guid RuleId { get; set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the duty of group A that is held.</summary>
    public string DutyA { get; set; } = string.Empty;

    /// <summary>Gets or sets the duty of group B that is held.</summary>
    public string DutyB { get; set; } = string.Empty;

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = GovSodViolationStatuses.Open;

    /// <summary>Gets or sets when it was first found.</summary>
    public DateTime DetectedAt { get; set; }

    /// <summary>Gets or sets when it disappeared.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets the exception that covers it.</summary>
    public Guid? ExceptionId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
