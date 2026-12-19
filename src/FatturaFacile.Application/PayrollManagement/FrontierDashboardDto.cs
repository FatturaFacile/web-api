// <copyright file="FrontierDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The HR dashboard of the 25 % teleworking threshold: the key figures and, per frontier worker, the remote days, the remaining budget and the level.</summary>
public sealed record FrontierDashboardDto
{
    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the thresholds in force.</summary>
    public FrontierThresholdsDto Thresholds { get; init; } = new();

    /// <summary>Gets the key figures.</summary>
    public FrontierKpisDto Kpis { get; init; } = new();

    /// <summary>Gets the workers, the highest projected ratio first.</summary>
    public IReadOnlyList<FrontierDashboardWorkerDto> Workers { get; init; } = [];
}
