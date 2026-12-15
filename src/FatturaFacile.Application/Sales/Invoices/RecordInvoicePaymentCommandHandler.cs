// <copyright file="RecordInvoicePaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="RecordInvoicePaymentCommand"/> (Laravel "RecordPayment::execute"): a proforma takes no payment, a
/// payment cannot exceed the outstanding balance, and the paid total and the payment status of the invoice are derived
/// again from the payments. A receipt that names the ledger account of its bank is booked in the general ledger
/// (<see cref="InvoicePaymentJournalPoster"/>).
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="payments">The payment repository.</param>
/// <param name="creditApplications">The credit note application repository (credit applied to the invoice counts as collected).</param>
/// <param name="events">The document timeline.</param>
/// <param name="journal">The ledger entry of the receipt.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordInvoicePaymentCommandHandler(
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IRepository<InvoiceCreditApplication> creditApplications,
    IDocumentEventRecorder events,
    IInvoicePaymentJournalPoster journal,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordInvoicePaymentCommand, InvoicePaymentDto>
{
    /// <inheritdoc/>
    public Task<InvoicePaymentDto> Handle(RecordInvoicePaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoicePaymentDto> HandleCoreAsync(RecordInvoicePaymentCommand command, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(command.InvoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), command.InvoiceId);
        if (invoice.IsProforma)
        {
            throw RequestValidationException.ForField("invoice", "Payments cannot be recorded on a proforma invoice.");
        }

        var amount = DocumentTotalsCalculator.Round(command.Amount.Value!.Value);
        if (amount > invoice.OutstandingAmount)
        {
            throw RequestValidationException.ForField("amount", "Payment exceeds the outstanding balance.");
        }

        var payment = new InvoicePayment(invoice.Id, amount, command.PaidAt.Value!.Value);
        payment.AssignTenant(invoice.TenantId);
        payment.SetDetails(command.PaymentMethod.Value, command.Reference.Value, command.Notes.Value);
        payment.SetBankAccount(command.BankAccountId.Value);
        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);

        var collected = (await payments.ListAsync(p => p.InvoiceId == invoice.Id && p.Id != payment.Id, cancellationToken).ConfigureAwait(false)).Sum(p => p.Amount)
            + (await creditApplications.ListAsync(a => a.TargetInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false)).Sum(a => a.AppliedAmount);
        invoice.ApplyCollected(DocumentTotalsCalculator.Round(collected + amount));
        invoices.Update(invoice);

        // Posted after the total above: posting may save the payment, which would then be counted twice.
        payment.LinkJournalEntry(await journal.PostAsync(invoice, payment, payment.BankAccountId, cancellationToken).ConfigureAwait(false));
        await events.RecordAsync(
            DocumentTypes.Invoice,
            invoice.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = amount, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<InvoicePaymentDto>(payment);
    }
}
