// <copyright file="MarkSupplierInvoicePaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Handles <see cref="MarkSupplierInvoicePaidCommand"/> (Laravel "SupplierInvoiceController::markPaid"): a credit note, a
/// document already paid or one blocked by the approval workflow is refused (422 on "invoice"); the open balance is paid
/// through a payment, or, when nothing is left, the status is set directly. The payment of a document that is in the ledger is
/// booked (debit the payables of the supplier, credit the bank of its currency).
/// </summary>
/// <param name="invoices">The document repository.</param>
/// <param name="recorder">The payment recorder.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="journal">The ledger entry of a supplier payment.</param>
public sealed class MarkSupplierInvoicePaidCommandHandler(
    IRepository<PassiveInvoice> invoices,
    SupplierPaymentRecorder recorder,
    ITenantCalendar calendar,
    IDocumentEventRecorder events,
    PassiveInvoiceAssembler assembler,
    IUnitOfWork unitOfWork,
    ISupplierPaymentJournalPoster journal)
    : IRequestHandler<MarkSupplierInvoicePaidCommand, PassiveInvoiceDto>
{
    /// <summary>
    /// The note stored on the payment that settles the balance.
    /// </summary>
    public const string PaymentNote = "Marked as paid";

    /// <inheritdoc/>
    public Task<PassiveInvoiceDto> Handle(MarkSupplierInvoicePaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PassiveInvoiceDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PassiveInvoice), id);
        SupplierPaymentRecorder.AssertNotCreditNote(invoice);
        if (string.Equals(invoice.PaymentStatus, PassiveInvoiceStatuses.Paid, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("invoice", "This supplier invoice is already paid.");
        }

        SupplierPaymentRecorder.AssertNotBlocked(invoice);

        if (invoice.OpenAmount > 0m)
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var payment = await recorder.RecordAsync(invoice, invoice.OpenAmount, today, SupplierPayment.PaymentType, PaymentNote, cancellationToken).ConfigureAwait(false);
            _ = await journal.PostAsync(invoice, payment, bankLedgerAccountId: null, iban: null, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            invoice.MarkPaid();
        }

        await events.RecordAsync(DocumentTypes.PassiveInvoice, invoice.Id, "marked_paid", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
