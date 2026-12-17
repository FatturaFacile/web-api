// <copyright file="TaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>A task of the WBS.</summary>
public sealed record TaskDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the phase.</summary>
    public Guid? PhaseId { get; init; }

    /// <summary>Gets the milestone.</summary>
    public Guid? MilestoneId { get; init; }

    /// <summary>Gets the parent task.</summary>
    public Guid? ParentTaskId { get; init; }

    /// <summary>Gets the number.</summary>
    public string TaskNumber { get; init; } = string.Empty;

    /// <summary>Gets the WBS code.</summary>
    public string? WbsCode { get; init; }

    /// <summary>Gets the position.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the planned start.</summary>
    public DateOnly PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly PlannedEndDate { get; init; }

    /// <summary>Gets the baseline start.</summary>
    public DateOnly? BaselineStartDate { get; init; }

    /// <summary>Gets the baseline end.</summary>
    public DateOnly? BaselineEndDate { get; init; }

    /// <summary>Gets the actual start.</summary>
    public DateOnly? ActualStartDate { get; init; }

    /// <summary>Gets the actual end.</summary>
    public DateOnly? ActualEndDate { get; init; }

    /// <summary>Gets the estimated hours.</summary>
    public decimal EstimatedHours { get; init; }

    /// <summary>Gets the booked hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the progress.</summary>
    public decimal ProgressPercentage { get; init; }

    /// <summary>Gets a value indicating whether the task drives its milestone.</summary>
    public bool IsMilestoneDriver { get; init; }

    /// <summary>Gets the assigned people.</summary>
    public IReadOnlyList<TaskAssignmentDto> Assignments { get; init; } = [];

    /// <summary>Gets the predecessor links.</summary>
    public IReadOnlyList<TaskDependencyDto> Dependencies { get; init; } = [];
}
