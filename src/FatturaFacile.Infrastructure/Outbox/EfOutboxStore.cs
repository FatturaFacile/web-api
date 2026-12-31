// <copyright file="EfOutboxStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Outbox;

/// <summary>
/// The relay storage on EF Core. A claim is a conditional update on the row version, so two relays can never both hold a
/// message and no row lock ("SKIP LOCKED") is needed; SQLite and PostgreSQL behave the same.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EfOutboxStore(ApplicationDbContext context) : IOutboxStore
{
    /// <summary>
    /// Gets the rows of every tenant: the relay serves them all. No row read through it is returned to an API caller.
    /// </summary>
    private IQueryable<OutboxMessage> AllTenants => context.Set<OutboxMessage>().IgnoreQueryFilters();

    /// <inheritdoc/>
    public async Task<IReadOnlyList<OutboxMessage>> ListDueAsync(DateTime now, int take, bool deadLetterBlocks, CancellationToken cancellationToken = default)
    {
        // An undelivered event holds back the later ones of its aggregate.
        var blocking = deadLetterBlocks
            ? AllTenants.Where(m => m.Status != OutboxMessageStatus.Dispatched)
            : AllTenants.Where(m => m.Status == OutboxMessageStatus.Pending || m.Status == OutboxMessageStatus.Failed);
        return await AllTenants
            .AsNoTracking()
            .Where(m => m.Status == OutboxMessageStatus.Pending || m.Status == OutboxMessageStatus.Failed)
            .Where(m => m.NextAttemptAt <= now)
            .Where(m => m.LeaseUntil == null || m.LeaseUntil <= now)
            .Where(m => !blocking.Any(o => o.TenantId == m.TenantId && o.AggregateId == m.AggregateId && o.Sequence < m.Sequence))
            .OrderBy(m => m.NextAttemptAt)
            .ThenBy(m => m.Sequence)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<bool> TryClaimAsync(OutboxMessage candidate, Guid claimToken, DateTime leaseUntil, DateTime now, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        return TryClaimCoreAsync(candidate, claimToken, leaseUntil, now, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> TrySaveOutcomeAsync(OutboxMessage message, Guid claimToken, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        return TrySaveOutcomeCoreAsync(message, claimToken, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<OutboxBacklog> GetBacklogAsync(CancellationToken cancellationToken = default)
    {
        var counts = await AllTenants
            .Where(m => m.Status != OutboxMessageStatus.Dispatched)
            .GroupBy(m => m.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        int Count(OutboxMessageStatus status) => counts.Find(c => c.Status == status)?.Count ?? 0;
        return new OutboxBacklog(Count(OutboxMessageStatus.Pending), Count(OutboxMessageStatus.Failed), Count(OutboxMessageStatus.DeadLetter));
    }

    private async Task<bool> TryClaimCoreAsync(OutboxMessage candidate, Guid claimToken, DateTime leaseUntil, DateTime now, CancellationToken cancellationToken)
    {
        var id = candidate.Id;
        var observed = candidate.LockVersion;
        var claimed = await AllTenants
            .Where(m => m.Id == id && m.LockVersion == observed)
            .Where(m => m.Status == OutboxMessageStatus.Pending || m.Status == OutboxMessageStatus.Failed)
            .Where(m => m.LeaseUntil == null || m.LeaseUntil <= now)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(m => m.ClaimToken, claimToken)
                    .SetProperty(m => m.LeaseUntil, leaseUntil)
                    .SetProperty(m => m.LockVersion, observed + 1),
                cancellationToken)
            .ConfigureAwait(false);
        if (claimed == 0)
        {
            return false;
        }

        candidate.ClaimToken = claimToken;
        candidate.LeaseUntil = leaseUntil;
        candidate.LockVersion = observed + 1;
        return true;
    }

    private async Task<bool> TrySaveOutcomeCoreAsync(OutboxMessage message, Guid claimToken, CancellationToken cancellationToken)
    {
        var id = message.Id;
        var status = message.Status;
        var attempts = message.Attempts;
        var nextAttemptAt = message.NextAttemptAt;
        var lastError = message.LastError;
        var dispatchedAt = message.DispatchedAt;
        var deadLetteredAt = message.DeadLetteredAt;
        var saved = await AllTenants
            .Where(m => m.Id == id && m.ClaimToken == claimToken)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(m => m.Status, status)
                    .SetProperty(m => m.Attempts, attempts)
                    .SetProperty(m => m.NextAttemptAt, nextAttemptAt)
                    .SetProperty(m => m.LastError, lastError)
                    .SetProperty(m => m.DispatchedAt, dispatchedAt)
                    .SetProperty(m => m.DeadLetteredAt, deadLetteredAt)
                    .SetProperty(m => m.ClaimToken, (Guid?)null)
                    .SetProperty(m => m.LeaseUntil, (DateTime?)null)
                    .SetProperty(m => m.LockVersion, m => m.LockVersion + 1),
                cancellationToken)
            .ConfigureAwait(false);
        return saved > 0;
    }
}
