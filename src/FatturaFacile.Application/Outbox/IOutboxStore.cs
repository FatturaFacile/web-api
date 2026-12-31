// <copyright file="IOutboxStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// The storage operations of the relay. It works across tenants and claims rows optimistically, so it needs no row locks
/// and behaves the same on SQLite and PostgreSQL.
/// </summary>
public interface IOutboxStore
{
    /// <summary>
    /// Lists the messages due now that are the oldest undelivered event of their aggregate and that nobody holds.
    /// </summary>
    /// <param name="now">The current moment (UTC).</param>
    /// <param name="take">The most messages.</param>
    /// <param name="deadLetterBlocks">Whether a dead letter holds back its aggregate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The candidates, not tracked.</returns>
    public Task<IReadOnlyList<OutboxMessage>> ListDueAsync(DateTime now, int take, bool deadLetterBlocks, CancellationToken cancellationToken = default);

    /// <summary>Reserves a candidate, unless another relay changed it since it was read.</summary>
    /// <param name="candidate">The candidate; updated when the claim succeeds.</param>
    /// <param name="claimToken">The token of this claim.</param>
    /// <param name="leaseUntil">When the claim expires (UTC).</param>
    /// <param name="now">The current moment (UTC).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when this relay holds the message.</returns>
    public Task<bool> TryClaimAsync(OutboxMessage candidate, Guid claimToken, DateTime leaseUntil, DateTime now, CancellationToken cancellationToken = default);

    /// <summary>Stores the outcome of a delivery and releases the claim, unless the claim was lost.</summary>
    /// <param name="message">The message with its new state.</param>
    /// <param name="claimToken">The token of the claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when stored.</returns>
    public Task<bool> TrySaveOutcomeAsync(OutboxMessage message, Guid claimToken, CancellationToken cancellationToken = default);

    /// <summary>Counts the undelivered messages.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The backlog.</returns>
    public Task<OutboxBacklog> GetBacklogAsync(CancellationToken cancellationToken = default);
}
