// <copyright file="SelfInvoiceLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>A line of a self-invoice.</summary>
public sealed record SelfInvoiceLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position.</summary>
    public int LineNumber { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the nature of the transaction.</summary>
    public string TransactionNature { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit price in the original currency.</summary>
    public decimal UnitPriceOriginal { get; init; }

    /// <summary>Gets the unit price in euro.</summary>
    public decimal UnitPriceEur { get; init; }

    /// <summary>Gets the taxable amount in the original currency.</summary>
    public decimal TaxableAmountOriginal { get; init; }

    /// <summary>Gets the taxable amount in euro.</summary>
    public decimal TaxableAmountEur { get; init; }

    /// <summary>Gets the VAT nature of the supplier invoice.</summary>
    public string? SourceVatNature { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal VatRate { get; init; }

    /// <summary>Gets the VAT nature of a line without VAT.</summary>
    public string? VatNature { get; init; }

    /// <summary>Gets the VAT in euro.</summary>
    public decimal VatAmountEur { get; init; }

    /// <summary>Gets the percentage of the VAT that can be deducted.</summary>
    public decimal DeductibilityPercent { get; init; }

    /// <summary>Gets the VAT that can be deducted.</summary>
    public decimal DeductibleVatEur { get; init; }

    /// <summary>Gets the VAT that cannot be deducted.</summary>
    public decimal NonDeductibleVatEur { get; init; }

    /// <summary>Gets the normative reference.</summary>
    public string? NormativeReference { get; init; }
}
