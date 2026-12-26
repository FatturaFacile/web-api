// <copyright file="PurgeWebhookDeliveriesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>
/// Handles <see cref="PurgeWebhookDeliveriesCommand"/>: the payload is wiped and the row soft deleted. Deliveries still
/// pending or retrying are kept.
/// </summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class PurgeWebhookDeliveriesCommandHandler(IRepository<WebhookDelivery> deliveries, IUnitOfWork unitOfWork, TimeProvider time)
    : IRequestHandler<PurgeWebhookDeliveriesCommand, int>
{
    /// <inheritdoc/>
    public async Task<int> Handle(PurgeWebhookDeliveriesCommand request, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var test = now.AddDays(-WebhookPolicy.TestRetentionDays);
        var succeeded = now.AddDays(-WebhookPolicy.SucceededRetentionDays);
        var dead = now.AddDays(-WebhookPolicy.DeadRetentionDays);
        List<WebhookDelivery> old =
        [
            .. await deliveries.ListAsync(
                d => d.IsTest && d.UpdatedAt < test && d.Status != WebhookDeliveryStatuses.Pending && d.Status != WebhookDeliveryStatuses.Retrying,
                cancellationToken).ConfigureAwait(false),
            .. await deliveries.ListAsync(
                d => !d.IsTest && d.Status == WebhookDeliveryStatuses.Succeeded && d.UpdatedAt < succeeded,
                cancellationToken).ConfigureAwait(false),
            .. await deliveries.ListAsync(
                d => !d.IsTest && d.Status == WebhookDeliveryStatuses.Dead && d.UpdatedAt < dead,
                cancellationToken).ConfigureAwait(false),
        ];
        foreach (var delivery in old)
        {
            delivery.Payload = "{}";
            deliveries.Remove(delivery);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return old.Count;
    }
}
