// <copyright file="TestWebhookEndpointCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="TestWebhookEndpointCommand"/>.</summary>
/// <param name="gate">The endpoint lookup.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="factory">The delivery factory.</param>
/// <param name="runner">The attempt runner.</param>
/// <param name="reader">The delivery reader.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class TestWebhookEndpointCommandHandler(
    WebhookEndpointGate gate,
    IRepository<WebhookDelivery> deliveries,
    WebhookDeliveryFactory factory,
    WebhookAttemptRunner runner,
    WebhookDeliveryReader reader,
    WebhookAudit audit,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<TestWebhookEndpointCommand, WebhookDeliveryDto>
{
    /// <inheritdoc/>
    public Task<WebhookDeliveryDto> Handle(TestWebhookEndpointCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<WebhookDeliveryDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var endpoint = await gate.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var data = new Dictionary<string, object?>(StringComparer.Ordinal) { ["message"] = "This is a test event sent from the webhook settings." };
        var delivery = factory.Create(endpoint, Guid.CreateVersion7(), WebhookPolicy.PingEvent, data);
        delivery.IsTest = true;

        // Claimed from the start, so that the worker does not send it too.
        delivery.ClaimedAt = time.GetUtcNow().UtcDateTime;
        await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await runner.RunAsync(endpoint, delivery, cancellationToken).ConfigureAwait(false);
        await audit.DeliveryAsync("INTEGRATIONS_WEBHOOK_TEST_PING_SENT", delivery, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(delivery, cancellationToken).ConfigureAwait(false);
    }
}
