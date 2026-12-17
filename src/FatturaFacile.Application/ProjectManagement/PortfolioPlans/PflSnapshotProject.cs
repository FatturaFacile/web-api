// <copyright file="PflSnapshotProject.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The frozen figures of a project.</summary>
/// <param name="StartDate">The start.</param>
/// <param name="TargetEndDate">The end.</param>
/// <param name="PlannedHours">The hours.</param>
/// <param name="PlannedCost">The cost.</param>
/// <param name="PlannedRevenue">The revenue.</param>
public sealed record PflSnapshotProject(DateOnly? StartDate, DateOnly? TargetEndDate, decimal PlannedHours, decimal PlannedCost, decimal PlannedRevenue);
