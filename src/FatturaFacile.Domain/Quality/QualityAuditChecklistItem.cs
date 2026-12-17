// <copyright file="QualityAuditChecklistItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>One requirement of an audit checklist and its result.</summary>
public sealed class QualityAuditChecklistItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the audit.</summary>
    public Guid AuditId { get; set; }

    /// <summary>Gets or sets the position in the checklist.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the clause.</summary>
    public string? Clause { get; set; }

    /// <summary>Gets or sets the requirement.</summary>
    public string Requirement { get; set; } = string.Empty;

    /// <summary>Gets or sets the result.</summary>
    public string Result { get; set; } = QualityVocabulary.Pending;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
