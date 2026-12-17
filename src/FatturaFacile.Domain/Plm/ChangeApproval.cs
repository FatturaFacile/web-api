// <copyright file="ChangeApproval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Plm;

/// <summary>A sequential approval step or, with a department, a departmental sign-off of a change order.</summary>
public sealed class ChangeApproval : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the change order.</summary>
    public Guid ChangeOrderId { get; set; }

    /// <summary>Gets or sets the approver.</summary>
    public Guid ApproverId { get; set; }

    /// <summary>Gets or sets the position in the flow.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ChangeOrderVocabulary.StepPending;

    /// <summary>Gets or sets the department of a sign-off.</summary>
    public string? Department { get; set; }

    /// <summary>Gets or sets the role declared by the actor.</summary>
    public string? ActorRole { get; set; }

    /// <summary>Gets or sets the SHA-256 fingerprint of the decision.</summary>
    public string? SignOffHash { get; set; }

    /// <summary>Gets or sets the time of the decision.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the comment.</summary>
    public string? Comment { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
