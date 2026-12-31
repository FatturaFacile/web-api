// <copyright file="IDomainEventCollector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// Collects the events raised in the current scope until the unit of work writes them to the outbox.
/// </summary>
/// <remarks>
/// Every save of the scoped context writes the pending events together with the tracked changes, so raise an event
/// before saving the change it describes. A handler that saves more than once must be an
/// <see cref="Messaging.ITransactionalRequest"/> to keep the event and the state change in one transaction.
/// </remarks>
public interface IDomainEventCollector
{
    /// <summary>Gets the events that are not written yet, in the order they were raised.</summary>
    public IReadOnlyList<IDomainEvent> Pending { get; }

    /// <summary>
    /// Validates an event and keeps it for the next save.
    /// </summary>
    /// <param name="domainEvent">The event.</param>
    /// <exception cref="OutboxProblemException">The event breaks an invariant or its payload contract.</exception>
    public void Collect(IDomainEvent domainEvent);

    /// <summary>
    /// Forgets the pending events raised after a given point, because the change they describe did not happen.
    /// </summary>
    /// <param name="count">The number of pending events to keep.</param>
    public void DiscardSince(int count);
}
