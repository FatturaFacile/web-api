// <copyright file="IEventBrokerAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// The extension point of a production broker (RabbitMQ, Azure Service Bus, Kafka, ...). Register an implementation and
/// every event is forwarded to it, keyed by aggregate so that the broker can keep the order.
/// </summary>
public interface IEventBrokerAdapter
{
    /// <summary>Sends one event to the broker.</summary>
    /// <param name="envelope">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the broker acknowledged the event.</returns>
    public Task SendAsync(EventEnvelope envelope, CancellationToken cancellationToken = default);
}
