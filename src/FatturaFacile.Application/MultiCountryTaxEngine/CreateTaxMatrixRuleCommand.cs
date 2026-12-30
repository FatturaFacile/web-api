// <copyright file="CreateTaxMatrixRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Stores a rule private to the company.</summary>
public sealed record CreateTaxMatrixRuleCommand : IRequest<TaxMatrixRuleDto>
{
    /// <summary>Gets the rule code.</summary>
    public string? RuleCode { get; init; }

    /// <summary>Gets the seller country.</summary>
    public string? SellerCountry { get; init; }

    /// <summary>Gets the buyer country.</summary>
    public string? BuyerCountry { get; init; }

    /// <summary>Gets the buyer country group.</summary>
    public string? BuyerCountryGroup { get; init; }

    /// <summary>Gets the buyer type.</summary>
    public string? BuyerType { get; init; }

    /// <summary>Gets the VAT validation status.</summary>
    public string? VatValidationStatus { get; init; }

    /// <summary>Gets the product category.</summary>
    public string? ProductCategory { get; init; }

    /// <summary>Gets the regime.</summary>
    public string? Regime { get; init; }

    /// <summary>Gets the rate type.</summary>
    public string? RateType { get; init; }

    /// <summary>Gets the UNCL5305 category.</summary>
    public string? Uncl5305CategoryCode { get; init; }

    /// <summary>Gets the "Natura" code.</summary>
    public string? NaturaIvaCode { get; init; }

    /// <summary>Gets the VATEX code.</summary>
    public string? VatexCode { get; init; }

    /// <summary>Gets the exemption reason key.</summary>
    public string? ExemptionReasonKey { get; init; }

    /// <summary>Gets the legal notice key.</summary>
    public string? LegalNoticeKey { get; init; }

    /// <summary>Gets the threshold.</summary>
    public decimal? ThresholdAmount { get; init; }

    /// <summary>Gets the threshold currency.</summary>
    public string? ThresholdCurrency { get; init; }

    /// <summary>Gets the priority.</summary>
    public int? Priority { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }
}
