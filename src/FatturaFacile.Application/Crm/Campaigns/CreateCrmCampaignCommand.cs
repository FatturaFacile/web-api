// <copyright file="CreateCrmCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Creates a campaign.</summary>
public sealed record CreateCrmCampaignCommand : ICommand<CrmCampaignDto>
{
    /// <summary>Gets the code; generated when absent.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the budgeted cost.</summary>
    public decimal? BudgetedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal? ActualCost { get; init; }

    /// <summary>Gets the expected revenue.</summary>
    public decimal? ExpectedRevenue { get; init; }

    /// <summary>Gets the actual revenue.</summary>
    public decimal? ActualRevenue { get; init; }

    /// <summary>Gets the UTM source.</summary>
    public string? UtmSource { get; init; }

    /// <summary>Gets the UTM medium.</summary>
    public string? UtmMedium { get; init; }

    /// <summary>Gets the UTM campaign.</summary>
    public string? UtmCampaign { get; init; }
}
