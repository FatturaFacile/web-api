// <copyright file="CrmCampaignDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>A campaign.</summary>
/// <param name="Id">The id.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Status">The status.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day.</param>
/// <param name="BudgetedCost">The budgeted cost.</param>
/// <param name="ActualCost">The actual cost.</param>
/// <param name="ExpectedRevenue">The expected revenue.</param>
/// <param name="ActualRevenue">The actual revenue.</param>
/// <param name="UtmSource">The UTM source.</param>
/// <param name="UtmMedium">The UTM medium.</param>
/// <param name="UtmCampaign">The UTM campaign.</param>
/// <param name="CreatedAt">When it was created.</param>
public sealed record CrmCampaignDto(
    Guid Id,
    string Code,
    string Name,
    string Status,
    DateOnly? StartDate,
    DateOnly? EndDate,
    decimal BudgetedCost,
    decimal ActualCost,
    decimal ExpectedRevenue,
    decimal ActualRevenue,
    string? UtmSource,
    string? UtmMedium,
    string? UtmCampaign,
    DateTime? CreatedAt)
{
    /// <summary>Builds the answer of a campaign.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <returns>The answer.</returns>
    public static CrmCampaignDto From(CrmCampaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return new CrmCampaignDto(
            campaign.Id,
            campaign.Code,
            campaign.Name,
            campaign.Status,
            campaign.StartDate,
            campaign.EndDate,
            campaign.BudgetedCost,
            campaign.ActualCost,
            campaign.ExpectedRevenue,
            campaign.ActualRevenue,
            campaign.UtmSource,
            campaign.UtmMedium,
            campaign.UtmCampaign,
            campaign.CreatedAt);
    }
}
