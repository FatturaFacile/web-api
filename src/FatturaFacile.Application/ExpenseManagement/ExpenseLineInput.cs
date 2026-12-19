// <copyright file="ExpenseLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The fields of an expense line as the client sends them.</summary>
/// <param name="ExpenseDate">The day of the expense.</param>
/// <param name="CategoryId">The category.</param>
/// <param name="MerchantName">The merchant.</param>
/// <param name="MerchantTaxId">The tax id of the merchant.</param>
/// <param name="Description">The description.</param>
/// <param name="OriginalAmount">The gross amount in the currency of the receipt.</param>
/// <param name="OriginalCurrency">The currency of the receipt.</param>
/// <param name="ExchangeRate">The rate to the currency of the report (needed when the currencies differ).</param>
/// <param name="ExchangeRateDate">The day of the rate.</param>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="VatAmount">The VAT amount in the currency of the receipt (derived from the rate when not sent).</param>
/// <param name="PaymentMethod">The payment method.</param>
/// <param name="CorporateCardTransactionId">The card statement line that paid the expense.</param>
/// <param name="IsTraceablePayment">Whether the payment is traceable.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="BillableToCustomer">Whether the cost is billed to the customer.</param>
/// <param name="ReceiptId">The scanned receipt.</param>
public sealed record ExpenseLineInput(
    DateOnly? ExpenseDate,
    Guid? CategoryId,
    string? MerchantName,
    string? MerchantTaxId,
    string? Description,
    decimal? OriginalAmount,
    string? OriginalCurrency,
    decimal? ExchangeRate,
    DateOnly? ExchangeRateDate,
    decimal? VatRate,
    decimal? VatAmount,
    string? PaymentMethod,
    Guid? CorporateCardTransactionId,
    bool? IsTraceablePayment,
    Guid? ProjectId,
    bool? BillableToCustomer,
    Guid? ReceiptId);
