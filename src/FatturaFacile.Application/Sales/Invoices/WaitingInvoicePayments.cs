// <copyright file="WaitingInvoicePayments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Posts the receipts that were waiting for their invoice to reach the ledger (Laravel "postWaitingCustomerPayments"). Runs after
/// the invoice entry is written, inside the transaction of the issue; the invoice entry is saved first, so that the receipts can
/// settle its open item.
/// </summary>
/// <param name="payments">The receipts.</param>
/// <param name="journal">The receipt poster.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class WaitingInvoicePayments(
    IRepository<InvoicePayment> payments,
    IInvoicePaymentJournalPoster journal,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Posts the waiting receipts of an invoice, oldest first; an invoice that is not in the ledger keeps them waiting.
    /// </summary>
    /// <param name="invoice">The invoice that was just posted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the posting.</returns>
    public Task PostAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return PostCoreAsync(invoice, cancellationToken);
    }

    private async Task PostCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        if (invoice.JournalEntryId is null)
        {
            return;
        }

        var invoiceId = invoice.Id;
        var waiting = await payments.ListAsync(p => p.InvoiceId == invoiceId && p.JournalEntryId == null, cancellationToken).ConfigureAwait(false);
        if (waiting.Count == 0)
        {
            return;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var listed in waiting.OrderBy(p => p.PaidAt).ThenBy(p => p.CreatedAt))
        {
            if (await payments.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false) is { } payment)
            {
                payment.LinkJournalEntry(await journal.PostAsync(invoice, payment, payment.BankAccountId, cancellationToken).ConfigureAwait(false));
            }
        }
    }
}
