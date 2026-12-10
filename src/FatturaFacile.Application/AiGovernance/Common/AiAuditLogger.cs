// <copyright file="AiAuditLogger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Common;

/// <summary>
/// Writes the transparency register (Laravel "AiAuditLogger"): each record is chained to the previous one of the tenant (sequence
/// and SHA-256) and carries only counts per kind of personal data and redacted previews. <see cref="VerifyAsync"/> recomputes the
/// whole chain. The caller saves the unit of work.
/// </summary>
/// <param name="logs">The register.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class AiAuditLogger(IRepository<AiAuditLog> logs, IQueryExecutor executor, ITenantProvider tenant, IDateTimeProvider clock)
{
    private (int Sequence, string Hash)? _tail;

    /// <summary>Appends a record to the chain of the tenant.</summary>
    /// <param name="entry">What the gateway reports.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record, not yet saved.</returns>
    public Task<AiAuditLog> RecordAsync(AiAuditEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return RecordCoreAsync(entry, cancellationToken);
    }

    /// <summary>Recomputes the whole chain of the tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the chain is intact and where it first breaks.</returns>
    public async Task<AuditChainDto> VerifyAsync(CancellationToken cancellationToken)
    {
        var records = await executor.ToListAsync(logs.Query().OrderBy(l => l.ChainSequence), cancellationToken).ConfigureAwait(false);
        var previous = AuditHashChain.Genesis;
        var expected = 1;
        var examined = 0;
        foreach (var log in records)
        {
            examined++;
            if (log.ChainSequence != expected
                || !string.Equals(log.PreviousHash, previous, StringComparison.Ordinal)
                || !string.Equals(log.ExpectedHash(), log.PayloadHash, StringComparison.Ordinal))
            {
                return new AuditChainDto(Valid: false, examined, log.ChainSequence);
            }

            previous = log.PayloadHash;
            expected++;
        }

        return new AuditChainDto(Valid: true, examined, BrokenAt: null);
    }

    private async Task<AiAuditLog> RecordCoreAsync(AiAuditEntry entry, CancellationToken cancellationToken)
    {
        var (sequence, hash) = _tail ?? await LoadTailAsync(cancellationToken).ConfigureAwait(false);
        var log = AiAuditLog.Create(tenant.TenantId, sequence + 1, hash, entry, clock.UtcNow);
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _tail = (log.ChainSequence, log.PayloadHash);
        return log;
    }

    private async Task<(int Sequence, string Hash)> LoadTailAsync(CancellationToken cancellationToken)
    {
        var last = await executor.ToListAsync(logs.Query().OrderByDescending(l => l.ChainSequence).Take(1), cancellationToken).ConfigureAwait(false);
        return last.Count == 0 ? (0, AuditHashChain.Genesis) : (last[0].ChainSequence, last[0].PayloadHash);
    }
}
