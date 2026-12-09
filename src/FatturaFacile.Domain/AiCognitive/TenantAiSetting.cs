// <copyright file="TenantAiSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// The consent of a tenant to external AI providers (table "tenant_ai_settings" of the Laravel documents module). No row means
/// no consent. This slice only reads it.
/// </summary>
public sealed class TenantAiSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets or sets a value indicating whether the tenant allows hosted providers.</summary>
    public bool ExternalProvidersEnabled { get; set; }

    /// <summary>Gets or sets the person who made the choice.</summary>
    public Guid? ChangedBy { get; set; }

    /// <summary>Gets or sets when the choice was made.</summary>
    public DateTime? ChangedAt { get; set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
