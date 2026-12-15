// <copyright file="RecordCollectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>
/// Adds the receipt to the collection, never above the expected amount. When the collection settles an invoice (a proforma
/// excepted) the receipt is also recorded as a payment of the invoice and posted.
/// </summary>
/// <param name="collections">The collections.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="payments">The invoice payments.</param>
/// <param name="journal">The receipt journal.</param>
/// <param name="events">The document events.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class RecordCollectionCommandHandler(
    IRepository<ReceivableCollection> collections,
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IInvoicePaymentJournalPoster journal,
    IDocumentEventRecorder events,
    ITenantCalendar calendar)
    : IRequestHandler<RecordCollectionCommand, ReceivableCollectionDto>
{
    /// <inheritdoc/>
    public Task<ReceivableCollectionDto> Handle(RecordCollectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReceivableCollectionDto> HandleCoreAsync(RecordCollectionCommand request, CancellationToken cancellationToken)
    {
        var collection = await collections.GetByIdAsync(request.CollectionId, cancellationToken).ConfigureAwait(false)
            ?? throw CollectionErrors.NotFound();
        var amount = Math.Round(request.Amount!.Value, 2, MidpointRounding.AwayFromZero);
        var collected = collection.CollectedAmount + amount;
        if (collected > collection.ExpectedAmount)
        {
            throw CollectionErrors.Exceeds();
        }

        var date = request.CollectionDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        collection.CollectedAmount = collected;
        collection.CollectionDate = date;
        collection.Status = collected >= collection.ExpectedAmount ? ReceivableCollectionStatuses.Collected : ReceivableCollectionStatuses.Partial;
        collections.Update(collection);
        await PayInvoiceAsync(collection, amount, date, cancellationToken).ConfigureAwait(false);
        return CollectionRules.Present(collection);
    }

    private async Task PayInvoiceAsync(ReceivableCollection collection, decimal amount, DateOnly date, CancellationToken cancellationToken)
    {
        var invoice = collection.InvoiceId is { } id ? await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (invoice?.IsProforma != false)
        {
            return;
        }

        if (invoice.IsCreditNote || amount > invoice.OutstandingAmount)
        {
            throw CollectionErrors.InvoiceRefused();
        }

        var payment = new InvoicePayment(invoice.Id, amount, date);
        payment.AssignTenant(invoice.TenantId);
        payment.SetDetails(paymentMethod: null, "COLL-" + collection.Id.ToString("N", CultureInfo.InvariantCulture), "Treasury collection");
        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        invoice.ApplyCollected(Math.Round(invoice.TotalPaid + amount, 2, MidpointRounding.AwayFromZero));
        invoices.Update(invoice);

        // Posted after the paid total: posting may save the payment, which would then be counted twice.
        payment.LinkJournalEntry(await journal.PostAsync(invoice, payment, bankAccountId: null, cancellationToken).ConfigureAwait(false));
        await events.RecordAsync(
            DocumentTypes.Invoice,
            invoice.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = amount, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
    }
}
