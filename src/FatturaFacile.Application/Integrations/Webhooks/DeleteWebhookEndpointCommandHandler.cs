// <copyright file="DeleteWebhookEndpointCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="DeleteWebhookEndpointCommand"/>. The secrets and the payloads are wiped.</summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="gate">The endpoint lookup.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWebhookEndpointCommandHandler(
    IRepository<WebhookEndpoint> endpoints,
    WebhookEndpointGate gate,
    IRepository<WebhookDelivery> deliveries,
    WebhookAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWebhookEndpointCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWebhookEndpointCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var endpoint = await gate.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        await audit.EndpointAsync("INTEGRATIONS_WEBHOOK_ENDPOINT_DELETED", endpoint, cancellationToken).ConfigureAwait(false);
        endpoint.ProtectedSecret = string.Empty;
        endpoint.ProtectedPreviousSecret = null;
        endpoints.Remove(endpoint);
        foreach (var delivery in await deliveries.ListAsync(d => d.WebhookEndpointId == id, cancellationToken).ConfigureAwait(false))
        {
            delivery.Payload = "{}";
            deliveries.Remove(delivery);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
