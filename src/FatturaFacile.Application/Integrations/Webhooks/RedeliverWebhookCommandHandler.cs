// <copyright file="RedeliverWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="RedeliverWebhookCommand"/>; the worker sends it.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="endpoints">The endpoints.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class RedeliverWebhookCommandHandler(
    IRepository<WebhookDelivery> deliveries,
    IRepository<WebhookEndpoint> endpoints,
    WebhookAudit audit,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider time)
    : IRequestHandler<RedeliverWebhookCommand, WebhookDeliveryDto>
{
    /// <inheritdoc/>
    public Task<WebhookDeliveryDto> Handle(RedeliverWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<WebhookDeliveryDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var delivery = await deliveries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WebhookErrors.DeliveryNotFound();
        var endpoint = await endpoints.GetByIdAsync(delivery.WebhookEndpointId, cancellationToken).ConfigureAwait(false);
        if (endpoint is null || !string.Equals(endpoint.Status, WebhookEndpointStatuses.Active, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("endpoint", "The endpoint is disabled.");
        }

        if (string.Equals(delivery.Status, WebhookDeliveryStatuses.Pending, StringComparison.Ordinal)
            || string.Equals(delivery.Status, WebhookDeliveryStatuses.Retrying, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("status", "The delivery is still being sent.");
        }

        delivery.Status = WebhookDeliveryStatuses.Pending;
        delivery.Attempts = 0;
        delivery.NextAttemptAt = time.GetUtcNow().UtcDateTime;
        delivery.ClaimedAt = null;
        delivery.DeliveredAt = null;
        deliveries.Update(delivery);
        await audit.DeliveryAsync("INTEGRATIONS_WEBHOOK_DELIVERY_REDELIVERED", delivery, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WebhookDeliveryDto>(delivery);
    }
}
