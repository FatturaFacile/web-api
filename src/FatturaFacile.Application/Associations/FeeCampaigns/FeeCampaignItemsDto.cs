// <copyright file="FeeCampaignItemsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>The items of a campaign.</summary>
/// <param name="Items">The fee of every member.</param>
/// <param name="Totals">The totals.</param>
public sealed record FeeCampaignItemsDto(IReadOnlyList<FeeCampaignItemDto> Items, FeeCampaignTotalsDto Totals);
