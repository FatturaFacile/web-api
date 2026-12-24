// <copyright file="TaxResolutionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The resolved tax regime and amounts of a supply.</summary>
public sealed class TaxResolutionDto
{
    /// <summary>Gets or sets the regime.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the label key of the regime.</summary>
    public string RegimeLabelKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the country whose rate applies.</summary>
    public string AppliedCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate type.</summary>
    public string RateType { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate in percent.</summary>
    public decimal RatePercentage { get; set; }

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the gross amount.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the UNCL5305 category.</summary>
    public string Uncl5305CategoryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the "Natura" code.</summary>
    public string? NaturaIvaCode { get; set; }

    /// <summary>Gets or sets the VATEX code.</summary>
    public string? VatexCode { get; set; }

    /// <summary>Gets or sets the exemption reason key.</summary>
    public string? ExemptionReasonKey { get; set; }

    /// <summary>Gets or sets the legal notice key.</summary>
    public string? LegalNoticeKey { get; set; }

    /// <summary>Gets or sets the legal reference of the rate.</summary>
    public string? LegalReference { get; set; }

    /// <summary>Gets or sets the supply date.</summary>
    public DateOnly SupplyDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the category codes follow EN 16931.</summary>
    public bool En16931Compliant { get; set; } = true;

    /// <summary>Gets or sets the check of the buyer number.</summary>
    public VatValidationDto? VatValidation { get; set; }
}
