// <copyright file="IDomainEventConsumer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// A consumer of events. The publisher runs each consumer in its own scope and deduplicates by event and
/// <see cref="Name"/>, so every consumer gets exactly one effect per event.
/// </summary>
public interface IDomainEventConsumer
{
    /// <summary>Gets the stable name of the consumer; renaming it makes past events look unprocessed.</summary>
    public string Name { get; }

    /// <summary>Tells whether the consumer wants an event type.</summary>
    /// <param name="eventType">The event type.</param>
    /// <returns><see langword="true"/> to receive the type.</returns>
    public bool Handles(string eventType);

    /// <summary>Applies the effect of one event.</summary>
    /// <param name="envelope">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the effect is applied.</returns>
    public Task ConsumeAsync(EventEnvelope envelope, CancellationToken cancellationToken);
}
