// <copyright file="PagoPaCollectionPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Books a pagoPA collection on the customer invoice of a debt position (Laravel "PagoPaCollectionPoster"): the payment, the paid total
/// and status of the invoice and the entry of the ledger, once per reference. Nothing is saved here.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="payments">The payments of the invoices.</param>
/// <param name="journal">The ledger entry of a receipt.</param>
/// <param name="events">The document timeline.</param>
public sealed class PagoPaCollectionPoster(
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IInvoicePaymentJournalPoster journal,
    IDocumentEventRecorder events)
{
    /// <summary>The payment method of a collection.</summary>
    public const string Method = "pagopa";

    private const string CurrencyCode = "EUR";
    private const int ReferenceMaxLength = 100;
    private const decimal CentsPerEuro = 100m;

    /// <summary>Books a collection.</summary>
    /// <param name="position">The debt position.</param>
    /// <param name="amountCents">What was collected, in cents.</param>
    /// <param name="paidAt">When it was paid.</param>
    /// <param name="reference">The unique reference of the collection.</param>
    /// <param name="bankLineId">The bank credit that carried the money, when known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// The payment, or <see langword="null"/> when nothing can be booked: no invoice, a proforma, a credit note, another currency, more
    /// than is open, or a reference already booked.
    /// </returns>
    public Task<InvoicePayment?> PostAsync(PagoPaDebtPosition position, long amountCents, DateTime paidAt, string reference, Guid? bankLineId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(reference);
        return PostCoreAsync(position, amountCents, paidAt, reference, bankLineId, cancellationToken);
    }

    private static bool Accepts(Invoice invoice, decimal amount)
    {
        var receivable = !invoice.IsProforma && !invoice.IsCreditNote;
        return receivable && string.Equals(invoice.Currency, CurrencyCode, StringComparison.Ordinal) && amount <= invoice.OutstandingAmount;
    }

    private async Task<InvoicePayment?> PostCoreAsync(PagoPaDebtPosition position, long amountCents, DateTime paidAt, string reference, Guid? bankLineId, CancellationToken cancellationToken)
    {
        if (position.InvoiceId is not { } invoiceId || amountCents <= 0)
        {
            return null;
        }

        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        var amount = amountCents / CentsPerEuro;
        if (invoice is null || !Accepts(invoice, amount))
        {
            return null;
        }

        var booked = reference.Length <= ReferenceMaxLength ? reference : reference[..ReferenceMaxLength];
        if (await payments.AnyAsync(p => p.InvoiceId == invoiceId && p.Reference == booked, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var payment = new InvoicePayment(invoice.Id, amount, DateOnly.FromDateTime(paidAt));
        payment.SetDetails(Method, booked, "pagoPA IUV " + position.Iuv);
        if (bankLineId is { } line)
        {
            payment.LinkStatementLine(line);
        }

        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        invoice.ApplyCollected(invoice.TotalPaid + amount);
        invoices.Update(invoice);
        await events.RecordAsync(
            DocumentTypes.Invoice,
            invoice.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = amount, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
        payment.LinkJournalEntry(await journal.PostAsync(invoice, payment, bankAccountId: null, cancellationToken).ConfigureAwait(false));
        return payment;
    }
}
