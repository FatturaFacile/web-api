// <copyright file="TechnicalDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Plm;

/// <summary>A technical document (drawing, datasheet, certificate...) of an item, optionally bound to a revision.</summary>
public sealed class TechnicalDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the revision the document belongs to.</summary>
    public Guid? RevisionId { get; set; }

    /// <summary>Gets or sets the code, unique per company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = "drawing";

    /// <summary>Gets or sets the approval status.</summary>
    public string Status { get; set; } = PlmVocabulary.Draft;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the number of the current file version.</summary>
    public int CurrentVersion { get; set; }

    /// <summary>Gets or sets the approver of the last decision.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets the time of the last decision.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the comment of the last decision.</summary>
    public string? DecisionComment { get; set; }

    /// <summary>Gets or sets the audit trail as a JSON list.</summary>
    public string? AuditTrailJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
