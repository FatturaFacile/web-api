// <copyright file="BudgetSpendCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>A logged spend control.</summary>
public sealed record BudgetSpendCheckDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document type.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the document.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the document number.</summary>
    public string? SourceNumber { get; init; }

    /// <summary>Gets the stage.</summary>
    public string Stage { get; init; } = string.Empty;

    /// <summary>Gets the outcome.</summary>
    public string Outcome { get; init; } = string.Empty;

    /// <summary>Gets the rule.</summary>
    public Guid? RuleId { get; init; }

    /// <summary>Gets the override.</summary>
    public Guid? OverrideId { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the budget.</summary>
    public string BudgetAmount { get; init; } = string.Empty;

    /// <summary>Gets the actual costs.</summary>
    public string ActualAmount { get; init; } = string.Empty;

    /// <summary>Gets the commitments.</summary>
    public string CommittedAmount { get; init; } = string.Empty;

    /// <summary>Gets the amount asked.</summary>
    public string RequestedAmount { get; init; } = string.Empty;

    /// <summary>Gets the available budget.</summary>
    public string AvailableAmount { get; init; } = string.Empty;

    /// <summary>Gets the projected utilization.</summary>
    public string? ProjectedPercent { get; init; }

    /// <summary>Gets who asked.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime CreatedAt { get; init; }
}
