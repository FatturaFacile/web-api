// <copyright file="AiAuditor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Appends to the hash chained audit trail: inferences, suggestions, confidence scores, source citations and every human accept,
/// edit or reject (Laravel "AiAuditor"). The chain is per tenant. Prompts and answers never enter the trail, so the trail itself holds
/// no personal data. The entry is added to the unit of work of the request and saved with it; two writers that take the same
/// sequence meet the unique index of the chain, and the loser retries the request.
/// </summary>
/// <param name="trails">The audit trail.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class AiAuditor(IRepository<AiAuditTrail> trails, IQueryExecutor executor, ITenantProvider tenant, IDateTimeProvider clock)
{
    private (long Sequence, string? Hash)? _tail;

    /// <summary>Appends an entry to the chain of the tenant.</summary>
    /// <param name="eventType">The kind of event, one of <see cref="AiAuditEvents"/>.</param>
    /// <param name="details">What the event is about.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public async Task<AiAuditTrail> RecordAsync(string eventType, AiAuditDetails details, CancellationToken cancellationToken)
    {
        var (sequence, hash) = _tail ?? await LoadTailAsync(cancellationToken).ConfigureAwait(false);
        var entry = AiAuditTrail.Create(tenant.TenantId, sequence + 1, eventType, clock.UtcNow, hash, details);
        await trails.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _tail = (entry.Sequence, entry.Hash);
        return entry;
    }

    /// <summary>Verifies the chain of the tenant, recomputing every hash.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the chain is intact and where it first breaks.</returns>
    public async Task<AiAuditChainResult> VerifyAsync(CancellationToken cancellationToken)
    {
        var entries = await executor.ToListAsync(trails.Query().OrderBy(t => t.Sequence), cancellationToken).ConfigureAwait(false);
        return AiAuditHasher.Verify(tenant.TenantId, entries);
    }

    private async Task<(long Sequence, string? Hash)> LoadTailAsync(CancellationToken cancellationToken)
    {
        var last = await executor.ToListAsync(trails.Query().OrderByDescending(t => t.Sequence).Take(1), cancellationToken).ConfigureAwait(false);
        return last.Count == 0 ? (0, null) : (last[0].Sequence, last[0].Hash);
    }
}
