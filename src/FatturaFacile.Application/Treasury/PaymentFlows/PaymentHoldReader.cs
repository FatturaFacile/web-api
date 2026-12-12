// <copyright file="PaymentHoldReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Finds the payments already held by an active batch (Laravel "DuplicatePaymentGuard::held").</summary>
public static class PaymentHoldReader
{
    private static readonly string[] Holding = [PaymentLineStatuses.Pending, PaymentLineStatuses.Executed, PaymentLineStatuses.Cleared];

    /// <summary>Reads the payments of the active batches that settle one of the invoices or use one of the identifications.</summary>
    /// <param name="lines">The payments.</param>
    /// <param name="batches">The batches.</param>
    /// <param name="invoiceIds">The supplier invoices.</param>
    /// <param name="endToEndIds">The end-to-end identifications.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Each held payment with the reference of its batch.</returns>
    public static Task<IReadOnlyList<(PaymentLine Line, string Batch)>> ReadAsync(
        IRepository<PaymentLine> lines,
        IRepository<PaymentBatch> batches,
        IReadOnlyList<Guid> invoiceIds,
        IReadOnlyList<string> endToEndIds,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(batches);
        ArgumentNullException.ThrowIfNull(invoiceIds);
        ArgumentNullException.ThrowIfNull(endToEndIds);
        return ReadCoreAsync(lines, batches, invoiceIds, endToEndIds, cancellationToken);
    }

    private static async Task<IReadOnlyList<(PaymentLine Line, string Batch)>> ReadCoreAsync(
        IRepository<PaymentLine> lines,
        IRepository<PaymentBatch> batches,
        IReadOnlyList<Guid> invoiceIds,
        IReadOnlyList<string> endToEndIds,
        CancellationToken cancellationToken)
    {
        var ids = invoiceIds.Cast<Guid?>().ToList();
        var found = (await lines.ListAsync(l => ids.Contains(l.InvoiceId) || endToEndIds.Contains(l.EndToEndId), cancellationToken).ConfigureAwait(false))
            .Where(l => Holding.Contains(l.Status, StringComparer.Ordinal))
            .ToList();
        var batchIds = found.Select(l => l.PaymentBatchId).Distinct().ToList();
        var active = (await batches.ListAsync(b => batchIds.Contains(b.Id), cancellationToken).ConfigureAwait(false))
            .Where(b => !b.IsIn(PaymentBatchStatuses.Rejected))
            .ToDictionary(b => b.Id, b => b.BatchReference);
        return [.. found.Where(l => active.ContainsKey(l.PaymentBatchId)).Select(l => (l, active[l.PaymentBatchId]))];
    }
}
