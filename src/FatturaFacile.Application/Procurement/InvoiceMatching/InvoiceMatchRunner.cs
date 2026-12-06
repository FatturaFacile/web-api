// <copyright file="InvoiceMatchRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Matches one supplier invoice (Laravel "InvoiceMatchingService::run"). An automatic or batch run keeps a decision a person
/// already took (override or resolution); a manual run or a re-match evaluates again with the current order and receipt data.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="invoiceLines">The lines of the invoices.</param>
/// <param name="runs">The matching runs.</param>
/// <param name="resolver">The purchase order resolver.</param>
/// <param name="loader">The evidence loader.</param>
/// <param name="writer">The run writer.</param>
public sealed class InvoiceMatchRunner(
    IRepository<PassiveInvoice> invoices,
    IRepository<PassiveInvoiceLine> invoiceLines,
    IRepository<InvoiceMatchingRun> runs,
    PurchaseOrderResolver resolver,
    MatchEvidenceLoader loader,
    InvoiceMatchRunWriter writer)
{
    /// <summary>
    /// Matches an invoice.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="purchaseOrderId">The order the caller named, or <see langword="null"/>.</param>
    /// <param name="trigger">What started the run (see <see cref="MatchTriggers"/>).</param>
    /// <param name="actorId">Who ran the match.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The current run of the invoice.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The invoice, or the named order of its supplier, does not exist, or the invoice is a credit note.</exception>
    public Task<InvoiceMatchingRun> RunAsync(Guid invoiceId, Guid? purchaseOrderId, string trigger, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(trigger);
        return RunCoreAsync(invoiceId, purchaseOrderId, trigger, actorId, cancellationToken);
    }

    /// <summary>
    /// Finds the current run of an invoice.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run, or <see langword="null"/> when the invoice was never matched.</returns>
    public async Task<InvoiceMatchingRun?> CurrentRunAsync(Guid invoiceId, CancellationToken cancellationToken) =>
        (await runs.ListAsync(r => r.PassiveInvoiceId == invoiceId && r.IsCurrent, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.EvaluatedAt).FirstOrDefault();

    private async Task<InvoiceMatchingRun> RunCoreAsync(Guid invoiceId, Guid? purchaseOrderId, string trigger, Guid? actorId, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw ProcurementErrors.RuleViolation("passive_invoice_id", "The supplier invoice does not exist in the active company.");
        if (invoice.IsCreditNote)
        {
            throw ProcurementErrors.RuleViolation("passive_invoice_id", "A credit note is not matched against orders: it is settled against the invoice it corrects.");
        }

        var current = await CurrentRunAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        var decided = current is not null && (string.Equals(current.Status, InvoiceMatchStatuses.OverrideApproved, StringComparison.Ordinal) || string.Equals(current.Status, InvoiceMatchStatuses.Resolved, StringComparison.Ordinal));
        if (current is not null && decided && MatchTriggers.IsUnattended(trigger))
        {
            return current;
        }

        var lines = (await invoiceLines.ListAsync(l => l.PassiveInvoiceId == invoiceId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        var resolved = await resolver.ResolveAsync(invoice, lines, purchaseOrderId, cancellationToken).ConfigureAwait(false);
        if (purchaseOrderId is not null && resolved.Order is null)
        {
            throw ProcurementErrors.RuleViolation("purchase_order_id", "The purchase order does not exist for the supplier of the invoice.");
        }

        var result = resolved.Order is null
            ? InvoiceMatchingEngine.EvaluateWithoutOrder(invoice, lines)
            : InvoiceMatchingEngine.Evaluate(await loader.LoadAsync(invoice, lines, resolved.Order, cancellationToken).ConfigureAwait(false));
        var origin = new MatchStoreOrigin(resolved.Order, trigger, resolved.Source, resolved.Value, actorId);
        return await writer.StoreAsync(invoice, result, origin, cancellationToken).ConfigureAwait(false);
    }
}
