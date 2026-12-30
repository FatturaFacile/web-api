// <copyright file="WorkflowApprovalDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>A recorded decision on a step.</summary>
public sealed class WorkflowApprovalDecision : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the instance.</summary>
    public Guid WorkflowInstanceId { get; set; }

    /// <summary>Gets or sets the step.</summary>
    public Guid WorkflowInstanceStepId { get; set; }

    /// <summary>Gets or sets the user who decided.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the user in whose name the decision was taken.</summary>
    public Guid EffectiveUserId { get; set; }

    /// <summary>Gets or sets the decision.</summary>
    public string Decision { get; set; } = string.Empty;

    /// <summary>Gets or sets the comment.</summary>
    public string? Comment { get; set; }

    /// <summary>Gets or sets the client address.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets the client agent.</summary>
    public string? UserAgent { get; set; }

    /// <summary>Gets or sets the signature payload, as JSON.</summary>
    public string? SignaturePayloadJson { get; set; }

    /// <summary>Gets or sets how the decision was taken; null means in the application.</summary>
    public string? Channel { get; set; }

    /// <summary>Gets or sets the decision time.</summary>
    public DateTime DecidedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
