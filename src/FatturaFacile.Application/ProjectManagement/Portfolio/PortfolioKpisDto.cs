// <copyright file="PortfolioKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Portfolio;

/// <summary>The figures of all the projects matching the filters.</summary>
public sealed record PortfolioKpisDto
{
    /// <summary>Gets the number of projects.</summary>
    public int ProjectCount { get; init; }

    /// <summary>Gets the count per status.</summary>
    public IReadOnlyDictionary<string, int> ByStatus { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the count per health.</summary>
    public IReadOnlyDictionary<string, int> ByHealth { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the open projects past their planned end.</summary>
    public int OverdueCount { get; init; }

    /// <summary>Gets the yellow and red projects.</summary>
    public int AtRiskCount { get; init; }

    /// <summary>Gets the contract value.</summary>
    public decimal ContractValue { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal PlannedHours { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public decimal PlannedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public decimal PlannedRevenue { get; init; }

    /// <summary>Gets the average progress.</summary>
    public decimal AverageProgress { get; init; }
}
