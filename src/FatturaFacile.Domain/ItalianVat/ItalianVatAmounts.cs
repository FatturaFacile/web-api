// <copyright file="ItalianVatAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The signed amounts of a VAT register line.
/// </summary>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="VatAmount">The VAT.</param>
/// <param name="VatNature">The nature of an operation without VAT.</param>
/// <param name="GrossAmount">The taxable amount plus VAT.</param>
/// <param name="DeductionPercentage">The percentage of the VAT that is deductible.</param>
/// <param name="DeductibleVat">The deductible VAT (purchases only).</param>
/// <param name="NonDeductibleVat">The non-deductible VAT (purchases only).</param>
/// <param name="NonDeductibleReason">The reason of the non-deductibility.</param>
public sealed record ItalianVatAmounts(
    decimal TaxableAmount,
    decimal VatRate,
    decimal VatAmount,
    string? VatNature,
    decimal GrossAmount,
    decimal DeductionPercentage,
    decimal DeductibleVat,
    decimal NonDeductibleVat,
    string? NonDeductibleReason)
{
    /// <summary>
    /// Gives the opposite amounts, used to reverse a line; the rates and the codes are unchanged.
    /// </summary>
    /// <returns>The opposite amounts.</returns>
    public ItalianVatAmounts Reversed() => this with
    {
        TaxableAmount = -TaxableAmount,
        VatAmount = -VatAmount,
        GrossAmount = -GrossAmount,
        DeductibleVat = -DeductibleVat,
        NonDeductibleVat = -NonDeductibleVat,
    };
}
