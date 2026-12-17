// <copyright file="BudgetCommitmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>A commitment of a requisition or purchase order.</summary>
public sealed record BudgetCommitmentDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document type.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the document.</summary>
    public Guid SourceId { get; init; }

    /// <summary>Gets the document number.</summary>
    public string? SourceNumber { get; init; }

    /// <summary>Gets the requisition of an order.</summary>
    public Guid? ParentSourceId { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the period.</summary>
    public int? Period { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly CommitmentDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the committed amount.</summary>
    public string Amount { get; init; } = string.Empty;

    /// <summary>Gets the consumed part.</summary>
    public string ConsumedAmount { get; init; } = string.Empty;

    /// <summary>Gets the part taken over by orders.</summary>
    public string ReleasedAmount { get; init; } = string.Empty;

    /// <summary>Gets what is still committed.</summary>
    public string OpenAmount { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets why it was released.</summary>
    public string? ReleaseReason { get; init; }
}
