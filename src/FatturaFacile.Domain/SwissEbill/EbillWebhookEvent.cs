// <copyright file="EbillWebhookEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The deduplication ledger of the gateway notifications ("ebill_webhook_events"): the unique pair of tenant and event
/// id makes a replayed delivery a no-op.
/// </summary>
public sealed class EbillWebhookEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest event identifier.</summary>
    public const int EventIdMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillWebhookEvent"/> class.
    /// </summary>
    /// <param name="webhookEventId">The identifier of the notification.</param>
    /// <param name="eventType">The type, one of <see cref="EbillNotificationTypes"/>.</param>
    /// <param name="payloadHash">The SHA-256 of the raw event.</param>
    /// <param name="receivedAt">When it arrived.</param>
    public EbillWebhookEvent(string webhookEventId, string eventType, string payloadHash, DateTime receivedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(webhookEventId);
        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentException.ThrowIfNullOrWhiteSpace(payloadHash);
        WebhookEventId = webhookEventId;
        EventType = eventType;
        PayloadHash = payloadHash;
        ReceivedAt = receivedAt;
    }

    private EbillWebhookEvent()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the identifier of the notification.</summary>
    public string WebhookEventId { get; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string EventType { get; } = string.Empty;

    /// <summary>Gets the transmission it applied to.</summary>
    public Guid? TransmissionId { get; private set; }

    /// <summary>Gets the SHA-256 of the raw event.</summary>
    public string PayloadHash { get; } = string.Empty;

    /// <summary>Gets the raw event.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Payload { get; private set; }

    /// <summary>Gets what was done with it.</summary>
    public string Outcome { get; private set; } = "received";

    /// <summary>Gets when it arrived.</summary>
    public DateTime ReceivedAt { get; }

    /// <summary>Gets when it was applied.</summary>
    public DateTime? ProcessedAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records how the notification was applied.
    /// </summary>
    /// <param name="transmissionId">The transmission.</param>
    /// <param name="outcome">The outcome.</param>
    /// <param name="payload">The raw event.</param>
    /// <param name="processedAt">When it was applied.</param>
    public void Complete(Guid transmissionId, string outcome, IReadOnlyDictionary<string, JsonElement> payload, DateTime processedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outcome);
        ArgumentNullException.ThrowIfNull(payload);
        TransmissionId = transmissionId;
        Outcome = outcome;
        Payload = payload;
        ProcessedAt = processedAt;
    }
}
