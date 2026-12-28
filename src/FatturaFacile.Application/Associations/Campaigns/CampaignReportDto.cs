// <copyright file="CampaignReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>The separate account of a campaign.</summary>
/// <param name="Campaign">The campaign.</param>
/// <param name="Donations">The donations received.</param>
/// <param name="Expenses">The total of the costs.</param>
/// <param name="Reimbursements">The total of the paid reimbursements.</param>
/// <param name="Result">Money received less costs and reimbursements.</param>
/// <param name="Lines">The movements by day.</param>
public sealed record CampaignReportDto(
    [property: JsonPropertyName("campaign")] CampaignReportHeaderDto Campaign,
    [property: JsonPropertyName("donations")] CampaignReportDonationsDto Donations,
    [property: JsonPropertyName("expenses")] decimal Expenses,
    [property: JsonPropertyName("reimbursements")] decimal Reimbursements,
    [property: JsonPropertyName("result")] decimal Result,
    [property: JsonPropertyName("lines")] IReadOnlyList<CampaignReportLineDto> Lines);
