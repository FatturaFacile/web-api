// <copyright file="CampaignReportLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>A movement of a campaign; costs are negative.</summary>
/// <param name="Date">The day.</param>
/// <param name="Kind">donation_money, donation_in_kind, expense or reimbursement.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
public sealed record CampaignReportLineDto(
    [property: JsonPropertyName("date")] DateOnly? Date,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("amount")] decimal Amount);
