// <copyright file="SbcMarketingCampaignListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;

/// <summary>
/// Listing rules of the marketing campaign records: the grid columns and the order.
/// </summary>
public sealed class SbcMarketingCampaignListing : ISbcListing<SbcMarketingCampaign>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcMarketingCampaign> Columns { get; } = new GridColumnMap<SbcMarketingCampaign>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("campaign_code", e => e.CampaignCode)
        .Add("name", e => e.Name)
        .Add("channel", e => e.Channel)
        .Add("rfm_recency_score", e => e.RfmRecencyScore)
        .Add("rfm_frequency_score", e => e.RfmFrequencyScore)
        .Add("rfm_monetary_score", e => e.RfmMonetaryScore)
        .Add("rfm_segment", e => e.RfmSegment)
        .Add("exclude_insolvent_overdue", e => e.ExcludeInsolventOverdue)
        .Add("excluded_insolvent_count", e => e.ExcludedInsolventCount)
        .Add("gdpr_nlpd_lcsl_consent_verified", e => e.GdprNlpdLcslConsentVerified)
        .Add("opted_out_suppressed_count", e => e.OptedOutSuppressedCount)
        .Add("eligible_recipients_count", e => e.EligibleRecipientsCount)
        .Add("campaign_cost", e => e.CampaignCost)
        .Add("attributed_revenue", e => e.AttributedRevenue)
        .Add("roi_pct", e => e.RoiPct)
        .Add("currency", e => e.Currency)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcMarketingCampaign> Order(IQueryable<SbcMarketingCampaign> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
