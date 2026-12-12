// <copyright file="MarkRibaReceiptPaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Handles <see cref="MarkRibaReceiptPaidCommand"/> (Laravel "RibaService::markPaid"): the collection is recorded on the invoice with the
/// Ri.Ba. payment method (the FatturaPA code MP12) and booked in the ledger on the account of the bank of the batch, whose balance grows;
/// the payment line is executed and the batch takes the status its receipts add up to.
/// </summary>
/// <param name="repositories">The repositories.</param>
/// <param name="settler">The settlement of the line and the batch.</param>
/// <param name="journal">The ledger entry of a customer receipt.</param>
/// <param name="events">The document timeline.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkRibaReceiptPaidCommandHandler(
    RibaRepositories repositories,
    RibaSettler settler,
    IInvoicePaymentJournalPoster journal,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MarkRibaReceiptPaidCommand, RibaReceiptDto>
{
    /// <summary>The payment method of a Ri.Ba. collection: the "ModalitaPagamento" code of the FatturaPA schema.</summary>
    public const string FatturaPaRibaCode = "MP12";

    private const string ReferencePrefix = "RIBA-";

    /// <inheritdoc/>
    public Task<RibaReceiptDto> Handle(MarkRibaReceiptPaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RibaReceiptDto> HandleCoreAsync(MarkRibaReceiptPaidCommand command, CancellationToken cancellationToken)
    {
        var receipt = await repositories.Receipts.GetByIdAsync(command.ReceiptId, cancellationToken).ConfigureAwait(false)
            ?? throw RibaErrors.ReceiptNotFound();
        if (!string.Equals(receipt.Status, RibaReceiptStatuses.Presented, StringComparison.Ordinal))
        {
            throw RibaErrors.ReceiptNotPresented();
        }

        var batch = await repositories.Batches.GetByIdAsync(receipt.PaymentBatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        var account = await repositories.BankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var invoice = await repositories.Invoices.GetByIdAsync(receipt.InvoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), receipt.InvoiceId);
        if (invoice.IsProforma)
        {
            throw RequestValidationException.ForField("invoice", "Payments cannot be recorded on a proforma invoice.");
        }

        if (receipt.Amount > invoice.OutstandingAmount)
        {
            throw RequestValidationException.ForField("amount", "Payment exceeds the outstanding balance.");
        }

        var payment = new InvoicePayment(invoice.Id, receipt.Amount, command.PaidAt.Value!.Value);
        payment.AssignTenant(invoice.TenantId);
        payment.SetDetails(FatturaPaRibaCode, ReferencePrefix + receipt.ReceiptNumber.ToString(CultureInfo.InvariantCulture), notes: null);
        payment.SetBankAccount(account.GlAccountId);
        await repositories.InvoicePayments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        invoice.ApplyCollected(DocumentTotalsCalculator.Round(invoice.TotalPaid + receipt.Amount));
        repositories.Invoices.Update(invoice);

        // Posted after the paid total above: posting may save the payment, which would then be counted twice.
        payment.LinkJournalEntry(await journal.PostAsync(invoice, payment, account.GlAccountId, cancellationToken).ConfigureAwait(false));
        await events.RecordAsync(
            DocumentTypes.Invoice,
            invoice.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = receipt.Amount, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
        account.ApplyMovement(receipt.Amount);
        repositories.BankAccounts.Update(account);
        receipt.MarkPaid(payment.Id);
        repositories.Receipts.Update(receipt);
        await settler.SettleAsync(receipt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RibaPresenter.Present(receipt);
    }
}
