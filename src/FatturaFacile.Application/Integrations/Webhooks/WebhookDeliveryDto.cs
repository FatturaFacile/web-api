// <copyright file="WebhookDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>A delivery; the payload and the attempts are filled only by the detail calls.</summary>
public sealed record WebhookDeliveryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the endpoint.</summary>
    public Guid WebhookEndpointId { get; init; }

    /// <summary>Gets the event identifier.</summary>
    public Guid EventId { get; init; }

    /// <summary>Gets the event name.</summary>
    public string EventName { get; init; } = string.Empty;

    /// <summary>Gets the idempotency key.</summary>
    public string IdempotencyKey { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the attempts.</summary>
    public int Attempts { get; init; }

    /// <summary>Gets the next attempt.</summary>
    public DateTime? NextAttemptAt { get; init; }

    /// <summary>Gets a value indicating whether it is a test ping.</summary>
    public bool IsTest { get; init; }

    /// <summary>Gets the last status code.</summary>
    public int? LastResponseCode { get; init; }

    /// <summary>Gets the last error.</summary>
    public string? LastError { get; init; }

    /// <summary>Gets the last duration.</summary>
    public int? LastDurationMs { get; init; }

    /// <summary>Gets when it was delivered.</summary>
    public DateTime? DeliveredAt { get; init; }

    /// <summary>Gets the creation moment.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the payload that was sent.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets the attempts log.</summary>
    public IReadOnlyList<WebhookAttemptDto>? AttemptLog { get; init; }
}
