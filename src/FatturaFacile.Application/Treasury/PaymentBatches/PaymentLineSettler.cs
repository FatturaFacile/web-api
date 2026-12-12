// <copyright file="PaymentLineSettler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Makes the payments the bank executed real (Laravel "TreasuryAccountingListener::handlePaymentExecuted" and the balance update of
/// "PaymentFactoryService"): each payment settles its supplier invoice and is booked in the ledger, the sum leaves the balance of the bank
/// account, and the early payment discounts of the invoices are taken. The changes are not saved here.
/// </summary>
/// <param name="lines">The payments.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="recorder">The supplier payment recorder.</param>
/// <param name="journal">The ledger entry of a supplier payment.</param>
/// <param name="discounts">The early payment discounts.</param>
public sealed class PaymentLineSettler(
    IRepository<PaymentLine> lines,
    IRepository<BankAccount> bankAccounts,
    IRepository<PassiveInvoice> invoices,
    SupplierPaymentRecorder recorder,
    ISupplierPaymentJournalPoster journal,
    PaymentProposalDiscounts discounts)
{
    private const int ReferenceMaxLength = 100;

    /// <summary>
    /// Settles the executed payments of a batch.
    /// </summary>
    /// <param name="batch">The batch.</param>
    /// <param name="executed">The payments the bank executed.</param>
    /// <param name="outcome">The answer of the bank.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the payments are settled.</returns>
    public Task SettleAsync(PaymentBatch batch, IReadOnlyList<PaymentLine> executed, PaymentBankOutcome outcome, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(executed);
        ArgumentNullException.ThrowIfNull(outcome);
        return SettleCoreAsync(batch, executed, outcome, cancellationToken);
    }

    private static string? Shorten(string? text) => text is { Length: > ReferenceMaxLength } ? text[..ReferenceMaxLength] : text;

    private async Task SettleCoreAsync(PaymentBatch batch, IReadOnlyList<PaymentLine> executed, PaymentBankOutcome outcome, CancellationToken cancellationToken)
    {
        var account = await bankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var invoiceIds = executed.Where(l => l.InvoiceId is not null).Select(l => l.InvoiceId!.Value).Distinct().ToList();
        Dictionary<Guid, PassiveInvoice> stored = [];
        if (invoiceIds.Count > 0)
        {
            stored = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        }

        var note = "Payment batch " + batch.BatchReference;
        foreach (var line in executed)
        {
            line.Execute();
            lines.Update(line);
            if (line.InvoiceId is { } invoiceId && stored.TryGetValue(invoiceId, out var invoice))
            {
                var payment = await recorder.RecordAsync(invoice, line.Amount, outcome.ValueDate, SupplierPayment.PaymentType, note, cancellationToken).ConfigureAwait(false);
                payment.SetDetails(invoice.Currency, Shorten(outcome.BankReference), note);
                _ = await journal.PostAsync(invoice, payment, account.GlAccountId, account.Iban, cancellationToken).ConfigureAwait(false);
            }
        }

        account.ApplyMovement(-executed.Sum(l => l.Amount));
        bankAccounts.Update(account);
        await discounts.TakeAsync(batch, stored, outcome.ValueDate, cancellationToken).ConfigureAwait(false);
        foreach (var invoice in stored.Values)
        {
            invoices.Update(invoice);
        }
    }
}
