// <copyright file="AlertNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Domain.Observability;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Observability;

/// <summary>Delivers an alert to the channels of a rule; a failing channel never stops the others.</summary>
/// <param name="transport">The transport that refuses private addresses.</param>
/// <param name="logger">The logger.</param>
public sealed partial class AlertNotifier(IWebhookTransport transport, ILogger<AlertNotifier> logger)
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>The one-line text of a notification.</summary>
    /// <param name="notification">The notification.</param>
    /// <returns>The text.</returns>
    public static string Text(AlertNotification notification)
    {
        ArgumentNullException.ThrowIfNull(notification);
        var incident = notification.Incident;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"[ALERT {notification.Event.ToUpperInvariant()}] [{incident.Severity.ToUpperInvariant()}] {incident.Title} (observed {incident.ObservedValue}, threshold {incident.Threshold})");
    }

    /// <summary>Sends a notification.</summary>
    /// <param name="channels">The channels.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of channels that accepted it.</returns>
    public Task<int> NotifyAsync(IReadOnlyList<AlertChannelDto> channels, AlertNotification notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channels);
        ArgumentNullException.ThrowIfNull(notification);
        return NotifyCoreAsync(channels, notification, cancellationToken);
    }

    private static string Body(string? type, AlertNotification notification) => type switch
    {
        AlertChannelTypes.Slack => JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal) { ["text"] = Text(notification) }),
        AlertChannelTypes.Teams => JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["@type"] = "MessageCard",
            ["@context"] = "https://schema.org/extensions",
            ["summary"] = notification.Incident.Title,
            ["themeColor"] = string.Equals(notification.Incident.Severity, AlertSeverities.Critical, StringComparison.Ordinal) ? "D13438" : "F7630C",
            ["text"] = Text(notification),
        }),
        _ => JsonSerializer.Serialize(notification, Json),
    };

    [LoggerMessage(EventId = 3204, Level = LogLevel.Warning, Message = "An alert was not delivered to a {Channel} channel: {Reason}")]
    private static partial void NotDelivered(ILogger logger, string? channel, string reason);

    private async Task<int> NotifyCoreAsync(IReadOnlyList<AlertChannelDto> channels, AlertNotification notification, CancellationToken cancellationToken)
    {
        var delivered = 0;
        foreach (var channel in channels)
        {
            if (!WebhookTarget.IsAllowed(channel.Target))
            {
                NotDelivered(logger, channel.Type, "refused address");
                continue;
            }

            var response = await transport.PostAsync(new Uri(channel.Target!), Body(channel.Type, notification), new Dictionary<string, string>(StringComparer.Ordinal), cancellationToken).ConfigureAwait(false);
            if (response.StatusCode is >= 200 and < 300)
            {
                delivered++;
            }
            else
            {
                NotDelivered(logger, channel.Type, response.Error ?? ("HTTP " + response.StatusCode?.ToString(CultureInfo.InvariantCulture)));
            }
        }

        return delivered;
    }
}
