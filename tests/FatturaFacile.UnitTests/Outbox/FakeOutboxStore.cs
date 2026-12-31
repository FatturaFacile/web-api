// <copyright file="FakeOutboxStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.UnitTests.Outbox;

internal sealed class FakeOutboxStore : IOutboxStore
{
    public List<OutboxMessage> Messages { get; } = [];

    public bool RefuseClaims { get; set; }

    public bool LoseLeases { get; set; }

    public Exception? BacklogFailure { get; set; }

    public OutboxBacklog Backlog { get; set; } = new(0, 0, 0);

    public int Saved { get; private set; }

    /// <summary>Lists the oldest undelivered event of each aggregate, like the real store.</summary>
    /// <inheritdoc/>
    public Task<IReadOnlyList<OutboxMessage>> ListDueAsync(DateTime now, int take, bool deadLetterBlocks, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<OutboxMessage>>(
        [
            .. Messages
                .Where(m => m.Status != OutboxMessageStatus.Dispatched && (deadLetterBlocks || m.Status != OutboxMessageStatus.DeadLetter))
                .GroupBy(m => m.AggregateId)
                .Select(g => g.MinBy(m => m.Sequence)!)
                .Where(m => m.Status != OutboxMessageStatus.DeadLetter && m.NextAttemptAt <= now)
                .Take(take),
        ]);

    public Task<bool> TryClaimAsync(OutboxMessage candidate, Guid claimToken, DateTime leaseUntil, DateTime now, CancellationToken cancellationToken = default)
    {
        candidate.ClaimToken = claimToken;
        return Task.FromResult(!RefuseClaims);
    }

    public Task<bool> TrySaveOutcomeAsync(OutboxMessage message, Guid claimToken, CancellationToken cancellationToken = default)
    {
        Saved++;
        return Task.FromResult(!LoseLeases);
    }

    public Task<OutboxBacklog> GetBacklogAsync(CancellationToken cancellationToken = default) =>
        BacklogFailure is null ? Task.FromResult(Backlog) : Task.FromException<OutboxBacklog>(BacklogFailure);
}
