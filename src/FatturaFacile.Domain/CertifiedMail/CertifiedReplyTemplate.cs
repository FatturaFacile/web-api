// <copyright file="CertifiedReplyTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// A pre-approved answer to an act. System templates have no company: every company reads them, nobody changes them.
/// </summary>
public sealed class CertifiedReplyTemplate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique per language.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction, IT or CH.</summary>
    public string Jurisdiction { get; set; } = CertifiedMailVocabulary.Italy;

    /// <summary>Gets or sets the language: it, de, fr or en.</summary>
    public string Locale { get; set; } = "it";

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject with its placeholders.</summary>
    public string SubjectTemplate { get; set; } = string.Empty;

    /// <summary>Gets or sets the body with its placeholders.</summary>
    public string BodyTemplate { get; set; } = string.Empty;

    /// <summary>Gets or sets the act categories the template answers, a JSON array.</summary>
    public string ApplicableCategories { get; set; } = "[]";

    /// <summary>Gets or sets a value indicating whether the template is offered.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the template is a system one.</summary>
    public bool IsSystem { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
