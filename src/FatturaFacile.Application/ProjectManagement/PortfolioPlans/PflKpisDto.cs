// <copyright file="PflKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The figures of the filtered portfolio.</summary>
public sealed record PflKpisDto
{
    /// <summary>Gets the number of projects.</summary>
    public int TotalProjects { get; init; }

    /// <summary>Gets the active projects.</summary>
    public int ActiveProjects { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public decimal TotalPlannedRevenue { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public decimal TotalPlannedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal TotalActualCost { get; init; }

    /// <summary>Gets the average progress.</summary>
    public decimal AveragePercentComplete { get; init; }
}
