// <copyright file="PflOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The portfolio overview.</summary>
public sealed record PflOverviewDto
{
    /// <summary>Gets the figures.</summary>
    public PflKpisDto? Kpis { get; init; }

    /// <summary>Gets the page of projects.</summary>
    public IReadOnlyList<PflProjectDto> Projects { get; init; } = [];
}
