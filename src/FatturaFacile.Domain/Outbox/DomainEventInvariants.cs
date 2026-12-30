// <copyright file="DomainEventInvariants.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Outbox;

/// <summary>
/// The rules every domain event must satisfy before it is accepted into the outbox.
/// </summary>
public static class DomainEventInvariants
{
    /// <summary>The longest event type name.</summary>
    public const int MaxEventTypeLength = 150;

    /// <summary>
    /// Lists the members of an event that break an invariant.
    /// </summary>
    /// <param name="domainEvent">The event.</param>
    /// <returns>The names of the invalid members; empty when the event is valid.</returns>
    public static IReadOnlyList<string> FindViolations(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        var violations = new List<string>();
        if (domainEvent.EventId == Guid.Empty || domainEvent.EventId.Version != 7)
        {
            violations.Add(nameof(IDomainEvent.EventId));
        }

        if (domainEvent.AggregateId == Guid.Empty)
        {
            violations.Add(nameof(IDomainEvent.AggregateId));
        }

        if (domainEvent.TenantId == Guid.Empty)
        {
            violations.Add(nameof(IDomainEvent.TenantId));
        }

        if (domainEvent.Version <= 0)
        {
            violations.Add(nameof(IDomainEvent.Version));
        }

        if (domainEvent.OccurredAt == default || domainEvent.OccurredAt.Offset != TimeSpan.Zero)
        {
            violations.Add(nameof(IDomainEvent.OccurredAt));
        }

        if (string.IsNullOrWhiteSpace(domainEvent.EventType) || domainEvent.EventType.Length > MaxEventTypeLength)
        {
            violations.Add(nameof(IDomainEvent.EventType));
        }

        return violations;
    }
}
