// <copyright file="CrmOpportunity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A deal being negotiated (table "crm_opportunities").</summary>
public sealed class CrmOpportunity : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the account id.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the contact id.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the lead id.</summary>
    public Guid? LeadId { get; set; }

    /// <summary>Gets or sets the campaign id.</summary>
    public Guid? CampaignId { get; set; }

    /// <summary>Gets or sets the stage id.</summary>
    public Guid StageId { get; set; }

    /// <summary>Gets or sets the pipeline id.</summary>
    public Guid? PipelineId { get; set; }

    /// <summary>Gets or sets the owner user id.</summary>
    public Guid? OwnerUserId { get; set; }

    /// <summary>Gets or sets the opportunity number.</summary>
    public string OpportunityNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the expected revenue.</summary>
    public decimal ExpectedRevenue { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the probability.</summary>
    public decimal Probability { get; set; }

    /// <summary>Gets or sets the forecast category.</summary>
    public string ForecastCategory { get; set; } = CrmForecastCategories.Pipeline;

    /// <summary>Gets or sets the expected close date.</summary>
    public DateOnly ExpectedCloseDate { get; set; }

    /// <summary>Gets or sets the actual close date.</summary>
    public DateOnly? ActualCloseDate { get; set; }

    /// <summary>Gets or sets the win loss reason.</summary>
    public string? WinLossReason { get; set; }

    /// <summary>Gets or sets the competitor.</summary>
    public string? Competitor { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CrmOpportunityStatuses.Open;

    /// <summary>Gets or sets the discount percentage.</summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>Gets or sets the approval status.</summary>
    public string ApprovalStatus { get; set; } = "not_required";

    /// <summary>Gets or sets the workflow instance id.</summary>
    public Guid? WorkflowInstanceId { get; set; }

    /// <summary>Gets or sets the sales quote id.</summary>
    public Guid? SalesQuoteId { get; set; }

    /// <summary>Gets or sets the project id.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the board position.</summary>
    public int BoardPosition { get; set; }

    /// <summary>Gets or sets the loss reason code.</summary>
    public string? LossReasonCode { get; set; }

    /// <summary>Gets or sets the loss notes.</summary>
    public string? LossNotes { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the notes updated at.</summary>
    public DateTime? NotesUpdatedAt { get; set; }

    /// <summary>Gets or sets the tags.</summary>
    public string? Tags { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
