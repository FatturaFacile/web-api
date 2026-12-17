// <copyright file="PflOverviewResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>A page of projects with the figures of the whole selection.</summary>
/// <param name="Items">The page or the distinct values.</param>
/// <param name="Kpis">The figures, absent for a values request.</param>
public sealed record PflOverviewResult(GridResult<PflProjectDto> Items, PflKpisDto? Kpis);
