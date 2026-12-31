// <copyright file="IEventContractRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>The contracts this build can read.</summary>
public interface IEventContractRegistry
{
    /// <summary>Gets every known contract.</summary>
    public IReadOnlyCollection<EventContract> Contracts { get; }

    /// <summary>Reads the event of an envelope.</summary>
    /// <param name="envelope">The delivery.</param>
    /// <returns>The event, or <see langword="null"/> when this build does not know the type and version.</returns>
    /// <exception cref="System.Text.Json.JsonException">The body does not satisfy the contract.</exception>
    public IDomainEvent? Read(EventEnvelope envelope);
}
