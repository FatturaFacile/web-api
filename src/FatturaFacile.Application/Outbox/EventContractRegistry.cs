// <copyright file="EventContractRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>The <see cref="IEventContractRegistry"/> over the registered contracts.</summary>
public sealed class EventContractRegistry : IEventContractRegistry
{
    private readonly Dictionary<(string EventType, int Version), EventContract> _contracts;

    /// <summary>Initializes a new instance of the <see cref="EventContractRegistry"/> class.</summary>
    /// <param name="contracts">The contracts; a type and version may appear once.</param>
    /// <exception cref="ArgumentException">A type and version is bound twice.</exception>
    public EventContractRegistry(IEnumerable<EventContract> contracts)
    {
        ArgumentNullException.ThrowIfNull(contracts);
        _contracts = contracts.ToDictionary(c => (c.EventType, c.Version));
    }

    /// <inheritdoc/>
    public IReadOnlyCollection<EventContract> Contracts => _contracts.Values;

    /// <inheritdoc/>
    public IDomainEvent? Read(EventEnvelope envelope)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return _contracts.TryGetValue((envelope.EventType, envelope.Version), out var contract)
            ? (IDomainEvent?)JsonSerializer.Deserialize(envelope.Payload, contract.ClrType, EventSerialization.Options)
            : null;
    }
}
