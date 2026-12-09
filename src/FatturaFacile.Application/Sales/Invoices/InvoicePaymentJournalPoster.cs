// <copyright file="InvoicePaymentJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Books the ledger entry of a customer receipt (Laravel "PaymentLedgerService::postCustomerPayment"): the money account (bank,
/// cash, bank charges for a fee, rounding for an adjustment) is debited at the rate of the payment day and the receivables account
/// is credited at the rate of the invoice, settling the open item of the invoice; the realised exchange difference closes the entry.
/// A receipt of an invoice that is not in the ledger yet books nothing and waits (see <see cref="WaitingInvoicePayments"/>). The
/// entry goes through <see cref="LedgerSourcePoster"/>, so a receipt is booked once; a missing fiscal period, a closed one or a
/// lock refuses the receipt with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The accounts of a money movement.</param>
/// <param name="exchange">The realised exchange difference.</param>
public sealed class InvoicePaymentJournalPoster(LedgerSourcePoster poster, LedgerDefaultAccounts accounts, RealisedExchange exchange) : IInvoicePaymentJournalPoster
{
    private const string AdjustmentType = "adjustment";
    private const string CustomerPartner = "customer";
    private const string EntryPrefix = "PAY";

    private static readonly string[] CashMethods = ["cash", "contanti", "MP01"];

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(Invoice invoice, InvoicePayment payment, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(payment);
        return PostCoreAsync(invoice, payment, bankAccountId, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(Invoice invoice, InvoicePayment payment, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        if (invoice.JournalEntryId is not { } invoiceEntry || payment.Amount <= 0m)
        {
            return null;
        }

        if (await poster.FindAsync(JournalTypes.CustomerPaymentSource, payment.Id, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            return existing.Id;
        }

        var money = await MoneyAccountAsync(invoice, payment, bankAccountId, cancellationToken).ConfigureAwait(false);
        var receivables = await accounts.ReceivablesAsync(cancellationToken).ConfigureAwait(false);
        var documentRate = await exchange.DocumentRateAsync(invoice.ExchangeRate, invoice.Currency, invoiceEntry, cancellationToken).ConfigureAwait(false);
        var paymentRate = await exchange.PaymentRateAsync(invoice.Currency, payment.PaidAt, documentRate, cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] lines =
        [
            new() { AccountId = money, DebitAmount = payment.Amount, Currency = invoice.Currency, ExchangeRate = paymentRate, Description = $"Collection: Invoice {invoice.InvoiceNumber}" },
            new()
            {
                AccountId = receivables,
                CreditAmount = payment.Amount,
                Currency = invoice.Currency,
                ExchangeRate = documentRate,
                Description = $"AR Settlement: Invoice {invoice.InvoiceNumber}",
                PartnerType = CustomerPartner,
                PartnerId = invoice.ContactId,
                SettlesEntryId = invoiceEntry,
            },
        ];
        var balanced = await exchange.WithDifferenceAsync(lines, $"Exchange difference: Invoice {invoice.InvoiceNumber}", cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.CustomerPaymentSource,
                payment.Id,
                payment.PaidAt,
                $"Collection: {invoice.InvoiceNumber}",
                balanced,
                invoice.InvoiceNumber,
                SourcePosting.NewEntryNumber(EntryPrefix)),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private Task<Guid> MoneyAccountAsync(Invoice invoice, InvoicePayment payment, Guid? bankAccountId, CancellationToken cancellationToken) =>
        payment.Type switch
        {
            InvoicePayment.TypeBankFee => accounts.BankChargesAsync(cancellationToken),
            AdjustmentType => accounts.RoundingAsync(cancellationToken),
            _ => CashSideAsync(invoice, payment, bankAccountId, cancellationToken),
        };

    private async Task<Guid> CashSideAsync(Invoice invoice, InvoicePayment payment, Guid? bankAccountId, CancellationToken cancellationToken) =>
        CashMethods.Contains(payment.PaymentMethod, StringComparer.Ordinal)
            ? await accounts.CashAsync(cancellationToken).ConfigureAwait(false)
            : bankAccountId ?? await accounts.BankAsync(invoice.Currency, iban: null, cancellationToken).ConfigureAwait(false);
}
