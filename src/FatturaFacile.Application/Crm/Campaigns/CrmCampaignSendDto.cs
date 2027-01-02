// <copyright file="CrmCampaignSendDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>The outcome of sending a campaign.</summary>
/// <param name="Sent">The messages sent.</param>
/// <param name="Suppressed">The members not written to.</param>
/// <param name="Skipped">The members already written to.</param>
/// <param name="SuppressionReasons">The suppressed members by reason.</param>
public sealed record CrmCampaignSendDto(int Sent, int Suppressed, int Skipped, IReadOnlyDictionary<string, int> SuppressionReasons);
