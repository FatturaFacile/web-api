// <copyright file="EvmSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The earned value figures of a project on a day.</summary>
public sealed record EvmSnapshotDto
{
    /// <summary>Gets the snapshot.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly SnapshotDate { get; init; }

    /// <summary>Gets the actual percent complete.</summary>
    public decimal PercentComplete { get; init; }

    /// <summary>Gets the planned percent complete.</summary>
    public decimal PlannedPercentComplete { get; init; }

    /// <summary>Gets the budget at completion.</summary>
    public decimal BudgetAtCompletion { get; init; }

    /// <summary>Gets the planned value.</summary>
    public decimal PlannedValue { get; init; }

    /// <summary>Gets the earned value.</summary>
    public decimal EarnedValue { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the cost variance.</summary>
    public decimal CostVariance { get; init; }

    /// <summary>Gets the schedule variance.</summary>
    public decimal ScheduleVariance { get; init; }

    /// <summary>Gets the cost performance index.</summary>
    public decimal? CostPerformanceIndex { get; init; }

    /// <summary>Gets the schedule performance index.</summary>
    public decimal? SchedulePerformanceIndex { get; init; }

    /// <summary>Gets the estimate at completion.</summary>
    public decimal EstimateAtCompletion { get; init; }

    /// <summary>Gets the estimate to complete.</summary>
    public decimal EstimateToComplete { get; init; }

    /// <summary>Gets the variance at completion.</summary>
    public decimal VarianceAtCompletion { get; init; }

    /// <summary>Gets the health.</summary>
    public string HealthStatus { get; init; } = string.Empty;
}
