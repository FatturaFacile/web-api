// <copyright file="OssReturnLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A line of a return.</summary>
public sealed class OssReturnLineDto
{
    /// <summary>Gets or sets the line.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the Member State of consumption.</summary>
    public string CountryIso2 { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string TaxCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate.</summary>
    public decimal VatRateApplied { get; set; }

    /// <summary>Gets or sets the base.</summary>
    public decimal TaxableBaseEur { get; set; }

    /// <summary>Gets or sets the VAT.</summary>
    public decimal VatAmountEur { get; set; }

    /// <summary>Gets or sets the number of documents.</summary>
    public int InvoiceCount { get; set; }
}
