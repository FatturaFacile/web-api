// <copyright file="CommercialDocumentLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A line of a commercial document.</summary>
public sealed record CommercialDocumentLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the corrected sale line.</summary>
    public Guid? SourceLineId { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit price without VAT.</summary>
    public decimal UnitPrice { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal TaxRate { get; init; }

    /// <summary>Gets the VAT nature.</summary>
    public string? VatNature { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal NetAmount { get; init; }

    /// <summary>Gets the VAT amount.</summary>
    public decimal TaxAmount { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossAmount { get; init; }
}
