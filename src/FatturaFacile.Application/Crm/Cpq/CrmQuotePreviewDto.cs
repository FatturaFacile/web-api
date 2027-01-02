// <copyright file="CrmQuotePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>The price of a quote.</summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="Currency">The currency.</param>
/// <param name="RuleDiscountPercent">The discount of the pricing rule.</param>
/// <param name="ExtraDiscountPercent">The added discount.</param>
/// <param name="DiscountPercent">The total discount.</param>
/// <param name="NetTotal">The net total.</param>
/// <param name="RequiredApproverRole">The role that must approve, if any.</param>
public sealed record CrmQuotePreviewDto(
    decimal Quantity,
    decimal UnitPrice,
    string Currency,
    decimal RuleDiscountPercent,
    decimal ExtraDiscountPercent,
    decimal DiscountPercent,
    decimal NetTotal,
    string? RequiredApproverRole);
