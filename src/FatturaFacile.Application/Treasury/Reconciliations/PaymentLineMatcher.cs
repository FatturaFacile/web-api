// <copyright file="PaymentLineMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Finds the payment of a batch a bank statement line refers to (Laravel "BankReconciliationService", pass 1): the reference of the line is
/// the instruction, the end-to-end identification or the remittance reference of the payment, or a part of its remittance reference of at
/// least eight characters. A Ri.Ba. batch collects money, so its payments only match money coming in; every other batch pays out.
/// </summary>
/// <param name="lines">The payments.</param>
/// <param name="batches">The batches.</param>
public sealed class PaymentLineMatcher(IRepository<PaymentLine> lines, IRepository<PaymentBatch> batches)
{
    /// <summary>The fewest characters a reference needs to be looked for inside a remittance reference.</summary>
    public const int MinPartialReferenceLength = 8;

    /// <summary>
    /// Gets the references a statement line carries: the reference of the payer, the reference of the bank and the structured one.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The distinct, trimmed references.</returns>
    public static IReadOnlyList<string> ReferencesOf(BankStatementLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var found = new[] { line.Reference, line.EntryReference, line.QrReference }
            .Select(r => r?.Trim() ?? string.Empty)
            .Where(r => r.Length > 0)
            .Distinct(StringComparer.Ordinal);
        return [.. found];
    }

    /// <summary>
    /// Finds the payment a line refers to.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="taken">The payments already matched by other lines of the same run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment, or <see langword="null"/> when none matches.</returns>
    public Task<PaymentLine?> FindAsync(BankStatementLine line, IReadOnlySet<Guid> taken, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(taken);
        return FindCoreAsync(line, taken, cancellationToken);
    }

    private async Task<PaymentLine?> FindCoreAsync(BankStatementLine line, IReadOnlySet<Guid> taken, CancellationToken cancellationToken)
    {
        var incoming = string.Equals(line.Direction, BankingVocabulary.Credit, StringComparison.Ordinal);
        var candidates = new Dictionary<Guid, PaymentLine>();
        foreach (var reference in ReferencesOf(line))
        {
            var exact = await lines.ListAsync(
                l => l.Status != PaymentLineStatuses.Cleared && (l.InstructionId == reference || l.EndToEndId == reference || l.RemittanceReference == reference),
                cancellationToken).ConfigureAwait(false);
            var partial = reference.Length >= MinPartialReferenceLength
                ? await lines.ListAsync(l => l.Status != PaymentLineStatuses.Cleared && l.RemittanceReference != null && l.RemittanceReference.Contains(reference), cancellationToken).ConfigureAwait(false)
                : [];
            foreach (var candidate in exact.Concat(partial).Where(c => !taken.Contains(c.Id)))
            {
                candidates[candidate.Id] = candidate;
            }
        }

        if (candidates.Count == 0)
        {
            return null;
        }

        var batchIds = candidates.Values.Select(l => l.PaymentBatchId).Distinct().ToList();
        var riba = (await batches.ListAsync(b => batchIds.Contains(b.Id) && b.PaymentMethod == PaymentBatchMethods.Riba, cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToHashSet();
        return candidates.Values
            .Where(l => riba.Contains(l.PaymentBatchId) == incoming)
            .OrderBy(l => l.ExecutionDate)
            .ThenBy(l => l.LineNumber)
            .FirstOrDefault();
    }
}
