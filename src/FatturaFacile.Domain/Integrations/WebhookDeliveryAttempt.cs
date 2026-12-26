// <copyright file="WebhookDeliveryAttempt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Integrations;

/// <summary>One HTTP attempt of a delivery: what the receiver answered and how long it took.</summary>
public sealed class WebhookDeliveryAttempt : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the delivery.</summary>
    public Guid WebhookDeliveryId { get; set; }

    /// <summary>Gets or sets the number of the attempt.</summary>
    public int AttemptNumber { get; set; }

    /// <summary>Gets or sets a value indicating whether it succeeded.</summary>
    public bool Succeeded { get; set; }

    /// <summary>Gets or sets the response status code.</summary>
    public int? ResponseCode { get; set; }

    /// <summary>Gets or sets the duration in milliseconds.</summary>
    public int DurationMs { get; set; }

    /// <summary>Gets or sets the error.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets the start of the answer.</summary>
    public string? ResponseExcerpt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
