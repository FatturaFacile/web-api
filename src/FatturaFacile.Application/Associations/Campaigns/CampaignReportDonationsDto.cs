// <copyright file="CampaignReportDonationsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>The donations of a campaign.</summary>
/// <param name="Count">How many.</param>
/// <param name="Money">The money received.</param>
/// <param name="InKind">The value of the goods received.</param>
public sealed record CampaignReportDonationsDto(
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("money")] decimal Money,
    [property: JsonPropertyName("in_kind")] decimal InKind);
