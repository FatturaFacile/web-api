// <copyright file="DmsApprovalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>A document sent through an approval template.</summary>
public sealed class DmsApprovalRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the version of the document under approval.</summary>
    public Guid? DocumentVersionId { get; set; }

    /// <summary>Gets or sets the template.</summary>
    public Guid? TemplateId { get; set; }

    /// <summary>Gets or sets the name of the template when the request was made.</summary>
    public string TemplateName { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, see <see cref="DmsApprovalStatuses"/>.</summary>
    public string Status { get; set; } = DmsApprovalStatuses.Pending;

    /// <summary>Gets or sets the position of the step that waits for a decision.</summary>
    public int CurrentStep { get; set; } = 1;

    /// <summary>Gets or sets the number of steps of the route.</summary>
    public int TotalSteps { get; set; }

    /// <summary>Gets or sets who asked for the approval.</summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>Gets or sets the note of the requester.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets when the request was decided or cancelled.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the instance of the workflow engine that mirrors the request.</summary>
    public Guid? WorkflowInstanceId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
