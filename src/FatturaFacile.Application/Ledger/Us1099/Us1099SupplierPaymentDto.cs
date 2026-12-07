// <copyright file="Us1099SupplierPaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// A supplier payment that is not reported on a 1099 yet, as the picker of the payment form shows it.
/// </summary>
/// <param name="Id">The identifier of the supplier payment.</param>
/// <param name="PassiveInvoiceId">The supplier invoice it pays.</param>
/// <param name="InvoiceNumber">The number of the supplier invoice, or <see langword="null"/> when the invoice is gone.</param>
/// <param name="PaidAt">The day of the payment ("Y-m-d").</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency, or <see langword="null"/> when none is stored.</param>
/// <param name="Reference">The reference.</param>
public sealed record Us1099SupplierPaymentDto(
    Guid Id,
    Guid PassiveInvoiceId,
    string? InvoiceNumber,
    string PaidAt,
    string Amount,
    string? Currency,
    string? Reference)
{
    /// <summary>
    /// Builds the DTO of a supplier payment.
    /// </summary>
    /// <param name="payment">The supplier payment.</param>
    /// <param name="invoiceNumber">The number of the supplier invoice, if known.</param>
    /// <returns>The DTO.</returns>
    public static Us1099SupplierPaymentDto From(SupplierPayment payment, string? invoiceNumber)
    {
        ArgumentNullException.ThrowIfNull(payment);
        return new Us1099SupplierPaymentDto(
            payment.Id,
            payment.PassiveInvoiceId,
            invoiceNumber,
            LedgerDateFormat.Day(payment.PaidAt),
            VatSettlementDto.Two(payment.Amount),
            payment.Currency,
            payment.Reference);
    }
}
