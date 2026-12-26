// <copyright file="ProcessWebhookDeliveryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="ProcessWebhookDeliveryCommand"/>.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="endpoints">The endpoints.</param>
/// <param name="runner">The attempt runner.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class ProcessWebhookDeliveryCommandHandler(
    IRepository<WebhookDelivery> deliveries,
    IRepository<WebhookEndpoint> endpoints,
    WebhookAttemptRunner runner,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<ProcessWebhookDeliveryCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ProcessWebhookDeliveryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private static bool IsWaiting(string status) =>
        string.Equals(status, WebhookDeliveryStatuses.Pending, StringComparison.Ordinal)
        || string.Equals(status, WebhookDeliveryStatuses.Retrying, StringComparison.Ordinal);

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var delivery = await deliveries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (delivery is null
            || !IsWaiting(delivery.Status)
            || delivery.NextAttemptAt > now
            || delivery.ClaimedAt > now.AddSeconds(-WebhookPolicy.ClaimTimeoutSeconds))
        {
            return false;
        }

        var found = await endpoints.ListAsync(e => e.Id == delivery.WebhookEndpointId, cancellationToken).ConfigureAwait(false);
        var endpoint = found.Count == 0 ? null : found[0];
        var usable = endpoint is not null && (delivery.IsTest || string.Equals(endpoint.Status, WebhookEndpointStatuses.Active, StringComparison.Ordinal));
        if (!usable)
        {
            delivery.Status = WebhookDeliveryStatuses.Dead;
            delivery.NextAttemptAt = null;
            delivery.LastError = endpoint is null ? "The endpoint no longer exists." : "The endpoint is disabled.";
        }

        delivery.ClaimedAt = usable ? now : null;
        deliveries.Update(delivery);
        try
        {
            // The concurrency token lets only one worker claim the delivery.
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ConflictException)
        {
            return false;
        }

        if (usable)
        {
            await runner.RunAsync(endpoint!, delivery, cancellationToken).ConfigureAwait(false);
        }

        return usable;
    }
}
