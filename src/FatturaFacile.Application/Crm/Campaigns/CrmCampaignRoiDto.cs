// <copyright file="CrmCampaignRoiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>The return of a campaign.</summary>
/// <param name="BudgetedCost">The budgeted cost.</param>
/// <param name="ActualCost">The actual cost.</param>
/// <param name="ExpectedRevenue">The expected revenue.</param>
/// <param name="ActualRevenue">The actual revenue.</param>
/// <param name="RoiPercentage">The return on the actual cost in percent.</param>
/// <param name="TotalMembers">The members.</param>
/// <param name="ConvertedMembers">The converted members.</param>
public sealed record CrmCampaignRoiDto(
    decimal BudgetedCost,
    decimal ActualCost,
    decimal ExpectedRevenue,
    decimal ActualRevenue,
    decimal RoiPercentage,
    int TotalMembers,
    int ConvertedMembers);
