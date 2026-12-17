// <copyright file="VarianceNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>The difference of one node against a baseline.</summary>
public sealed record VarianceNodeDto
{
    /// <summary>Gets the node.</summary>
    public Guid NodeId { get; init; }

    /// <summary>Gets the WBS code.</summary>
    public string WbsCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string NodeType { get; init; } = string.Empty;

    /// <summary>Gets added, removed, changed or unchanged.</summary>
    public string Change { get; init; } = string.Empty;

    /// <summary>Gets the frozen start.</summary>
    public DateOnly? BaselineStartDate { get; init; }

    /// <summary>Gets the frozen end.</summary>
    public DateOnly? BaselineEndDate { get; init; }

    /// <summary>Gets the current start.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the current end.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the start slip in calendar days.</summary>
    public int? StartVarianceDays { get; init; }

    /// <summary>Gets the finish slip in calendar days.</summary>
    public int? FinishVarianceDays { get; init; }

    /// <summary>Gets the frozen hours.</summary>
    public decimal BaselinePlannedHours { get; init; }

    /// <summary>Gets the current hours.</summary>
    public decimal PlannedHours { get; init; }

    /// <summary>Gets the hours difference.</summary>
    public decimal PlannedHoursVariance { get; init; }

    /// <summary>Gets the frozen cost.</summary>
    public decimal BaselinePlannedCost { get; init; }

    /// <summary>Gets the current cost.</summary>
    public decimal PlannedCost { get; init; }

    /// <summary>Gets the cost difference.</summary>
    public decimal PlannedCostVariance { get; init; }

    /// <summary>Gets the frozen revenue.</summary>
    public decimal BaselinePlannedRevenue { get; init; }

    /// <summary>Gets the current revenue.</summary>
    public decimal PlannedRevenue { get; init; }

    /// <summary>Gets the revenue difference.</summary>
    public decimal PlannedRevenueVariance { get; init; }
}
