// <copyright file="RunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>An apportionment run, with the trace of its steps and allocations when they are loaded (Laravel "RunResource").</summary>
public sealed record RunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the schedule the run follows.</summary>
    public Guid? ApportionmentScheduleId { get; init; }

    /// <summary>Gets the month, as "yyyy-MM".</summary>
    public string PeriodKey { get; init; } = string.Empty;

    /// <summary>Gets the first day of the month.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the month.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the status: PREVIEW, CONSOLIDATED or REVERSED.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the cost the sending centers had to apportion.</summary>
    public decimal TotalPool { get; init; }

    /// <summary>Gets the cost that was apportioned.</summary>
    public decimal TotalAllocated { get; init; }

    /// <summary>Gets the cost that stayed on the senders.</summary>
    public decimal TotalUnallocated { get; init; }

    /// <summary>Gets the warnings of the computation.</summary>
    public IReadOnlyList<RunWarning>? Warnings { get; init; }

    /// <summary>Gets when the run was consolidated.</summary>
    public DateTime? ConsolidatedAt { get; init; }

    /// <summary>Gets when the run was reversed.</summary>
    public DateTime? ReversedAt { get; init; }

    /// <summary>Gets the reason of the reversal.</summary>
    public string? ReversalReason { get; init; }

    /// <summary>Gets the trace of the steps, by position; null when the run was listed without its trace.</summary>
    public IReadOnlyList<RunStepDto>? Steps { get; init; }

    /// <summary>Gets the allocations, by step; null when the run was listed without its trace.</summary>
    public IReadOnlyList<RunAllocationDto>? Allocations { get; init; }
}
