// <copyright file="GanttNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Baselines;
using FatturaFacile.Application.ProjectManagement.Wbs;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>A WBS node on the Gantt chart.</summary>
public sealed record GanttNodeDto : WbsNodeDto
{
    /// <summary>Gets the depth in the tree.</summary>
    public int Depth { get; init; }

    /// <summary>Gets a value indicating whether the node has children.</summary>
    public bool IsSummary { get; init; }

    /// <summary>Gets the difference against the requested baseline.</summary>
    public VarianceNodeDto? Baseline { get; init; }
}
