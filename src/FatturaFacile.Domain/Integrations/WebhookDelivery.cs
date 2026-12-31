// <copyright file="WebhookDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Integrations;

/// <summary>
/// One event owed to one endpoint. The idempotency key never changes, so the receiver recognises retries and
/// redeliveries. The version lets a single worker claim the delivery.
/// </summary>
public sealed class WebhookDelivery : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the endpoint.</summary>
    public Guid WebhookEndpointId { get; set; }

    /// <summary>Gets or sets the identifier of the event.</summary>
    public Guid EventId { get; set; }

    /// <summary>Gets or sets the event name.</summary>
    public string EventName { get; set; } = string.Empty;

    /// <summary>Gets or sets the idempotency key sent to the receiver.</summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the status (see <see cref="WebhookDeliveryStatuses"/>).</summary>
    public string Status { get; set; } = WebhookDeliveryStatuses.Pending;

    /// <summary>Gets or sets the number of attempts.</summary>
    public int Attempts { get; set; }

    /// <summary>Gets or sets when the next attempt is due.</summary>
    public DateTime? NextAttemptAt { get; set; }

    /// <summary>Gets or sets when a worker claimed the delivery.</summary>
    public DateTime? ClaimedAt { get; set; }

    /// <summary>Gets or sets the JSON document that is signed and sent.</summary>
    public string Payload { get; set; } = "{}";

    /// <summary>Gets or sets the payload version.</summary>
    public string PayloadVersion { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether it is a test ping.</summary>
    public bool IsTest { get; set; }

    /// <summary>Gets or sets the last response status code.</summary>
    public int? LastResponseCode { get; set; }

    /// <summary>Gets or sets the last error.</summary>
    public string? LastError { get; set; }

    /// <summary>Gets or sets the duration of the last attempt in milliseconds.</summary>
    public int? LastDurationMs { get; set; }

    /// <summary>Gets or sets when it was delivered.</summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>Gets the version used as concurrency token.</summary>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
