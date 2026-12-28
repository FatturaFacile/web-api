// <copyright file="TaxRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A rule of the decision matrix in the requested language.</summary>
/// <param name="Id">The rule.</param>
/// <param name="RuleKey">The stable key.</param>
/// <param name="PriorityOrder">The evaluation order.</param>
/// <param name="SellerFiscalCountry">The seller scope.</param>
/// <param name="ShipFromCountry">The departure scope.</param>
/// <param name="ShipToCountry">The destination scope.</param>
/// <param name="BuyerType">The buyer type.</param>
/// <param name="ProductTaxGroup">The product group.</param>
/// <param name="RequiresOssThresholdExceeded">The required OSS threshold state.</param>
/// <param name="RequiresChMailOrderThresholdExceeded">The required mail-order threshold state.</param>
/// <param name="RequiresValidVies">The required VIES validity.</param>
/// <param name="MaxConsignmentValueEur">The highest consignment value.</param>
/// <param name="ResolvedVatCode">The VAT code put on the document.</param>
/// <param name="RateResolution">How the rate is found.</param>
/// <param name="Regime">The regime.</param>
/// <param name="HandlingFlags">The handling flags.</param>
/// <param name="IsActive">Whether it is evaluated.</param>
/// <param name="IsGlobal">Whether it is shared reference data.</param>
/// <param name="RuleName">The name.</param>
/// <param name="ExplanationTemplate">The explanation template.</param>
public sealed record TaxRuleDto(
    Guid Id,
    string RuleKey,
    int PriorityOrder,
    string SellerFiscalCountry,
    string ShipFromCountry,
    string ShipToCountry,
    string? BuyerType,
    string? ProductTaxGroup,
    bool? RequiresOssThresholdExceeded,
    bool? RequiresChMailOrderThresholdExceeded,
    bool? RequiresValidVies,
    decimal? MaxConsignmentValueEur,
    string? ResolvedVatCode,
    string RateResolution,
    string? Regime,
    IReadOnlyList<string> HandlingFlags,
    bool IsActive,
    bool IsGlobal,
    string RuleName,
    string ExplanationTemplate);
