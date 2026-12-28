// <copyright file="NotificationWebhookRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The rules shared by the webhook use cases.</summary>
public static class NotificationWebhookRules
{
    /// <summary>The subscription to every event.</summary>
    public const string EveryEvent = "*";

    /// <summary>The most webhooks one member may own.</summary>
    public const int MaxPerUser = 20;

    /// <summary>The event of a test post.</summary>
    public const string TestEvent = "platform.webhook.test";

    /// <summary>Refuses an address that is not a public https one.</summary>
    /// <param name="transport">The transport, which resolves the host.</param>
    /// <param name="url">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The address may not be called.</exception>
    public static Task EnsureSafeAsync(IWebhookTransport transport, string url, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transport);
        return EnsureSafeCoreAsync(transport, url, cancellationToken);
    }

    /// <summary>Reads the subscribed events.</summary>
    /// <param name="webhook">The webhook.</param>
    /// <returns>The events.</returns>
    public static IReadOnlyList<string> EventKeys(NotificationWebhook webhook)
    {
        ArgumentNullException.ThrowIfNull(webhook);
        return JsonSerializer.Deserialize<List<string>>(webhook.EventKeysJson) ?? [];
    }

    /// <summary>Writes a subscription; an empty one stands for every event.</summary>
    /// <param name="keys">The events.</param>
    /// <returns>The stored text.</returns>
    public static string Serialize(IReadOnlyList<string>? keys) =>
        JsonSerializer.Serialize(keys is { Count: > 0 } ? keys.Distinct(StringComparer.Ordinal).ToList() : [EveryEvent]);

    /// <summary>Determines whether a webhook wants an event.</summary>
    /// <param name="webhook">The webhook.</param>
    /// <param name="eventKey">The event.</param>
    /// <returns><see langword="true"/> when subscribed.</returns>
    public static bool Wants(NotificationWebhook webhook, string eventKey)
    {
        var keys = EventKeys(webhook);
        return keys.Count == 0 || keys.Contains(EveryEvent, StringComparer.Ordinal) || keys.Contains(eventKey, StringComparer.Ordinal);
    }

    /// <summary>Presents a webhook without its secret.</summary>
    /// <param name="webhook">The webhook.</param>
    /// <returns>The representation.</returns>
    public static NotificationWebhookDto Present(NotificationWebhook webhook)
    {
        ArgumentNullException.ThrowIfNull(webhook);
        return new NotificationWebhookDto(
            webhook.Id,
            webhook.Name,
            webhook.Url,
            EventKeys(webhook),
            webhook.TimeoutSeconds,
            webhook.IsActive,
            webhook.LastStatusCode,
            webhook.LastResponseBody,
            webhook.LastTriggeredAt,
            webhook.CreatedAt);
    }

    private static async Task EnsureSafeCoreAsync(IWebhookTransport transport, string url, CancellationToken cancellationToken)
    {
        var problem = WebhookUrlRules.Problem(url, out var parsed);
        problem ??= await transport.IsPublicHostAsync(parsed!.IdnHost, cancellationToken).ConfigureAwait(false) ? null : WebhookEndpointGate.PrivateHostMessage;
        if (problem is not null)
        {
            throw new FieldRuleViolationException("unsafe_webhook_url", nameof(url), problem);
        }
    }
}
