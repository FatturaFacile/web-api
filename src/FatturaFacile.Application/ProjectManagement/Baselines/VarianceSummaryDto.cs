// <copyright file="VarianceSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>The total difference against a baseline.</summary>
public sealed record VarianceSummaryDto
{
    /// <summary>Gets the frozen finish.</summary>
    public DateOnly? BaselineFinishDate { get; init; }

    /// <summary>Gets the current finish.</summary>
    public DateOnly? FinishDate { get; init; }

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
