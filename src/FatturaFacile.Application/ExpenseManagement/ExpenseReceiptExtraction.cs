// <copyright file="ExpenseReceiptExtraction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The fields read from the text of a receipt.</summary>
/// <param name="MerchantName">The merchant.</param>
/// <param name="MerchantTaxId">The tax identifier of the merchant.</param>
/// <param name="ExpenseDate">The day of the purchase.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="Currency">The currency.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="VatAmount">The VAT amount.</param>
public sealed record ExpenseReceiptExtraction(
    string? MerchantName,
    string? MerchantTaxId,
    DateOnly? ExpenseDate,
    decimal? TotalAmount,
    string? Currency,
    decimal? VatRate,
    decimal? VatAmount)
{
    /// <summary>Gets the extraction of a receipt without text: nothing was found.</summary>
    public static ExpenseReceiptExtraction Empty { get; } = new(
        MerchantName: null,
        MerchantTaxId: null,
        ExpenseDate: null,
        TotalAmount: null,
        Currency: null,
        VatRate: null,
        VatAmount: null);
}
