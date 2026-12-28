// <copyright file="CommunicationTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>A message template of the company for one code, channel and language (table "communication_templates").</summary>
public sealed class CommunicationTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the language.</summary>
    public string Locale { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the text.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether it is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
