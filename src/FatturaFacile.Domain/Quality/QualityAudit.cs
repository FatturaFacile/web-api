// <copyright file="QualityAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>An internal, process or supplier audit.</summary>
public sealed class QualityAudit : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the scope.</summary>
    public string? Scope { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string AuditType { get; set; } = QualityVocabulary.InternalAudit;

    /// <summary>Gets or sets the planned date.</summary>
    public DateOnly PlannedDate { get; set; }

    /// <summary>Gets or sets the date the audit was started.</summary>
    public DateOnly? PerformedDate { get; set; }

    /// <summary>Gets or sets the lead auditor.</summary>
    public Guid? LeadAuditorId { get; set; }

    /// <summary>Gets or sets the audited area or party.</summary>
    public string? Auditee { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityVocabulary.Planned;

    /// <summary>Gets or sets the closing summary.</summary>
    public string? Summary { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
