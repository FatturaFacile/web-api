// <copyright file="NotificationEmailTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The e-mail of an event in one language (table "notification_email_templates"). Rows without a company are the read-only
/// defaults; a company changes its own copy.
/// </summary>
public sealed class NotificationEmailTemplate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the event.</summary>
    public string EventKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the language.</summary>
    public string Locale { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject, with {{ variable }} placeholders.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the HTML body.</summary>
    public string BodyHtml { get; set; } = string.Empty;

    /// <summary>Gets or sets the plain text body.</summary>
    public string? BodyText { get; set; }

    /// <summary>Gets or sets a value indicating whether it is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
