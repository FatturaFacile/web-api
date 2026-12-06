// <copyright file="SbcFranchisingAffiliateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.FranchisingAffiliates;

/// <summary>
/// A franchising affiliate, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="AffiliateCode">The affiliate code.</param>
/// <param name="FranchisorBrand">The franchisor brand.</param>
/// <param name="StoreName">The store name.</param>
/// <param name="Country">The country.</param>
/// <param name="Currency">The currency.</param>
/// <param name="SellOutTurnover">The sell out turnover.</param>
/// <param name="RoyaltyRatePct">The royalty rate percentage.</param>
/// <param name="MarketingFundRatePct">The marketing fund rate percentage.</param>
/// <param name="CalculatedRoyaltyAmount">The calculated royalty amount.</param>
/// <param name="CalculatedMarketingFundAmount">The calculated marketing fund amount.</param>
/// <param name="TotalFeeInvoiceable">The total fee invoiceable.</param>
/// <param name="PushedPriceListVersion">The pushed price list version.</param>
/// <param name="NetworkAvgTurnover">The network avg turnover.</param>
/// <param name="BenchmarkIndexPct">The benchmark index percentage.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcFranchisingAffiliateDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    string AffiliateCode,
    string FranchisorBrand,
    string StoreName,
    string Country,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal SellOutTurnover,
    [property: FixedScaleDecimal(2)] decimal RoyaltyRatePct,
    [property: FixedScaleDecimal(2)] decimal MarketingFundRatePct,
    [property: FixedScaleDecimal(2)] decimal CalculatedRoyaltyAmount,
    [property: FixedScaleDecimal(2)] decimal CalculatedMarketingFundAmount,
    [property: FixedScaleDecimal(2)] decimal TotalFeeInvoiceable,
    string PushedPriceListVersion,
    [property: FixedScaleDecimal(2)] decimal NetworkAvgTurnover,
    [property: FixedScaleDecimal(2)] decimal BenchmarkIndexPct,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
