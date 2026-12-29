// <copyright file="FeeCampaignTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>The totals of the items of a campaign.</summary>
/// <param name="Billed">The billed total.</param>
/// <param name="Collected">The collected total.</param>
/// <param name="Waived">The number of waived items.</param>
/// <param name="Failed">The number of failed items.</param>
public sealed record FeeCampaignTotalsDto(decimal Billed, decimal Collected, int Waived, int Failed);
