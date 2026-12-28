// <copyright file="WebhookAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.Integrations;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Writes the webhook changes to the audit ledger: never a secret, a payload or the path of a URL.</summary>
/// <param name="ledger">The ledger.</param>
public sealed class WebhookAudit(IAuditLedger ledger)
{
    private const string ModuleCode = "MODULE_29_INTEGRATIONS";

    /// <summary>Appends an entry about an endpoint.</summary>
    /// <param name="action">The action.</param>
    /// <param name="endpoint">The endpoint.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task EndpointAsync(string action, WebhookEndpoint endpoint, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = endpoint.Name,
            ["url_host"] = Uri.TryCreate(endpoint.Url, UriKind.Absolute, out var url) ? url.Host : null,
            ["status"] = endpoint.Status,
            ["events"] = string.Join(',', endpoint.Events),
            ["secret_hint"] = endpoint.SecretHint,
            ["reason"] = endpoint.DisabledReason,
        };
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, "webhook_endpoint", endpoint.Id.ToString("D"), After: after), cancellationToken);
    }

    /// <summary>Appends an entry about a delivery.</summary>
    /// <param name="action">The action.</param>
    /// <param name="delivery">The delivery.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task DeliveryAsync(string action, WebhookDelivery delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["webhook_endpoint_id"] = delivery.WebhookEndpointId,
            ["event_name"] = delivery.EventName,
            ["status"] = delivery.Status,
            ["response_code"] = delivery.LastResponseCode,
        };
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, "webhook_delivery", delivery.Id.ToString("D"), After: after), cancellationToken);
    }
}
