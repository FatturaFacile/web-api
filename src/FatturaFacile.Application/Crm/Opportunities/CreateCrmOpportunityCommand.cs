// <copyright file="CreateCrmOpportunityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Creates a deal.</summary>
public sealed record CreateCrmOpportunityCommand : ICommand<CrmOpportunityDto>, ITransactionalRequest
{
    /// <summary>Gets the account id.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the contact id.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the lead id.</summary>
    public Guid? LeadId { get; init; }

    /// <summary>Gets the campaign id.</summary>
    public Guid? CampaignId { get; init; }

    /// <summary>Gets the owner user id.</summary>
    public Guid? OwnerUserId { get; init; }

    /// <summary>Gets the pipeline id.</summary>
    public Guid? PipelineId { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the stage code.</summary>
    public string? StageCode { get; init; }

    /// <summary>Gets the forecast category.</summary>
    public string? ForecastCategory { get; init; }

    /// <summary>Gets the expected close date.</summary>
    public DateOnly? ExpectedCloseDate { get; init; }

    /// <summary>Gets the discount percentage.</summary>
    public decimal? DiscountPercentage { get; init; }

    /// <summary>Gets the line items.</summary>
    public IReadOnlyList<CrmLineInput>? LineItems { get; init; }

    /// <summary>Gets the tags.</summary>
    public IReadOnlyList<string>? Tags { get; init; }
}
