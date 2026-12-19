// <copyright file="FrontierOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The workers residing in Italy of the company in a year.</summary>
public sealed record FrontierOverviewDto
{
    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the workers.</summary>
    public IReadOnlyList<FrontierOverviewWorkerDto> Workers { get; init; } = [];

    /// <summary>Gets the number of workers with an anomaly.</summary>
    public int WorkersWithIssues { get; init; }
}
