// <copyright file="WebhookEndpointDisabler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Disables endpoints; the deliveries still waiting become dead letters.</summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="audit">The audit.</param>
/// <param name="time">The clock.</param>
public sealed class WebhookEndpointDisabler(
    IRepository<WebhookEndpoint> endpoints,
    IRepository<WebhookDelivery> deliveries,
    WebhookAudit audit,
    TimeProvider time)
{
    /// <summary>Disables an endpoint; the caller saves.</summary>
    /// <param name="endpoint">The endpoint.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="action">The audit action.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task DisableAsync(WebhookEndpoint endpoint, string reason, string action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return DisableCoreAsync(endpoint, reason, action, cancellationToken);
    }

    private async Task DisableCoreAsync(WebhookEndpoint endpoint, string reason, string action, CancellationToken cancellationToken)
    {
        endpoint.Status = WebhookEndpointStatuses.Disabled;
        endpoint.DisabledAt = time.GetUtcNow().UtcDateTime;
        endpoint.DisabledReason = reason;
        endpoints.Update(endpoint);

        var waiting = await deliveries.ListAsync(
            d => d.WebhookEndpointId == endpoint.Id && !d.IsTest
                && (d.Status == WebhookDeliveryStatuses.Pending || d.Status == WebhookDeliveryStatuses.Retrying),
            cancellationToken).ConfigureAwait(false);
        foreach (var delivery in waiting)
        {
            delivery.Status = WebhookDeliveryStatuses.Dead;
            delivery.ClaimedAt = null;
            delivery.NextAttemptAt = null;
            delivery.LastError = "The endpoint was disabled.";
            deliveries.Update(delivery);
        }

        await audit.EndpointAsync(action, endpoint, cancellationToken).ConfigureAwait(false);
    }
}
