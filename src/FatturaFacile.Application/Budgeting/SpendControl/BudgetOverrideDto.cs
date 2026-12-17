// <copyright file="BudgetOverrideDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>An override request with its decision.</summary>
public sealed record BudgetOverrideDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the scope.</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets the document type.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the document number.</summary>
    public string? SourceNumber { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the amount asked.</summary>
    public string RequestedAmount { get; init; } = string.Empty;

    /// <summary>Gets the shortfall.</summary>
    public string ShortfallAmount { get; init; } = string.Empty;

    /// <summary>Gets the approved amount.</summary>
    public string? ApprovedAmount { get; init; }

    /// <summary>Gets the consumed amount.</summary>
    public string ConsumedAmount { get; init; } = string.Empty;

    /// <summary>Gets what an approved override still covers.</summary>
    public string RemainingAmount { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether an approved override expired.</summary>
    public bool IsExpired { get; init; }

    /// <summary>Gets the requester.</summary>
    public Guid? RequestedBy { get; init; }

    /// <summary>Gets who decided.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets when it was decided.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the decision comment.</summary>
    public string? DecisionComment { get; init; }

    /// <summary>Gets the last day of use.</summary>
    public DateOnly? ValidUntil { get; init; }

    /// <summary>Gets when it was requested.</summary>
    public DateTime CreatedAt { get; init; }
}
