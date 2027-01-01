// <copyright file="CrmOpportunityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>An opportunity, as the list, the detail and the sales board show it.</summary>
public sealed class CrmOpportunityDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the opportunity number.</summary>
    public string OpportunityNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the expected revenue.</summary>
    public decimal ExpectedRevenue { get; set; }

    /// <summary>Gets or sets the weighted amount.</summary>
    public decimal WeightedAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the probability.</summary>
    public decimal Probability { get; set; }

    /// <summary>Gets or sets the forecast category.</summary>
    public string ForecastCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the expected close date.</summary>
    public DateOnly ExpectedCloseDate { get; set; }

    /// <summary>Gets or sets the actual close date.</summary>
    public DateOnly? ActualCloseDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the win loss reason.</summary>
    public string? WinLossReason { get; set; }

    /// <summary>Gets or sets the competitor.</summary>
    public string? Competitor { get; set; }

    /// <summary>Gets or sets the loss reason code.</summary>
    public string? LossReasonCode { get; set; }

    /// <summary>Gets or sets the loss notes.</summary>
    public string? LossNotes { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the notes updated at.</summary>
    public DateTime? NotesUpdatedAt { get; set; }

    /// <summary>Gets or sets the discount percentage.</summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>Gets or sets the approval status.</summary>
    public string ApprovalStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the workflow instance id.</summary>
    public Guid? WorkflowInstanceId { get; set; }

    /// <summary>Gets or sets the account id.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the contact id.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the lead id.</summary>
    public Guid? LeadId { get; set; }

    /// <summary>Gets or sets the stage id.</summary>
    public Guid StageId { get; set; }

    /// <summary>Gets or sets the pipeline id.</summary>
    public Guid? PipelineId { get; set; }

    /// <summary>Gets or sets the board position.</summary>
    public int BoardPosition { get; set; }

    /// <summary>Gets or sets the owner user id.</summary>
    public Guid? OwnerUserId { get; set; }

    /// <summary>Gets or sets the owner.</summary>
    public CrmNamedRef? Owner { get; set; } = null;

    /// <summary>Gets or sets the account.</summary>
    public CrmAccountRef? Account { get; set; } = null;

    /// <summary>Gets or sets the stage.</summary>
    public CrmStageRef? Stage { get; set; } = null;

    /// <summary>Gets or sets the sales quote id.</summary>
    public Guid? SalesQuoteId { get; set; }

    /// <summary>Gets or sets the project id.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the tags.</summary>
    public IReadOnlyList<string>? Tags { get; set; } = null;

    /// <summary>Gets or sets the line items.</summary>
    public IReadOnlyList<CrmOpportunityLineDto>? LineItems { get; set; } = null;

    /// <summary>Gets or sets the created at.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets the updated at.</summary>
    public DateTime? UpdatedAt { get; set; }
}
