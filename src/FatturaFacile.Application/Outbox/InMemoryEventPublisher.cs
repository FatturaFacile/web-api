// <copyright file="InMemoryEventPublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;

namespace FatturaFacile.Application.Outbox;

/// <summary>An <see cref="IEventPublisher"/> that only records what it receives, for tests and local diagnostics.</summary>
public sealed class InMemoryEventPublisher : IEventPublisher
{
    private readonly ConcurrentQueue<EventEnvelope> _published = new();

    /// <summary>Gets or sets an action run before an event is recorded; throwing makes the delivery fail.</summary>
    public Func<EventEnvelope, CancellationToken, Task>? OnPublish { get; set; }

    /// <summary>Gets the accepted events, in delivery order.</summary>
    public IReadOnlyCollection<EventEnvelope> Published => _published;

    /// <inheritdoc/>
    public Task PublishAsync(EventEnvelope envelope, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return PublishCoreAsync(envelope, cancellationToken);
    }

    private async Task PublishCoreAsync(EventEnvelope envelope, CancellationToken cancellationToken)
    {
        if (OnPublish is { } action)
        {
            await action(envelope, cancellationToken).ConfigureAwait(false);
        }

        _published.Enqueue(envelope);
    }
}
