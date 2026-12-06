// <copyright file="InvoiceMatchRunWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Stores the outcome of a matching: the run with its line-by-line comparison, the payment block or the release of the invoice,
/// and the hold of its open item in the supplier ledger (Laravel "InvoiceMatchingService::store" and "release").
/// </summary>
/// <param name="runs">The matching runs.</param>
/// <param name="matchLines">The lines of the runs.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="holds">The hold gateway of the supplier ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class InvoiceMatchRunWriter(
    IRepository<InvoiceMatchingRun> runs,
    IRepository<InvoiceMatchLine> matchLines,
    IRepository<PassiveInvoice> invoices,
    IInvoiceHoldGateway holds,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Stores a result as the current run of the invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="result">The evaluation.</param>
    /// <param name="origin">The order, the trigger and the reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new run.</returns>
    public Task<InvoiceMatchingRun> StoreAsync(PassiveInvoice invoice, MatchResult result, MatchStoreOrigin origin, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(origin);
        return StoreCoreAsync(invoice, result, origin, cancellationToken);
    }

    /// <summary>
    /// Releases the payment block of an invoice whose run was resolved (resolution, override).
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="status">The clearing status of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invoice and its open item are released.</returns>
    public Task ReleaseAsync(InvoiceMatchingRun run, string status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(status);
        return ReleaseCoreAsync(run, status, cancellationToken);
    }

    /// <summary>
    /// Turns the block of a run into a dispute with the supplier: a credit note was requested.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="reason">Why the credit note is requested.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the run, the invoice and its open item are updated.</returns>
    public Task MarkPendingCreditNoteAsync(InvoiceMatchingRun run, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(reason);
        return MarkPendingCreditNoteCoreAsync(run, reason, cancellationToken);
    }

    private async Task MarkPendingCreditNoteCoreAsync(InvoiceMatchingRun run, string reason, CancellationToken cancellationToken)
    {
        run.MoveTo(InvoiceMatchStatuses.PendingCreditNote);
        runs.Update(run);
        var invoice = await invoices.GetByIdAsync(run.PassiveInvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not null)
        {
            invoice.BlockForMatch(InvoiceMatchStatuses.PendingCreditNote);
            invoices.Update(invoice);
        }

        _ = await holds.HoldAsync(run.PassiveInvoiceId, dispute: true, reason, cancellationToken).ConfigureAwait(false);
    }

    private async Task<InvoiceMatchingRun> StoreCoreAsync(PassiveInvoice invoice, MatchResult result, MatchStoreOrigin origin, CancellationToken cancellationToken)
    {
        var invoiceId = invoice.Id;
        var now = clock.UtcNow;
        foreach (var previous in await runs.ListAsync(r => r.PassiveInvoiceId == invoiceId && r.IsCurrent, cancellationToken).ConfigureAwait(false))
        {
            previous.Supersede();
            runs.Update(previous);
        }

        var run = new InvoiceMatchingRun(invoice.Id, result.Type, result.Status, now);
        run.Describe(origin.Order?.Id, invoice.SupplierId, origin.Trigger, (origin.Source, origin.Reference), origin.ActorId);
        run.Measure(result.Figures, InvoiceMatchJson.Array(result.Reasons), InvoiceMatchJson.Snapshot(result.Tolerances), now);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        foreach (var line in result.Lines)
        {
            var stored = new InvoiceMatchLine(run.Id, line.LineNumber, line.Status);
            stored.Link(line.PassiveInvoiceLineId, line.PurchaseOrderLineId, line.Description);
            stored.Record(line.Figures, line.ToleranceRuleId, InvoiceMatchJson.Array(line.Reasons));
            await matchLines.AddAsync(stored, cancellationToken).ConfigureAwait(false);
        }

        if (origin.Order is not null)
        {
            invoice.LinkPurchaseOrder(origin.Order.Id);
        }

        if (run.IsBlocking)
        {
            invoice.BlockForMatch(run.Status);
            var dispute = string.Equals(run.Status, InvoiceMatchStatuses.PendingCreditNote, StringComparison.Ordinal);
            var reason = $"{run.Status} (variance {ProcurementDecimal.Text(run.VarianceAmount)} {run.Currency})";
            _ = await holds.HoldAsync(invoice.Id, dispute, reason, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            invoice.ReleaseMatchBlock(run.Status);
            _ = await holds.ReleaseAsync(invoice.Id, run.Status, cancellationToken).ConfigureAwait(false);
        }

        invoices.Update(invoice);
        return run;
    }

    private async Task ReleaseCoreAsync(InvoiceMatchingRun run, string status, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(run.PassiveInvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not null)
        {
            invoice.ReleaseMatchBlock(status);
            invoices.Update(invoice);
        }

        _ = await holds.ReleaseAsync(run.PassiveInvoiceId, status, cancellationToken).ConfigureAwait(false);
        run.Release(status, clock.UtcNow);
        runs.Update(run);
    }
}
