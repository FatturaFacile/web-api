// <copyright file="LmRequestApprovalStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The approval step of a leave request, copied from the chain at submission so that a later change of the chain does not alter the requests in flight.</summary>
public sealed class LmRequestApprovalStep : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the leave request (written by the request routes of leave management).</summary>
    public Guid LeaveRequestId { get; set; }

    /// <summary>Gets or sets the position, from 1.</summary>
    public int StepOrder { get; set; }

    /// <summary>Gets or sets the label.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets who decides.</summary>
    public string ApproverKind { get; set; } = LmApproverKinds.LineManager;

    /// <summary>Gets or sets the role of the approver, for a role step.</summary>
    public string? ApproverRole { get; set; }

    /// <summary>Gets or sets the approver, for a user step or a resolved line manager.</summary>
    public Guid? ApproverUserId { get; set; }

    /// <summary>Gets or sets the decision.</summary>
    public string Decision { get; set; } = LmApprovalDecisions.Pending;

    /// <summary>Gets or sets who decided.</summary>
    public Guid? DecidedByUserId { get; set; }

    /// <summary>Gets or sets the delegator, when a substitute decided.</summary>
    public Guid? OnBehalfOfUserId { get; set; }

    /// <summary>Gets or sets the comment of the decision.</summary>
    public string? Comment { get; set; }

    /// <summary>Gets or sets when the step was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
