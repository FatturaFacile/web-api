// <copyright file="ISupplierPaymentJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Books the ledger entry of a payment made to a supplier (see <see cref="SupplierPaymentJournalPoster"/>). The consumers depend
/// on this abstraction.
/// </summary>
public interface ISupplierPaymentJournalPoster
{
    /// <summary>
    /// Books the entry of a payment.
    /// </summary>
    /// <param name="invoice">The received document the payment settles.</param>
    /// <param name="payment">The payment.</param>
    /// <param name="bankLedgerAccountId">The ledger account of the bank that paid, if known.</param>
    /// <param name="iban">The IBAN of the bank that paid, used to find its ledger account when none is given.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the payment books nothing.</returns>
    public Task<Guid?> PostAsync(PassiveInvoice invoice, SupplierPayment payment, Guid? bankLedgerAccountId, string? iban, CancellationToken cancellationToken);
}
