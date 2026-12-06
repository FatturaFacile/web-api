// <copyright file="SbcFranchisingAffiliateListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.FranchisingAffiliates;

/// <summary>
/// Listing rules of the franchising affiliate records: the grid columns and the order.
/// </summary>
public sealed class SbcFranchisingAffiliateListing : ISbcListing<SbcFranchisingAffiliate>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcFranchisingAffiliate> Columns { get; } = new GridColumnMap<SbcFranchisingAffiliate>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("affiliate_code", e => e.AffiliateCode)
        .Add("franchisor_brand", e => e.FranchisorBrand)
        .Add("store_name", e => e.StoreName)
        .Add("country", e => e.Country)
        .Add("currency", e => e.Currency)
        .Add("sell_out_turnover", e => e.SellOutTurnover)
        .Add("royalty_rate_pct", e => e.RoyaltyRatePct)
        .Add("marketing_fund_rate_pct", e => e.MarketingFundRatePct)
        .Add("calculated_royalty_amount", e => e.CalculatedRoyaltyAmount)
        .Add("calculated_marketing_fund_amount", e => e.CalculatedMarketingFundAmount)
        .Add("total_fee_invoiceable", e => e.TotalFeeInvoiceable)
        .Add("pushed_price_list_version", e => e.PushedPriceListVersion)
        .Add("network_avg_turnover", e => e.NetworkAvgTurnover)
        .Add("benchmark_index_pct", e => e.BenchmarkIndexPct)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcFranchisingAffiliate> Order(IQueryable<SbcFranchisingAffiliate> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
