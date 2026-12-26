// <copyright file="PaymentWebhookEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Integrations;

/// <summary>A payment confirmation already processed (Laravel "PaymentWebhookEvent"): the replay protection of the payment webhook.</summary>
public sealed class PaymentWebhookEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest event identifier that is kept.</summary>
    public const int EventIdMaxLength = 200;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the provider name.</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the event at the provider.</summary>
    public string EventId { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
