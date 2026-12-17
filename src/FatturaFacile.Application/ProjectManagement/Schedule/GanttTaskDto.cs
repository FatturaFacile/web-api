// <copyright file="GanttTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>A task of the Gantt chart with planned, baseline, actual and computed dates.</summary>
public sealed record GanttTaskDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string TaskNumber { get; init; } = string.Empty;

    /// <summary>Gets the WBS code.</summary>
    public string? WbsCode { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the parent task.</summary>
    public Guid? ParentTaskId { get; init; }

    /// <summary>Gets the phase.</summary>
    public Guid? PhaseId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the progress.</summary>
    public decimal ProgressPercentage { get; init; }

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

    /// <summary>Gets the days the start slipped from the baseline.</summary>
    public int? StartVarianceDays { get; init; }

    /// <summary>Gets the days the end slipped from the baseline.</summary>
    public int? FinishVarianceDays { get; init; }

    /// <summary>Gets the estimated hours.</summary>
    public decimal EstimatedHours { get; init; }

    /// <summary>Gets the booked hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the assigned people.</summary>
    public IReadOnlyList<Guid> AssigneeUserIds { get; init; } = [];

    /// <summary>Gets the predecessor links.</summary>
    public IReadOnlyList<GanttLinkDto> Dependencies { get; init; } = [];

    /// <summary>Gets the earliest start.</summary>
    public DateOnly EarlyStart { get; init; }

    /// <summary>Gets the earliest finish.</summary>
    public DateOnly EarlyFinish { get; init; }

    /// <summary>Gets the latest start.</summary>
    public DateOnly LateStart { get; init; }

    /// <summary>Gets the latest finish.</summary>
    public DateOnly LateFinish { get; init; }

    /// <summary>Gets the total float in days.</summary>
    public int TotalFloatDays { get; init; }

    /// <summary>Gets a value indicating whether the task is on the critical path.</summary>
    public bool IsCritical { get; init; }
}
