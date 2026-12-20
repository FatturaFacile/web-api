// <copyright file="SelfInvoiceLineDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>A line of a self-invoice before the amounts in euro are computed.</summary>
/// <param name="LineNumber">The position.</param>
/// <param name="Description">The description.</param>
/// <param name="TransactionNature">The nature of the transaction.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPriceOriginal">The unit price in the original currency.</param>
/// <param name="TaxableAmountOriginal">The taxable amount in the original currency.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="DeductibilityPercent">The percentage of the VAT that can be deducted.</param>
public sealed record SelfInvoiceLineDraft(
    int LineNumber,
    string Description,
    string TransactionNature,
    decimal Quantity,
    decimal UnitPriceOriginal,
    decimal TaxableAmountOriginal,
    decimal VatRate,
    decimal DeductibilityPercent)
{
    /// <summary>Gets the line of the supplier invoice it comes from.</summary>
    public Guid? PassiveInvoiceLineId { get; init; }

    /// <summary>Gets the VAT nature of the line of the supplier invoice.</summary>
    public string? SourceVatNature { get; init; }

    /// <summary>Gets the VAT nature of a line without VAT.</summary>
    public string? VatNature { get; init; }

    /// <summary>Gets the cost account.</summary>
    public Guid? CostAccountId { get; init; }

    /// <summary>Gets the normative reference.</summary>
    public string? NormativeReference { get; init; }
}
