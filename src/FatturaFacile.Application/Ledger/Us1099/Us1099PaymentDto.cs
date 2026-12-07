// <copyright file="Us1099PaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// A 1099 payment as the API returns it: the amount is a fixed-decimal text and the day is "Y-m-d".
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="RecipientId">The recipient.</param>
/// <param name="SupplierPaymentId">The supplier payment the amount comes from, or <see langword="null"/>.</param>
/// <param name="PaidOn">The day of the payment.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="FormType">The form.</param>
/// <param name="Box">The box.</param>
/// <param name="PaymentMethod">The payment method.</param>
/// <param name="Reference">The reference.</param>
public sealed record Us1099PaymentDto(
    Guid Id,
    Guid RecipientId,
    Guid? SupplierPaymentId,
    string PaidOn,
    string Amount,
    string Currency,
    string FormType,
    string Box,
    string? PaymentMethod,
    string? Reference)
{
    /// <summary>
    /// Builds the DTO of a payment.
    /// </summary>
    /// <param name="payment">The payment.</param>
    /// <returns>The DTO.</returns>
    public static Us1099PaymentDto From(Us1099Payment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);
        return new Us1099PaymentDto(
            payment.Id,
            payment.RecipientId,
            payment.SupplierPaymentId,
            LedgerDateFormat.Day(payment.PaidOn),
            VatSettlementDto.Two(payment.Amount),
            payment.Currency,
            payment.FormType,
            payment.Box,
            payment.PaymentMethod,
            payment.Reference);
    }
}
