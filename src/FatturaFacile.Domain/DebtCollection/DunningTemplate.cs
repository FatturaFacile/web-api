// <copyright file="DunningTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>
/// The text of a notice per code, language and jurisdiction, the Laravel table "dc_templates". Rows without a tenant are the seeded
/// read-only defaults; a company overrides any of them with a row of its own.
/// </summary>
public sealed class DunningTemplate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Gets the owning tenant, or <see langword="null"/> for a seeded default.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, see <see cref="DunningTemplateCodes"/>.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the language, one of <see cref="DunningTemplateCodes.Locales"/>.</summary>
    public string Locale { get; set; } = DunningTemplateCodes.DefaultLocale;

    /// <summary>Gets or sets the jurisdiction the text is written for, or <see langword="null"/> for any.</summary>
    public string? Jurisdiction { get; set; }

    /// <summary>Gets or sets the subject.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the body, with {{placeholders}}.</summary>
    public string Body { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
