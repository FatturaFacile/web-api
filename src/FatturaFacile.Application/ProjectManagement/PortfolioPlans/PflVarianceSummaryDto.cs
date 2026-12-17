// <copyright file="PflVarianceSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The totals of a variance.</summary>
public sealed record PflVarianceSummaryDto
{
    /// <summary>Gets the hours variance.</summary>
    public decimal TotalHoursVariance { get; init; }

    /// <summary>Gets the cost variance.</summary>
    public decimal TotalCostVariance { get; init; }

    /// <summary>Gets the nodes compared.</summary>
    public int NodesCompared { get; init; }
}
