// <copyright file="OmniWebhookReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>A verified provider callback already applied, so that a repeated or replayed one changes nothing.</summary>
public sealed class OmniWebhookReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the account that was called.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the SHA-256 of the body.</summary>
    public string Fingerprint { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
