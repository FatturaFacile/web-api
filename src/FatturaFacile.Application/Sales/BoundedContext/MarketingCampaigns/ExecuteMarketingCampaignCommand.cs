// <copyright file="ExecuteMarketingCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;

/// <summary>
/// Executes an RFM marketing campaign ("POST /api/v1/sales-bounded-context/marketing-campaigns").
/// </summary>
public sealed record ExecuteMarketingCampaignCommand : ICommand<SbcMarketingCampaignDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the campaign code.
    /// </summary>
    public Optional<string?> CampaignCode { get; init; }

    /// <summary>
    /// Gets the name (required).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the channel.
    /// </summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>
    /// Gets the RFM recency score.
    /// </summary>
    public Optional<int?> RfmRecencyScore { get; init; }

    /// <summary>
    /// Gets the RFM frequency score.
    /// </summary>
    public Optional<int?> RfmFrequencyScore { get; init; }

    /// <summary>
    /// Gets the RFM monetary score.
    /// </summary>
    public Optional<int?> RfmMonetaryScore { get; init; }

    /// <summary>
    /// Gets the RFM segment.
    /// </summary>
    public Optional<string?> RfmSegment { get; init; }

    /// <summary>
    /// Gets the journey definition.
    /// </summary>
    public Optional<JsonElement?> JourneyDefinition { get; init; }

    /// <summary>
    /// Gets the exclude insolvent overdue.
    /// </summary>
    public Optional<bool?> ExcludeInsolventOverdue { get; init; }

    /// <summary>
    /// Gets the GDPR nLPD LCSl consent verified.
    /// </summary>
    public Optional<bool?> GdprNlpdLcslConsentVerified { get; init; }

    /// <summary>
    /// Gets the target audience count.
    /// </summary>
    public Optional<int?> TargetAudienceCount { get; init; }

    /// <summary>
    /// Gets the opted out suppressed count.
    /// </summary>
    public Optional<int?> OptedOutSuppressedCount { get; init; }

    /// <summary>
    /// Gets the campaign cost.
    /// </summary>
    public Optional<decimal?> CampaignCost { get; init; }

    /// <summary>
    /// Gets the attributed revenue.
    /// </summary>
    public Optional<decimal?> AttributedRevenue { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }
}
