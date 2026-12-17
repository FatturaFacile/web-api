// <copyright file="PflVarianceRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The variance of one node.</summary>
public sealed record PflVarianceRowDto
{
    /// <summary>Gets the node.</summary>
    public Guid NodeId { get; init; }

    /// <summary>Gets the code.</summary>
    public string WbsCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the frozen start.</summary>
    public DateOnly? BaselineStartDate { get; init; }

    /// <summary>Gets the frozen end.</summary>
    public DateOnly? BaselineEndDate { get; init; }

    /// <summary>Gets the current start.</summary>
    public DateOnly? CurrentStartDate { get; init; }

    /// <summary>Gets the current end.</summary>
    public DateOnly? CurrentEndDate { get; init; }

    /// <summary>Gets the slip of the end in days.</summary>
    public int ScheduleVarianceDays { get; init; }

    /// <summary>Gets the frozen hours.</summary>
    public decimal BaselinePlannedHours { get; init; }

    /// <summary>Gets the current hours.</summary>
    public decimal CurrentPlannedHours { get; init; }

    /// <summary>Gets the hours difference.</summary>
    public decimal HoursVariance { get; init; }

    /// <summary>Gets the frozen cost.</summary>
    public decimal BaselinePlannedCost { get; init; }

    /// <summary>Gets the current cost.</summary>
    public decimal CurrentPlannedCost { get; init; }

    /// <summary>Gets the cost difference.</summary>
    public decimal CostVariance { get; init; }
}
