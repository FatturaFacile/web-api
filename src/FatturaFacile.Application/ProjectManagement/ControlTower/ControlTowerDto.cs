// <copyright file="ControlTowerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>The control tower of a project: the latest baseline budget against the exposure, the forecast and the pending derogations.</summary>
public sealed record ControlTowerDto
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the latest baseline budget.</summary>
    public BaselineBudgetDto? Budget { get; init; }

    /// <summary>Gets the totals.</summary>
    public ControlTowerKpisDto Kpis { get; init; } = new();

    /// <summary>Gets the rows by WBS node and cost category.</summary>
    public IReadOnlyList<ControlTowerRowDto> WbsRows { get; init; } = [];

    /// <summary>Gets the latest valuation.</summary>
    public WipValuationDto? LatestValuation { get; init; }

    /// <summary>Gets the derogations waiting for a decision.</summary>
    public IReadOnlyList<DerogationDto> PendingDerogations { get; init; } = [];
}
