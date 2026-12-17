// <copyright file="GanttDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;

using FatturaFacile.Application.ProjectManagement.Wbs;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>The Gantt chart of a project.</summary>
public sealed record GanttDto
{
    /// <summary>Gets the WBS nodes, depth first.</summary>
    public IReadOnlyList<GanttNodeDto> Nodes { get; init; } = [];

    /// <summary>Gets the links between WBS nodes.</summary>
    public IReadOnlyList<WbsDependencyDto> Dependencies { get; init; } = [];

    /// <summary>Gets the critical path of the WBS.</summary>
    public WbsCpmDto? Cpm { get; init; }

    /// <summary>Gets the requested baseline comparison.</summary>
    public GanttBaselineDto? Baseline { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the name of the project.</summary>
    public string ProjectName { get; init; } = string.Empty;

    /// <summary>Gets the planned start.</summary>
    public DateOnly PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly PlannedEndDate { get; init; }

    /// <summary>Gets the baseline start.</summary>
    public DateOnly? BaselineStartDate { get; init; }

    /// <summary>Gets the baseline end.</summary>
    public DateOnly? BaselineEndDate { get; init; }

    /// <summary>Gets the progress.</summary>
    public decimal ProgressPercentage { get; init; }

    /// <summary>Gets the last day of the network.</summary>
    public DateOnly ScheduleFinish { get; init; }

    /// <summary>Gets the critical tasks.</summary>
    public IReadOnlyList<Guid> CriticalPath { get; init; } = [];

    /// <summary>Gets the phases.</summary>
    public IReadOnlyList<ProjectPhaseDto> Phases { get; init; } = [];

    /// <summary>Gets the milestones.</summary>
    public IReadOnlyList<ProjectMilestoneDto> Milestones { get; init; } = [];

    /// <summary>Gets the tasks.</summary>
    public IReadOnlyList<GanttTaskDto> Tasks { get; init; } = [];
}
