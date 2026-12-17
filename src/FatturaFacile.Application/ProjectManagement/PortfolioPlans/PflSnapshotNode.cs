// <copyright file="PflSnapshotNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The frozen figures of a node.</summary>
/// <param name="Id">The node.</param>
/// <param name="WbsCode">The code.</param>
/// <param name="Title">The title.</param>
/// <param name="NodeType">The kind.</param>
/// <param name="StartDate">The start.</param>
/// <param name="EndDate">The end.</param>
/// <param name="DurationDays">The duration.</param>
/// <param name="PlannedHours">The hours.</param>
/// <param name="PlannedCost">The cost.</param>
/// <param name="PlannedRevenue">The revenue.</param>
public sealed record PflSnapshotNode(Guid Id, string WbsCode, string Title, string NodeType, DateOnly? StartDate, DateOnly? EndDate, int DurationDays, decimal PlannedHours, decimal PlannedCost, decimal PlannedRevenue);
