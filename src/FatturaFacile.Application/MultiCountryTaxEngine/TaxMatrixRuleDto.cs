// <copyright file="TaxMatrixRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>A rule of the matrix.</summary>
public sealed class TaxMatrixRuleDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the company; empty for the shared catalogue.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the rule code.</summary>
    public string RuleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the seller country.</summary>
    public string SellerCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the buyer country.</summary>
    public string? BuyerCountry { get; set; }

    /// <summary>Gets or sets the buyer group.</summary>
    public string? BuyerCountryGroup { get; set; }

    /// <summary>Gets or sets the buyer type.</summary>
    public string BuyerType { get; set; } = string.Empty;

    /// <summary>Gets or sets the VAT validation status.</summary>
    public string VatValidationStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the product category.</summary>
    public string ProductCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the regime.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate type.</summary>
    public string RateType { get; set; } = string.Empty;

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

    /// <summary>Gets or sets the threshold.</summary>
    public decimal? ThresholdAmount { get; set; }

    /// <summary>Gets or sets the threshold currency.</summary>
    public string? ThresholdCurrency { get; set; }

    /// <summary>Gets or sets the priority.</summary>
    public int Priority { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is evaluated.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the creation time.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets the last change.</summary>
    public DateTime? UpdatedAt { get; set; }
}
