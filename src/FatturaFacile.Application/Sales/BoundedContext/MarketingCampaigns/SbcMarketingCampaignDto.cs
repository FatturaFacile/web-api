// <copyright file="SbcMarketingCampaignDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;

/// <summary>
/// A marketing campaign, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="CampaignCode">The campaign code.</param>
/// <param name="Name">The name.</param>
/// <param name="Channel">The channel.</param>
/// <param name="RfmRecencyScore">The RFM recency score.</param>
/// <param name="RfmFrequencyScore">The RFM frequency score.</param>
/// <param name="RfmMonetaryScore">The RFM monetary score.</param>
/// <param name="RfmSegment">The RFM segment.</param>
/// <param name="JourneyDefinition">The journey definition.</param>
/// <param name="ExcludeInsolventOverdue">The exclude insolvent overdue.</param>
/// <param name="ExcludedInsolventCount">The excluded insolvent count.</param>
/// <param name="GdprNlpdLcslConsentVerified">The GDPR nLPD LCSl consent verified.</param>
/// <param name="OptedOutSuppressedCount">The opted out suppressed count.</param>
/// <param name="EligibleRecipientsCount">The eligible recipients count.</param>
/// <param name="CampaignCost">The campaign cost.</param>
/// <param name="AttributedRevenue">The attributed revenue.</param>
/// <param name="RoiPct">The roi percentage.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcMarketingCampaignDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    string CampaignCode,
    string Name,
    string Channel,
    int RfmRecencyScore,
    int RfmFrequencyScore,
    int RfmMonetaryScore,
    string RfmSegment,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? JourneyDefinition,
    bool ExcludeInsolventOverdue,
    int ExcludedInsolventCount,
    bool GdprNlpdLcslConsentVerified,
    int OptedOutSuppressedCount,
    int EligibleRecipientsCount,
    [property: FixedScaleDecimal(2)] decimal CampaignCost,
    [property: FixedScaleDecimal(2)] decimal AttributedRevenue,
    [property: FixedScaleDecimal(2)] decimal RoiPct,
    string Currency,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
