// <copyright file="SbcMarketingCampaign.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A marketing campaign of the sales bounded context (table "sbc_marketing_campaigns").
/// </summary>
public sealed class SbcMarketingCampaign : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the campaign code.
    /// </summary>
    public string CampaignCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the channel.
    /// </summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>
    /// Gets the RFM recency score.
    /// </summary>
    public int RfmRecencyScore { get; init; }

    /// <summary>
    /// Gets the RFM frequency score.
    /// </summary>
    public int RfmFrequencyScore { get; init; }

    /// <summary>
    /// Gets the RFM monetary score.
    /// </summary>
    public int RfmMonetaryScore { get; init; }

    /// <summary>
    /// Gets the RFM segment.
    /// </summary>
    public string RfmSegment { get; init; } = string.Empty;

    /// <summary>
    /// Gets the journey definition.
    /// </summary>
    public string? JourneyDefinition { get; init; }

    /// <summary>
    /// Gets or initializes a value indicating whether the exclude insolvent overdue applies.
    /// </summary>
    public bool ExcludeInsolventOverdue { get; init; }

    /// <summary>
    /// Gets the excluded insolvent count.
    /// </summary>
    public int ExcludedInsolventCount { get; init; }

    /// <summary>
    /// Gets or initializes a value indicating whether the GDPR nLPD LCSl consent verified applies.
    /// </summary>
    public bool GdprNlpdLcslConsentVerified { get; init; }

    /// <summary>
    /// Gets the opted out suppressed count.
    /// </summary>
    public int OptedOutSuppressedCount { get; init; }

    /// <summary>
    /// Gets the eligible recipients count.
    /// </summary>
    public int EligibleRecipientsCount { get; init; }

    /// <summary>
    /// Gets the campaign cost.
    /// </summary>
    public decimal CampaignCost { get; init; }

    /// <summary>
    /// Gets the attributed revenue.
    /// </summary>
    public decimal AttributedRevenue { get; init; }

    /// <summary>
    /// Gets the roi percentage.
    /// </summary>
    public decimal RoiPct { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
