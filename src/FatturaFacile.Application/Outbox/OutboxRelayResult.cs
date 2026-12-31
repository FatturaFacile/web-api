// <copyright file="OutboxRelayResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>What one relay run did.</summary>
/// <param name="Dispatched">Delivered messages.</param>
/// <param name="Failed">Messages scheduled for a retry.</param>
/// <param name="DeadLettered">Messages that exhausted their retries.</param>
public sealed record OutboxRelayResult(int Dispatched = 0, int Failed = 0, int DeadLettered = 0)
{
    /// <summary>Adds the counts of another result.</summary>
    /// <param name="other">The other result.</param>
    /// <returns>The sum.</returns>
    public OutboxRelayResult Add(OutboxRelayResult other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new OutboxRelayResult(Dispatched + other.Dispatched, Failed + other.Failed, DeadLettered + other.DeadLettered);
    }
}
