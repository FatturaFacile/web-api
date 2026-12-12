// <copyright file="PaymentProposalDiscounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Takes the early payment discounts of a payment proposal once the bank executed its payments (Laravel "PaymentProposalService::
/// recordDiscountsTaken"): the discount of each paid invoice closes its rest, once. The changes are not saved here.
/// </summary>
/// <param name="proposals">The payment proposals.</param>
/// <param name="proposalLines">The invoices of the proposals.</param>
/// <param name="recorder">The supplier payment recorder.</param>
/// <param name="journal">The ledger entry of a supplier payment.</param>
public sealed class PaymentProposalDiscounts(
    IRepository<PaymentProposal> proposals,
    IRepository<PaymentProposalLine> proposalLines,
    SupplierPaymentRecorder recorder,
    ISupplierPaymentJournalPoster journal)
{
    /// <summary>
    /// Takes the discounts of the invoices a batch paid.
    /// </summary>
    /// <param name="batch">The batch.</param>
    /// <param name="paid">The supplier invoices the bank paid, with their tracked state.</param>
    /// <param name="valueDate">The value date of the payments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the discounts are recorded.</returns>
    public Task TakeAsync(PaymentBatch batch, IReadOnlyDictionary<Guid, PassiveInvoice> paid, DateOnly valueDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(paid);
        return TakeCoreAsync(batch, paid, valueDate, cancellationToken);
    }

    private async Task TakeCoreAsync(PaymentBatch batch, IReadOnlyDictionary<Guid, PassiveInvoice> paid, DateOnly valueDate, CancellationToken cancellationToken)
    {
        var proposal = (await proposals.ListAsync(p => p.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (proposal is null)
        {
            return;
        }

        var proposalId = proposal.Id;
        var due = await proposalLines.ListAsync(l => l.PaymentProposalId == proposalId && l.DiscountAmount > 0m && l.DiscountPaymentId == null, cancellationToken).ConfigureAwait(false);
        foreach (var line in due.Where(l => paid.ContainsKey(l.PassiveInvoiceId)))
        {
            var invoice = paid[line.PassiveInvoiceId];
            var discount = await recorder.RecordAsync(invoice, line.DiscountAmount, valueDate, SupplierPayment.CashDiscountType, "Early payment discount", cancellationToken).ConfigureAwait(false);
            discount.SetDetails(invoice.Currency, proposal.ProposalNumber, "Early payment discount");
            _ = await journal.PostAsync(invoice, discount, bankLedgerAccountId: null, iban: null, cancellationToken).ConfigureAwait(false);
            line.RecordDiscountPayment(discount.Id);
            proposalLines.Update(line);
        }
    }
}
