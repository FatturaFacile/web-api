// <copyright file="AlertNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The indices of a project or of a WBS node, to check against the alert thresholds.</summary>
/// <param name="WbsNodeId">The task (WBS node), or none for the project.</param>
/// <param name="Label">The label of the node.</param>
/// <param name="CostPerformanceIndex">The cost performance index.</param>
/// <param name="SchedulePerformanceIndex">The schedule performance index.</param>
/// <param name="Absorption">The budget absorption in percent.</param>
public sealed record AlertNode(Guid? WbsNodeId, string? Label, decimal? CostPerformanceIndex, decimal? SchedulePerformanceIndex, decimal? Absorption);
