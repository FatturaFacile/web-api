// <copyright file="SupplierPaymentJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Books the ledger entry of a payment made to a supplier (Laravel "PaymentLedgerService::postSupplierPayment"). A payment debits
/// the payables account, settling the open item of the received document, and credits the bank; a cash discount credits the cash
/// discount account instead, an adjustment the rounding account, and a credit note offset clears the payables of both documents.
/// A bank fee debits the bank charges. The consumed side of a credit note ("credit_used") books nothing, and neither does a
/// payment of a document (or against a credit note) that is not in the ledger. Foreign amounts carry the realised exchange
/// difference. The entry goes through <see cref="LedgerSourcePoster"/>, so a payment is booked once; a missing fiscal period, a
/// closed one or a lock refuses the payment with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The accounts of a money movement.</param>
/// <param name="exchange">The realised exchange difference.</param>
/// <param name="invoices">The received documents.</param>
public sealed class SupplierPaymentJournalPoster(
    LedgerSourcePoster poster,
    LedgerDefaultAccounts accounts,
    RealisedExchange exchange,
    IRepository<PassiveInvoice> invoices) : ISupplierPaymentJournalPoster
{
    private const string AdjustmentType = "adjustment";
    private const string SupplierPartner = "supplier";
    private const string EntryPrefix = "PAY";

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(PassiveInvoice invoice, SupplierPayment payment, Guid? bankLedgerAccountId, string? iban, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(payment);
        return PostCoreAsync(invoice, payment, bankLedgerAccountId, iban, cancellationToken);
    }

    private static bool Is(SupplierPayment payment, string type) => string.Equals(payment.Type, type, StringComparison.Ordinal);

    private async Task<Guid?> PostCoreAsync(PassiveInvoice invoice, SupplierPayment payment, Guid? bankLedgerAccountId, string? iban, CancellationToken cancellationToken)
    {
        if (Is(payment, SupplierPayment.CreditUsedType) || invoice.GlJournalEntryId is not { } invoiceEntry || payment.Amount <= 0m)
        {
            return null;
        }

        if (await poster.FindAsync(JournalTypes.SupplierPaymentSource, payment.Id, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            return existing.Id;
        }

        PassiveInvoice? creditNote = null;
        if (Is(payment, SupplierPayment.CreditOffsetType))
        {
            creditNote = payment.OffsetPassiveInvoiceId is { } offsetId
                ? await invoices.GetByIdAsync(offsetId, cancellationToken).ConfigureAwait(false)
                : null;
            if (creditNote?.GlJournalEntryId is null)
            {
                return null;
            }
        }

        var rate = await exchange.DocumentRateAsync(invoice.ExchangeRate, invoice.Currency, invoiceEntry, cancellationToken).ConfigureAwait(false);
        var paymentRate = await exchange.PaymentRateAsync(invoice.Currency, payment.PaidAt, rate, cancellationToken).ConfigureAwait(false);
        var lines = await LinesAsync(invoice, payment, creditNote, new Rates(rate, paymentRate), bankLedgerAccountId, iban, cancellationToken).ConfigureAwait(false);
        var balanced = await exchange.WithDifferenceAsync(lines, $"Exchange difference: Invoice {invoice.InvoiceNumber}", cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.SupplierPaymentSource,
                payment.Id,
                payment.PaidAt,
                $"Supplier payment: {invoice.InvoiceNumber}",
                balanced,
                invoice.InvoiceNumber,
                SourcePosting.NewEntryNumber(EntryPrefix)),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<IReadOnlyList<JournalPostingLine>> LinesAsync(
        PassiveInvoice invoice,
        SupplierPayment payment,
        PassiveInvoice? creditNote,
        Rates rates,
        Guid? bankLedgerAccountId,
        string? iban,
        CancellationToken cancellationToken)
    {
        var description = $"Supplier Payment: Invoice {invoice.InvoiceNumber}";
        JournalPostingLine Line(Guid account, bool debit, decimal rate, string text) => new()
        {
            AccountId = account,
            DebitAmount = debit ? payment.Amount : 0m,
            CreditAmount = debit ? 0m : payment.Amount,
            Currency = invoice.Currency,
            ExchangeRate = rate,
            Description = text,
        };

        async Task<Guid> BankAsync() =>
            bankLedgerAccountId ?? await accounts.BankAsync(invoice.Currency, iban, cancellationToken).ConfigureAwait(false);

        if (Is(payment, SupplierPayment.BankFeeType))
        {
            var charges = await accounts.BankChargesAsync(cancellationToken).ConfigureAwait(false);
            return
            [
                Line(charges, debit: true, rates.Payment, $"Bank charges: Invoice {invoice.InvoiceNumber}"),
                Line(await BankAsync().ConfigureAwait(false), debit: false, rates.Payment, description),
            ];
        }

        var payables = await accounts.PayablesAsync(cancellationToken).ConfigureAwait(false);
        var settlement = Line(payables, debit: true, rates.Document, description) with
        {
            PartnerType = SupplierPartner,
            PartnerId = invoice.SupplierId,
            SettlesEntryId = invoice.GlJournalEntryId,
        };
        if (creditNote is not null)
        {
            return
            [
                settlement,
                Line(payables, debit: false, rates.Document, $"Credit note offset: Invoice {invoice.InvoiceNumber} / {creditNote.InvoiceNumber}") with
                {
                    PartnerType = SupplierPartner,
                    PartnerId = invoice.SupplierId,
                    SettlesEntryId = creditNote.GlJournalEntryId,
                },
            ];
        }

        if (Is(payment, SupplierPayment.CashDiscountType))
        {
            var discount = await accounts.CashDiscountReceivedAsync(cancellationToken).ConfigureAwait(false);
            return [settlement, Line(discount, debit: false, rates.Payment, $"Cash discount: Invoice {invoice.InvoiceNumber}")];
        }

        var counter = Is(payment, AdjustmentType)
            ? await accounts.RoundingAsync(cancellationToken).ConfigureAwait(false)
            : await BankAsync().ConfigureAwait(false);
        return [settlement, Line(counter, debit: false, rates.Payment, description)];
    }

    private sealed record Rates(decimal Document, decimal Payment);
}
