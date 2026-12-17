// <copyright file="PflVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>A baseline compared with the current plan.</summary>
public sealed record PflVarianceDto
{
    /// <summary>Gets the baseline.</summary>
    public PflBaselineDto? Baseline { get; init; }

    /// <summary>Gets the totals.</summary>
    public PflVarianceSummaryDto? Summary { get; init; }

    /// <summary>Gets the nodes.</summary>
    public IReadOnlyList<PflVarianceRowDto> Rows { get; init; } = [];
}
