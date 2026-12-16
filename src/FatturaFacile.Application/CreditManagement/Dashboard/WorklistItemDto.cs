// <copyright file="WorklistItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>A collection case on the worklist of the collectors.</summary>
public sealed record WorklistItemDto
{
    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number of the case.</summary>
    public string CaseNumber { get; init; } = string.Empty;

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the status of the case.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the priority: low, normal or high.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the collector who works the case.</summary>
    public Guid? CollectorId { get; init; }

    /// <summary>Gets the amount outstanding.</summary>
    public decimal OutstandingAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the step of the dunning strategy the case is at.</summary>
    public int CurrentStepOrder { get; init; }

    /// <summary>Gets the day of the next action.</summary>
    public DateOnly? NextActionOn { get; init; }

    /// <summary>Gets a value indicating whether the next action is due today or earlier.</summary>
    public bool IsActionDue { get; init; }

    /// <summary>Gets the days past due of the oldest open receivable of the case.</summary>
    public int DaysOverdue { get; init; }

    /// <summary>Gets the pending promise to pay, if any.</summary>
    public WorklistPromiseDto? PendingPromise { get; init; }
}
