// <copyright file="SupplierPaymentJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Books the ledger entry of a payment made to a supplier (Laravel "RecordSupplierPayment"): the trade payables account is
/// debited for the supplier, settling the open item that the posting of the received document opened, and the bank account that
/// paid (a ledger account) is credited. A payment whose bank ledger account is unknown books nothing, and neither does a payment
/// that is not a plain payment (a bank fee, a cash discount, a credit offset). The entry goes through
/// <see cref="LedgerSourcePoster"/>, so a payment is booked once; a missing role account, fiscal period or lock refuses the
/// payment with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="roles">The default posting accounts.</param>
public sealed class SupplierPaymentJournalPoster(LedgerSourcePoster poster, LedgerPostingAccounts roles) : ISupplierPaymentJournalPoster
{
    /// <inheritdoc/>
    public Task<Guid?> PostAsync(PassiveInvoice invoice, SupplierPayment payment, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(payment);
        return PostCoreAsync(invoice, payment, bankLedgerAccountId, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(PassiveInvoice invoice, SupplierPayment payment, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        if (bankLedgerAccountId is not { } bank || !string.Equals(payment.Type, SupplierPayment.PaymentType, StringComparison.Ordinal) || payment.Amount <= 0m)
        {
            return null;
        }

        var payables = await roles.RequireAsync(PostingAccountRoles.Payables, cancellationToken).ConfigureAwait(false);
        var label = $"Payment of supplier invoice {invoice.InvoiceNumber}";
        JournalPostingLine[] lines =
        [
            new()
            {
                AccountId = payables.Id,
                DebitAmount = payment.Amount,
                Currency = invoice.Currency,
                ExchangeRate = invoice.ExchangeRate,
                Description = label,
                PartnerType = "supplier",
                PartnerId = invoice.SupplierId,
                SettlesEntryId = invoice.GlJournalEntryId,
            },
            new() { AccountId = bank, CreditAmount = payment.Amount, Currency = invoice.Currency, ExchangeRate = invoice.ExchangeRate, Description = label },
        ];
        var posted = await poster.PostAsync(new SourcePosting(JournalTypes.SupplierPaymentSource, payment.Id, payment.PaidAt, label, lines, payment.Reference), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
