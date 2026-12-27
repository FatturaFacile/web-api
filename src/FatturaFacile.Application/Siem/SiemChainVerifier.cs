// <copyright file="SiemChainVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Siem;

namespace FatturaFacile.Application.Siem;

/// <summary>Verifies a chain end to end: no gap, every record points at its predecessor and matches its own hash.</summary>
/// <param name="ledger">The ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class SiemChainVerifier(ISiemLedger ledger, IDateTimeProvider clock)
{
    private const int BatchSize = 1000;

    /// <summary>Verifies the chain of a tenant.</summary>
    /// <typeparam name="T">The kind of record.</typeparam>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict.</returns>
    public async Task<ChainStatusDto> VerifyAsync<T>(Guid tenantId, CancellationToken cancellationToken)
        where T : ChainedRecord
    {
        long checkedCount = 0;
        var previous = ChainedRecord.Genesis;
        while (true)
        {
            var batch = await ledger.ReadChainAsync<T>(tenantId, checkedCount, BatchSize, cancellationToken).ConfigureAwait(false);
            foreach (var record in batch)
            {
                var reason = Defect(record, checkedCount + 1, previous);
                if (reason is not null)
                {
                    var at = string.Equals(reason, "missing_record", StringComparison.Ordinal) ? checkedCount + 1 : record.ChainSequence;
                    return Result("broken", checkedCount, previous, at, reason);
                }

                previous = record.ImmutableHash;
                checkedCount++;
            }

            if (batch.Count < BatchSize)
            {
                return Result(checkedCount == 0 ? "empty" : "valid", checkedCount, previous, brokenAt: null, reason: null);
            }
        }
    }

    private static string? Defect(ChainedRecord record, long expected, string previous) =>
        record.ChainSequence != expected ? "missing_record" : LinkDefect(record, previous);

    private static string? LinkDefect(ChainedRecord record, string previous) =>
        string.Equals(record.PreviousHash, previous, StringComparison.Ordinal) ? ContentDefect(record) : "previous_hash_mismatch";

    private static string? ContentDefect(ChainedRecord record) =>
        string.Equals(record.ComputeHash(), record.ImmutableHash, StringComparison.Ordinal) ? null : "hash_mismatch";

    private ChainStatusDto Result(string status, long checkedCount, string head, long? brokenAt, string? reason) => new()
    {
        Status = status,
        Checked = checkedCount,
        HeadHash = checkedCount == 0 ? null : head,
        BrokenAtSequence = brokenAt,
        Reason = reason,
        VerifiedAt = clock.UtcNow,
    };
}
