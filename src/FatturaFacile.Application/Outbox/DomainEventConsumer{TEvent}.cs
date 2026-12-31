// <copyright file="DomainEventConsumer{TEvent}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>A typed consumer that declares the contract versions it can read.</summary>
/// <typeparam name="TEvent">The contract the consumer works with.</typeparam>
/// <param name="consumedType">The consumed event type.</param>
/// <param name="supportedVersions">The readable versions.</param>
public abstract class DomainEventConsumer<TEvent>(string consumedType, params int[] supportedVersions) : IDomainEventConsumer
    where TEvent : class, IDomainEvent
{
    /// <inheritdoc/>
    public abstract string Name { get; }

    /// <inheritdoc/>
    public bool Handles(string eventType) => string.Equals(eventType, consumedType, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task ConsumeAsync(EventEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        if (!supportedVersions.Contains(envelope.Version))
        {
            throw new UnsupportedEventVersionException(string.Create(CultureInfo.InvariantCulture, $"Consumer '{Name}' cannot read version {envelope.Version} of '{envelope.EventType}'."));
        }

        var domainEvent = JsonSerializer.Deserialize<TEvent>(envelope.Payload, EventSerialization.Options)
            ?? throw new JsonException($"The body of event {envelope.EventId} is empty.");
        return HandleAsync(domainEvent, cancellationToken);
    }

    /// <summary>Applies the effect of one event.</summary>
    /// <param name="domainEvent">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the effect is applied.</returns>
    protected abstract Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken);
}
