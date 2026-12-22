// <copyright file="SelfInvoiceLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>A line of a self-invoice as the user sends it.</summary>
public sealed record SelfInvoiceLineInput
{
    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the nature of the transaction; the one of the document when not sent.</summary>
    public string? TransactionNature { get; init; }

    /// <summary>Gets the quantity; one when not sent.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the unit price in the original currency.</summary>
    public decimal? UnitPriceOriginal { get; init; }

    /// <summary>Gets the taxable amount in the original currency; the quantity times the unit price when not sent.</summary>
    public decimal? TaxableAmountOriginal { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets the VAT nature of a line without VAT; N2.2 when not sent.</summary>
    public string? VatNature { get; init; }

    /// <summary>Gets the percentage of the VAT that can be deducted.</summary>
    public decimal? DeductibilityPercent { get; init; }

    /// <summary>Gets the normative reference.</summary>
    public string? NormativeReference { get; init; }
}
