// <copyright file="FeeCampaignSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>The progress of a campaign.</summary>
/// <param name="Campaign">The campaign.</param>
/// <param name="ItemsByStatus">The items per status.</param>
/// <param name="ProgressPercent">The share of members handled.</param>
/// <param name="CollectionRate">The share of the billed amount collected, in percent.</param>
public sealed record FeeCampaignSummaryDto(
    FeeCampaignDto Campaign,
    IReadOnlyDictionary<string, int> ItemsByStatus,
    int ProgressPercent,
    decimal CollectionRate);
