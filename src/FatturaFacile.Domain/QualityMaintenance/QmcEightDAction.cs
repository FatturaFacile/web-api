// <copyright file="QmcEightDAction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>An action of an 8D report; corrective and preventive ones are mirrored by a CAPA action of the quality module.</summary>
public sealed class QmcEightDAction : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid EightDId { get; set; }

    /// <summary>Gets or sets the discipline.</summary>
    public int Discipline { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the assignee.</summary>
    public Guid? AssigneeId { get; set; }

    /// <summary>Gets or sets the target date.</summary>
    public DateOnly? TargetDate { get; set; }

    /// <summary>Gets or sets when the action was done.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the evidence document.</summary>
    public Guid? EvidenceDocumentId { get; set; }

    /// <summary>Gets or sets the evidence notes.</summary>
    public string? EvidenceNotes { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "open";

    /// <summary>Gets or sets the mirrored CAPA action.</summary>
    public Guid? CapaActionId { get; set; }

    /// <summary>Gets or sets who added the action.</summary>
    public Guid? CreatedByUserId { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
