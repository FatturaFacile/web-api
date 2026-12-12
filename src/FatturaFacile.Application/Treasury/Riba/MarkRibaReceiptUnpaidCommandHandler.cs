// <copyright file="MarkRibaReceiptUnpaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Handles <see cref="MarkRibaReceiptUnpaidCommand"/> (Laravel "RibaService::markUnpaid"): the collection, if one was registered, is
/// reversed in the ledger and removed from the invoice, the bank gives the amount back, and the commission of the bank is booked once.
/// </summary>
/// <param name="repositories">The repositories.</param>
/// <param name="settler">The settlement of the line and the batch.</param>
/// <param name="ledger">The ledger source poster.</param>
/// <param name="ledgerAccounts">The ledger accounts of the treasury.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkRibaReceiptUnpaidCommandHandler(
    RibaRepositories repositories,
    RibaSettler settler,
    LedgerSourcePoster ledger,
    TreasuryLedgerAccounts ledgerAccounts,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MarkRibaReceiptUnpaidCommand, RibaReceiptDto>
{
    private const string UndoReason = "Ri.Ba. receipt unpaid";

    /// <inheritdoc/>
    public Task<RibaReceiptDto> Handle(MarkRibaReceiptUnpaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description, string currency) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = currency, Description = description };

    private async Task UndoCollectionAsync(RibaReceipt receipt, Domain.Banking.BankAccount account, CancellationToken cancellationToken)
    {
        var payment = receipt.PaymentId is { } paymentId ? await repositories.InvoicePayments.GetByIdAsync(paymentId, cancellationToken).ConfigureAwait(false) : null;
        if (payment is null)
        {
            return;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        await ledger.ReverseSourceAsync(JournalTypes.CustomerPaymentSource, payment.Id, payment.PaidAt, today, UndoReason, cancellationToken).ConfigureAwait(false);
        account.ApplyMovement(-payment.Amount);
        var invoice = await repositories.Invoices.GetByIdAsync(payment.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not null)
        {
            invoice.ApplyCollected(DocumentTotalsCalculator.Round(Math.Max(0m, invoice.TotalPaid - payment.Amount)));
            repositories.Invoices.Update(invoice);
        }

        repositories.InvoicePayments.Remove(payment);
    }

    private async Task PostFeeAsync(RibaReceipt receipt, PaymentBatch batch, Domain.Banking.BankAccount account, DateOnly day, decimal fee, CancellationToken cancellationToken)
    {
        var feeAccount = await ledgerAccounts.RibaUnpaidFeeAsync(cancellationToken).ConfigureAwait(false);
        var bank = TreasuryLedgerAccounts.BankOf(account, "bank_account_id");
        var label = string.Create(CultureInfo.InvariantCulture, $"Ri.Ba. {batch.BatchReference}/{receipt.ReceiptNumber}");
        _ = await ledger.PostAsync(
            new SourcePosting(
                JournalTypes.TreasuryRibaUnpaidFeeSource,
                receipt.Id,
                day,
                label,
                [Line(feeAccount, fee, 0m, label, batch.Currency), Line(bank, 0m, fee, label, batch.Currency)],
                EntryNumber: SourcePosting.NewEntryNumber("BNK")),
            cancellationToken).ConfigureAwait(false);
        account.ApplyMovement(-fee);
    }

    private async Task<RibaReceiptDto> HandleCoreAsync(MarkRibaReceiptUnpaidCommand command, CancellationToken cancellationToken)
    {
        var receipt = await repositories.Receipts.GetByIdAsync(command.ReceiptId, cancellationToken).ConfigureAwait(false)
            ?? throw RibaErrors.ReceiptNotFound();
        if (!string.Equals(receipt.Status, RibaReceiptStatuses.Presented, StringComparison.Ordinal) && !string.Equals(receipt.Status, RibaReceiptStatuses.Paid, StringComparison.Ordinal))
        {
            throw RibaErrors.ReceiptNotUnpayable();
        }

        var batch = await repositories.Batches.GetByIdAsync(receipt.PaymentBatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        var account = await repositories.BankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        await UndoCollectionAsync(receipt, account, cancellationToken).ConfigureAwait(false);
        var day = command.UnpaidAt.Value!.Value;
        var fee = command.Fee.Value is { } sent ? DocumentTotalsCalculator.Round(sent) : 0m;
        if (fee > 0m)
        {
            await PostFeeAsync(receipt, batch, account, day, fee, cancellationToken).ConfigureAwait(false);
        }

        repositories.BankAccounts.Update(account);
        receipt.MarkUnpaid(day, command.Reason.Value!, command.Fee.Value);
        repositories.Receipts.Update(receipt);
        await settler.SettleAsync(receipt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RibaPresenter.Present(receipt);
    }
}
