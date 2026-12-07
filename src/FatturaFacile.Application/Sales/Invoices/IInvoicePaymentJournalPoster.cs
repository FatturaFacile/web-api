// <copyright file="IInvoicePaymentJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Books the ledger entry of a customer receipt (see <see cref="InvoicePaymentJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface IInvoicePaymentJournalPoster
{
    /// <summary>
    /// Books the entry of a receipt.
    /// </summary>
    /// <param name="invoice">The invoice the receipt pays.</param>
    /// <param name="payment">The receipt.</param>
    /// <param name="bankAccountId">The ledger account of the bank that received the money, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the receipt books nothing.</returns>
    public Task<Guid?> PostAsync(Invoice invoice, InvoicePayment payment, Guid? bankAccountId, CancellationToken cancellationToken);
}
