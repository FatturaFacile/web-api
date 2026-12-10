// <copyright file="AuditChainVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.AuditLedger;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Verifies a chain of the audit ledger: every entry must follow its predecessor without gaps, link to its hash, hash to what its
/// content says and, where a checkpoint anchors its sequence, match the checkpoint. A chain that ends before its last checkpoint
/// lost its tail.
/// </summary>
/// <param name="hasher">The hasher.</param>
public sealed class AuditChainVerifier(AuditChainHasher hasher)
{
    /// <summary>
    /// Verifies the entries of one tenant, in sequence order.
    /// </summary>
    /// <param name="entries">The entries.</param>
    /// <param name="anchors">The hashes of the checkpoints by sequence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="firstSequence">The sequence the entries start at; above 1 the chain is verified from there, trusting the link of the first entry.</param>
    /// <returns>The result.</returns>
    public Task<AuditVerificationResult> VerifyAsync(IAsyncEnumerable<IAuditLedgerRow> entries, IReadOnlyDictionary<long, string> anchors, CancellationToken cancellationToken, long firstSequence = 1)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(anchors);
        return VerifyCoreAsync(entries, anchors, firstSequence, cancellationToken);
    }

    private static bool Equal(string left, string right) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(left), Encoding.UTF8.GetBytes(right));

    private static string Text(long number) => number.ToString(CultureInfo.InvariantCulture);

    private async Task<AuditVerificationResult> VerifyCoreAsync(IAsyncEnumerable<IAuditLedgerRow> entries, IReadOnlyDictionary<long, string> anchors, long firstSequence, CancellationToken cancellationToken)
    {
        string? previousHash = null;
        long? previousSequence = null;
        long verified = 0;
        await foreach (var entry in entries.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            var problem = Check(entry, previousSequence, previousHash, anchors, verified, firstSequence, out var recomputed);
            if (problem is not null)
            {
                return problem;
            }

            previousHash = recomputed;
            previousSequence = entry.Sequence;
            verified++;
        }

        var beyond = anchors.Keys.Where(sequence => sequence > (previousSequence ?? 0)).DefaultIfEmpty(0).Max();
        return beyond > 0
            ? AuditVerificationResult.MissingRange((previousSequence ?? 0) + 1, beyond, verified, "The chain ends before its last checkpoint: the tail was removed.")
            : AuditVerificationResult.Valid(verified, previousSequence, previousHash);
    }

    private AuditVerificationResult? Check(IAuditLedgerRow entry, long? previousSequence, string? previousHash, IReadOnlyDictionary<long, string> anchors, long verified, long firstSequence, out string recomputed)
    {
        recomputed = string.Empty;
        var sequence = entry.Sequence;
        var tenantId = entry.TenantId ?? Guid.Empty;
        var expectedPrevious = previousHash;
        if (previousSequence is null)
        {
            if (sequence > firstSequence)
            {
                return AuditVerificationResult.MissingRange(firstSequence, sequence - 1, verified, $"Entries {Text(firstSequence)}..{Text(sequence - 1)} are missing at the start of the chain.");
            }

            expectedPrevious = firstSequence > 1 ? entry.PreviousHash : hasher.Genesis(tenantId, entry.KeyVersion);
        }
        else if (sequence > previousSequence + 1)
        {
            return AuditVerificationResult.MissingRange(previousSequence.Value + 1, sequence - 1, verified, $"Entries {Text(previousSequence.Value + 1)}..{Text(sequence - 1)} are missing.");
        }
        else if (sequence <= previousSequence)
        {
            return AuditVerificationResult.BrokenAt(sequence, verified, $"Sequence {Text(sequence)} repeats or goes backwards after {Text(previousSequence.Value)}.");
        }

        if (!Equal(expectedPrevious ?? string.Empty, entry.PreviousHash))
        {
            return AuditVerificationResult.BrokenAt(sequence, verified, $"Entry {Text(sequence)} does not link to the hash of the entry before it.");
        }

        recomputed = hasher.Hash(AuditHashInput.From(entry), entry.PreviousHash);
        if (!Equal(recomputed, entry.RecordHash))
        {
            return AuditVerificationResult.BrokenAt(sequence, verified, $"Entry {Text(sequence)} was altered: its hash does not match its content.");
        }

        var anchored = anchors.TryGetValue(sequence, out var anchor);
        return anchored && !Equal(anchor!, recomputed)
            ? AuditVerificationResult.BrokenAt(sequence, verified, $"Entry {Text(sequence)} does not match its checkpoint.")
            : null;
    }
}
