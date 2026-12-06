// <copyright file="InvoiceMatchBatchRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Matches the invoices that have no current run. Credit notes are not matched. Invoices without any resolvable purchase order
/// are skipped unless unreferenced ones are included (they are then blocked for discrepancy). Every invoice is saved on its own,
/// so the next one sees the quantities the earlier ones billed.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="runs">The matching runs.</param>
/// <param name="invoiceLines">The lines of the invoices.</param>
/// <param name="resolver">The purchase order resolver.</param>
/// <param name="runner">The runner of one invoice.</param>
/// <param name="executor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InvoiceMatchBatchRunner(
    IRepository<PassiveInvoice> invoices,
    IRepository<InvoiceMatchingRun> runs,
    IRepository<PassiveInvoiceLine> invoiceLines,
    PurchaseOrderResolver resolver,
    InvoiceMatchRunner runner,
    IQueryExecutor executor,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// The default number of invoices of a batch.
    /// </summary>
    public const int DefaultLimit = 100;

    /// <summary>
    /// The largest number of invoices of a batch.
    /// </summary>
    public const int MaxLimit = 500;

    /// <summary>
    /// Runs the batch.
    /// </summary>
    /// <param name="supplierId">Restricts the batch to a supplier.</param>
    /// <param name="limit">The number of invoices (1 to 500).</param>
    /// <param name="includeUnreferenced">Whether invoices without a purchase order are matched (and blocked).</param>
    /// <param name="actorId">Who runs the batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts and the runs created.</returns>
    public Task<InvoiceMatchBatchSummary> RunAsync(Guid? supplierId, int limit, bool includeUnreferenced, Guid? actorId, CancellationToken cancellationToken) =>
        RunCoreAsync(supplierId, limit, includeUnreferenced, actorId, cancellationToken);

    private async Task<InvoiceMatchBatchSummary> RunCoreAsync(Guid? supplierId, int limit, bool includeUnreferenced, Guid? actorId, CancellationToken cancellationToken)
    {
        const string credit = PassiveInvoiceStatuses.CreditNoteDocumentType;
        var query = invoices.Query()
            .Where(i => i.DocumentType != credit && !runs.Query().Any(r => r.IsCurrent && r.PassiveInvoiceId == i.Id));
        if (supplierId is { } supplier)
        {
            query = query.Where(i => i.SupplierId == supplier);
        }

        var candidates = await executor.ToListAsync(query.OrderBy(i => i.Date).ThenBy(i => i.Id).Take(Math.Clamp(limit, 1, MaxLimit)), cancellationToken).ConfigureAwait(false);
        var processed = 0;
        var matched = 0;
        var blocked = 0;
        var skipped = 0;
        var ids = new List<Guid>();
        foreach (var invoice in candidates)
        {
            if (!includeUnreferenced && await HasNoOrderAsync(invoice, cancellationToken).ConfigureAwait(false))
            {
                skipped++;
                continue;
            }

            var run = await runner.RunAsync(invoice.Id, purchaseOrderId: null, MatchTriggers.Batch, actorId, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            processed++;
            if (run.IsBlocking)
            {
                blocked++;
            }
            else
            {
                matched++;
            }

            ids.Add(run.Id);
        }

        return new InvoiceMatchBatchSummary(processed, matched, blocked, skipped, ids);
    }

    private async Task<bool> HasNoOrderAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        var lines = (await invoiceLines.ListAsync(l => l.PassiveInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        return (await resolver.ResolveAsync(invoice, lines, purchaseOrderId: null, cancellationToken).ConfigureAwait(false)).Order is null;
    }
}
