// <copyright file="DmsApprovalDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The decision an approver took on a step of a request.</summary>
public sealed class DmsApprovalDecision : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the request.</summary>
    public Guid RequestId { get; set; }

    /// <summary>Gets or sets the position of the step.</summary>
    public int StepPosition { get; set; }

    /// <summary>Gets or sets the name of the step.</summary>
    public string StepName { get; set; } = string.Empty;

    /// <summary>Gets or sets who decided.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets the decision, see <see cref="DmsDecisions"/>.</summary>
    public string Decision { get; set; } = DmsDecisions.Approved;

    /// <summary>Gets or sets the comment.</summary>
    public string? Comment { get; set; }

    /// <summary>Gets or sets when the decision was taken.</summary>
    public DateTime DecidedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
