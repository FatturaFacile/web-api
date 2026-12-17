// <copyright file="QualityAuditFinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A finding of an audit, linked to the non-conformity it raised.</summary>
public sealed class QualityAuditFinding : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the audit.</summary>
    public Guid AuditId { get; set; }

    /// <summary>Gets or sets the checklist item.</summary>
    public Guid? ChecklistItemId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the classification.</summary>
    public string Classification { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the non-conformity raised by the finding.</summary>
    public Guid? NonconformityId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityVocabulary.Open;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
