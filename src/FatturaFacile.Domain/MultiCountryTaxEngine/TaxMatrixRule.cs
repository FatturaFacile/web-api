// <copyright file="TaxMatrixRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>A rule of the multi-country tax rule matrix ("tax_rule_matrices"); shared or private to a company.</summary>
public sealed class TaxMatrixRule : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the rule code.</summary>
    public string RuleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of the seller.</summary>
    public string SellerCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of the buyer; empty matches the group.</summary>
    public string? BuyerCountry { get; set; }

    /// <summary>Gets or sets the buyer country group.</summary>
    public string? BuyerCountryGroup { get; set; }

    /// <summary>Gets or sets the buyer type.</summary>
    public string BuyerType { get; set; } = "ANY";

    /// <summary>Gets or sets the required VAT validation status.</summary>
    public string VatValidationStatus { get; set; } = "ANY";

    /// <summary>Gets or sets the product category.</summary>
    public string ProductCategory { get; set; } = "ANY";

    /// <summary>Gets or sets the tax regime.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate type.</summary>
    public string RateType { get; set; } = "standard";

    /// <summary>Gets or sets the UNCL5305 category.</summary>
    public string Uncl5305CategoryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the Italian "Natura" code.</summary>
    public string? NaturaIvaCode { get; set; }

    /// <summary>Gets or sets the VATEX exemption code.</summary>
    public string? VatexCode { get; set; }

    /// <summary>Gets or sets the translation key of the exemption reason.</summary>
    public string? ExemptionReasonKey { get; set; }

    /// <summary>Gets or sets the translation key of the legal notice.</summary>
    public string? LegalNoticeKey { get; set; }

    /// <summary>Gets or sets the yearly sales the rule requires.</summary>
    public decimal? ThresholdAmount { get; set; }

    /// <summary>Gets or sets the currency of the threshold.</summary>
    public string? ThresholdCurrency { get; set; }

    /// <summary>Gets or sets the evaluation order; the lowest wins.</summary>
    public int Priority { get; set; } = 100;

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is evaluated.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
