// <copyright file="AuditChainReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Runtime.CompilerServices;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Reads the chain of the active ledger or of an archived restore in sequence order, in chunks so that a long chain is verified
/// without loading it whole, and the checkpoints that anchor it.
/// </summary>
/// <param name="entries">The active ledger.</param>
/// <param name="archive">The archive of the restores.</param>
/// <param name="checkpoints">The checkpoints.</param>
/// <param name="executor">The query executor.</param>
public sealed class AuditChainReader(
    IRepository<AuditLedgerEntry> entries,
    IRepository<AuditLedgerArchiveEntry> archive,
    IRepository<AuditCheckpoint> checkpoints,
    IQueryExecutor executor)
{
    /// <summary>
    /// The number of entries read at a time.
    /// </summary>
    public const int ChunkSize = 500;

    /// <summary>
    /// Streams the entries of the chain of a tenant, in sequence order.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="restoreId">The restore whose archived chain is read; <see langword="null"/> for the active ledger.</param>
    /// <param name="fromSequence">The first sequence to read.</param>
    /// <param name="toSequence">The last sequence to read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    public async IAsyncEnumerable<IAuditLedgerRow> EntriesAsync(
        Guid tenantId,
        Guid? restoreId,
        long? fromSequence = null,
        long? toSequence = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var last = (fromSequence ?? 1) - 1;
        while (true)
        {
            var chunk = await ReadChunkAsync(tenantId, restoreId, last, toSequence, cancellationToken).ConfigureAwait(false);
            if (chunk.Count == 0)
            {
                yield break;
            }

            foreach (var row in chunk)
            {
                yield return row;
            }

            last = chunk[^1].Sequence;
        }
    }

    /// <summary>
    /// Reads the hashes of the checkpoints of a tenant by sequence.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The anchors.</returns>
    public async Task<IReadOnlyDictionary<long, string>> AnchorsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(checkpoints.Query().Where(c => c.TenantId == tenantId).OrderBy(c => c.Sequence).ThenBy(c => c.CreatedAt), cancellationToken).ConfigureAwait(false);
        var anchors = new Dictionary<long, string>();
        foreach (var row in rows)
        {
            anchors[row.Sequence] = row.Hash;
        }

        return anchors;
    }

    private async Task<IReadOnlyList<IAuditLedgerRow>> ReadChunkAsync(Guid tenantId, Guid? restoreId, long after, long? toSequence, CancellationToken cancellationToken)
    {
        if (restoreId is { } restore)
        {
            var query = archive.Query().Where(e => e.TenantId == tenantId && e.RestoreId == restore && e.Sequence > after);
            if (toSequence is { } archiveEnd)
            {
                query = query.Where(e => e.Sequence <= archiveEnd);
            }

            var archived = await executor.ToListAsync(query.OrderBy(e => e.Sequence).Take(ChunkSize), cancellationToken).ConfigureAwait(false);
            return [.. archived];
        }

        var active = entries.Query().Where(e => e.TenantId == tenantId && e.Sequence > after);
        if (toSequence is { } end)
        {
            active = active.Where(e => e.Sequence <= end);
        }

        var rows = await executor.ToListAsync(active.OrderBy(e => e.Sequence).Take(ChunkSize), cancellationToken).ConfigureAwait(false);
        return [.. rows];
    }
}
