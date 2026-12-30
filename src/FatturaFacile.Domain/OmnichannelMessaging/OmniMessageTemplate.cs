// <copyright file="OmniMessageTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>A message template of one account and language (table "omni_message_templates"). The body keeps {{1}}, {{2}} placeholders.</summary>
public sealed class OmniMessageTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the account.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the code, unique per account and language.</summary>
    public string TemplateCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name the provider approved the template under.</summary>
    public string? ExternalTemplateName { get; set; }

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the locale.</summary>
    public string LocaleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the header media type.</summary>
    public string HeaderMediaType { get; set; } = OmniHeaderMediaTypes.None;

    /// <summary>Gets or sets the body.</summary>
    public string BodyText { get; set; } = string.Empty;

    /// <summary>Gets or sets the placeholder schema as JSON.</summary>
    public string? PlaceholdersJson { get; set; }

    /// <summary>Gets or sets the buttons as JSON.</summary>
    public string? ButtonsJson { get; set; }

    /// <summary>Gets or sets the approval status.</summary>
    public string ApprovalStatus { get; set; } = OmniApprovalStatuses.Draft;

    /// <summary>Gets or sets a value indicating whether the template is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
