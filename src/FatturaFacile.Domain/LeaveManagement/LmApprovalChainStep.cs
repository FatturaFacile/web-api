// <copyright file="LmApprovalChainStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>One step of an approval chain.</summary>
public sealed class LmApprovalChainStep : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the chain.</summary>
    public Guid ChainId { get; set; }

    /// <summary>Gets or sets the position, from 1.</summary>
    public int StepOrder { get; set; }

    /// <summary>Gets or sets the label.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets who decides.</summary>
    public string ApproverKind { get; set; } = LmApproverKinds.LineManager;

    /// <summary>Gets or sets the role of the approver, for a role step.</summary>
    public string? ApproverRole { get; set; }

    /// <summary>Gets or sets the approver, for a user step.</summary>
    public Guid? ApproverUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
