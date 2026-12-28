// <copyright file="WebhookDeliveryFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Integrations;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Builds the deliveries with their "v1" payload document.</summary>
/// <param name="time">The clock.</param>
public sealed class WebhookDeliveryFactory(TimeProvider time)
{
    /// <summary>Builds a pending delivery, due now.</summary>
    /// <param name="endpoint">The endpoint.</param>
    /// <param name="eventId">The event.</param>
    /// <param name="eventName">The event name.</param>
    /// <param name="data">The payload data.</param>
    /// <returns>The delivery, not yet added.</returns>
    public WebhookDelivery Create(WebhookEndpoint endpoint, Guid eventId, string eventName, IReadOnlyDictionary<string, object?> data)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        var now = time.GetUtcNow();
        var document = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["id"] = eventId,
            ["type"] = eventName,
            ["api_version"] = endpoint.PayloadVersion,
            ["created_at"] = now,
            ["tenant_id"] = endpoint.TenantId,
            ["data"] = data,
        };
        var delivery = new WebhookDelivery
        {
            WebhookEndpointId = endpoint.Id,
            EventId = eventId,
            EventName = eventName,
            IdempotencyKey = Guid.CreateVersion7().ToString("D"),
            NextAttemptAt = now.UtcDateTime,
            Payload = JsonSerializer.Serialize(document),
            PayloadVersion = endpoint.PayloadVersion,
        };
        delivery.AssignTenant(endpoint.TenantId);
        return delivery;
    }
}
