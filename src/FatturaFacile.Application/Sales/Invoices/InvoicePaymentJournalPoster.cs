// <copyright file="InvoicePaymentJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Books the ledger entry of a customer receipt (Laravel "RecordCustomerPayment"): the bank account that received the money (a ledger
/// account) is debited and the trade receivables account is credited; the credit line carries the customer and settles the open
/// item that the posting of the invoice opened. A receipt that names no bank account books nothing (the cash side is unknown until
/// the banking slice, which is not ported, reconciles it), and neither does the fee a bank kept out of a credit. The entry goes
/// through <see cref="LedgerSourcePoster"/>, so a receipt is booked once; a missing role account, fiscal period or lock refuses the
/// receipt with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="roles">The default posting accounts.</param>
public sealed class InvoicePaymentJournalPoster(LedgerSourcePoster poster, LedgerPostingAccounts roles) : IInvoicePaymentJournalPoster
{
    /// <inheritdoc/>
    public Task<Guid?> PostAsync(Invoice invoice, InvoicePayment payment, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(payment);
        return PostCoreAsync(invoice, payment, bankAccountId, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(Invoice invoice, InvoicePayment payment, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        if (bankAccountId is not { } bank || !string.Equals(payment.Type, InvoicePayment.TypePayment, StringComparison.Ordinal))
        {
            return null;
        }

        var receivables = await roles.RequireAsync(PostingAccountRoles.Receivables, cancellationToken).ConfigureAwait(false);
        var label = $"Receipt of invoice {invoice.InvoiceNumber}";
        JournalPostingLine[] lines =
        [
            new() { AccountId = bank, DebitAmount = payment.Amount, Currency = invoice.Currency, ExchangeRate = invoice.ExchangeRate, Description = label },
            new()
            {
                AccountId = receivables.Id,
                CreditAmount = payment.Amount,
                Currency = invoice.Currency,
                ExchangeRate = invoice.ExchangeRate,
                Description = label,
                PartnerType = "customer",
                PartnerId = invoice.ContactId,
                SettlesEntryId = invoice.JournalEntryId,
            },
        ];
        var posted = await poster.PostAsync(new SourcePosting(JournalTypes.CustomerPaymentSource, payment.Id, payment.PaidAt, label, lines, payment.Reference), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
