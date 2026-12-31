// <copyright file="IEventPublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>Delivers an event to its consumers. A failure makes the relay retry, so delivery is at least once.</summary>
public interface IEventPublisher
{
    /// <summary>Publishes one event.</summary>
    /// <param name="envelope">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when every consumer and broker accepted the event.</returns>
    public Task PublishAsync(EventEnvelope envelope, CancellationToken cancellationToken = default);
}
