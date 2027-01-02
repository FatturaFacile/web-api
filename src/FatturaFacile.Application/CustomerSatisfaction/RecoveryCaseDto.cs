// <copyright file="RecoveryCaseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// A recovery case.
/// </summary>
public sealed record RecoveryCaseDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the answer identifier.</summary>
    public required Guid SurveyResponseId { get; init; }

    /// <summary>Gets the customer.</summary>
    public required Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the name of the account manager.</summary>
    public string? AccountManagerName { get; init; }

    /// <summary>Gets the name of the support lead.</summary>
    public string? SupportLeadName { get; init; }

    /// <summary>Gets the account manager.</summary>
    public Guid? AssignedAccountManagerId { get; init; }

    /// <summary>Gets the support lead.</summary>
    public Guid? AssignedSupportLeadId { get; init; }

    /// <summary>Gets the CRM task.</summary>
    public Guid? CrmTaskId { get; init; }

    /// <summary>Gets the priority.</summary>
    public required string Priority { get; init; }

    /// <summary>Gets the status.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the statuses the case can move to.</summary>
    public required IReadOnlyList<string> NextStatuses { get; init; }

    /// <summary>Gets the SLA.</summary>
    public required DateTime SlaDueAt { get; init; }

    /// <summary>Gets a value indicating whether the SLA was missed.</summary>
    public required bool SlaBreached { get; init; }

    /// <summary>Gets when the work started.</summary>
    public DateTime? FirstContactedAt { get; init; }

    /// <summary>Gets when it was resolved.</summary>
    public DateTime? ResolvedAt { get; init; }

    /// <summary>Gets a value indicating whether the churn risk was raised.</summary>
    public required bool ChurnRiskUpdated { get; init; }

    /// <summary>Gets the churn risk before.</summary>
    public string? PreviousChurnRisk { get; init; }

    /// <summary>Gets the churn risk after.</summary>
    public string? NewChurnRisk { get; init; }

    /// <summary>Gets the resolution.</summary>
    public string? ResolutionSummary { get; init; }

    /// <summary>Gets the root cause.</summary>
    public string? RootCauseCode { get; init; }

    /// <summary>Gets the answer.</summary>
    public SurveyResponseDto? Response { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
