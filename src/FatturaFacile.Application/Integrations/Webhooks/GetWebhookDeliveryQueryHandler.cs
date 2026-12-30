// <copyright file="GetWebhookDeliveryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="GetWebhookDeliveryQuery"/>.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="reader">The delivery reader.</param>
public sealed class GetWebhookDeliveryQueryHandler(IRepository<WebhookDelivery> deliveries, WebhookDeliveryReader reader)
    : IRequestHandler<GetWebhookDeliveryQuery, WebhookDeliveryDto>
{
    /// <inheritdoc/>
    public Task<WebhookDeliveryDto> Handle(GetWebhookDeliveryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<WebhookDeliveryDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var delivery = await deliveries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WebhookErrors.DeliveryNotFound();
        return await reader.DetailAsync(delivery, cancellationToken).ConfigureAwait(false);
    }
}
