// <copyright file="DetractorRecoveryCase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The closed-loop case of a detractor answer: owners, SLA, CRM follow-up task and churn risk move.
/// </summary>
public sealed class DetractorRecoveryCase : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest resolution.</summary>
    public const int SummaryMaxLength = 4000;

    /// <summary>The longest root cause code.</summary>
    public const int RootCauseMaxLength = 60;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the answer.</summary>
    public Guid SurveyResponseId { get; set; }

    /// <summary>Gets or sets the customer contact.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the account manager.</summary>
    public Guid? AssignedAccountManagerId { get; set; }

    /// <summary>Gets or sets the support lead.</summary>
    public Guid? AssignedSupportLeadId { get; set; }

    /// <summary>Gets or sets the CRM follow-up task.</summary>
    public Guid? CrmTaskId { get; set; }

    /// <summary>Gets or sets the priority.</summary>
    public string Priority { get; set; } = "high";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = RecoveryWorkflow.Open;

    /// <summary>Gets or sets when the customer must have been called.</summary>
    public DateTime SlaDueAt { get; set; }

    /// <summary>Gets or sets when the work started.</summary>
    public DateTime? FirstContactedAt { get; set; }

    /// <summary>Gets or sets when the case was resolved.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the churn risk was raised.</summary>
    public bool ChurnRiskUpdated { get; set; }

    /// <summary>Gets or sets the churn risk before.</summary>
    public string? PreviousChurnRisk { get; set; }

    /// <summary>Gets or sets the churn risk after.</summary>
    public string? NewChurnRisk { get; set; }

    /// <summary>Gets or sets the resolution.</summary>
    public string? ResolutionSummary { get; set; }

    /// <summary>Gets or sets the root cause.</summary>
    public string? RootCauseCode { get; set; }

    /// <summary>Whether the first contact missed, or is missing, the SLA.</summary>
    /// <param name="now">The current time.</param>
    /// <returns>True when breached.</returns>
    public bool IsSlaBreached(DateTime now) =>
        FirstContactedAt is { } contacted ? contacted > SlaDueAt : !RecoveryWorkflow.IsFinal(Status) && SlaDueAt < now;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
