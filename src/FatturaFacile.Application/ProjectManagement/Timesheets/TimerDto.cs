// <copyright file="TimerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The running timer; the client ticks from the start and the accumulated seconds, corrected by the server time.</summary>
public sealed record TimerDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the project name.</summary>
    public string? ProjectName { get; init; }

    /// <summary>Gets the project number.</summary>
    public string? ProjectNumber { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Guid? WbsNodeId { get; init; }

    /// <summary>Gets the WBS node title.</summary>
    public string? WbsName { get; init; }

    /// <summary>Gets the activity type.</summary>
    public string ActivityTypeCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the time is billed.</summary>
    public bool IsBillable { get; init; }

    /// <summary>Gets what is being done.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the start of the running stretch.</summary>
    public DateTime StartedAt { get; init; }

    /// <summary>Gets the seconds closed by pauses.</summary>
    public int AccumulatedSeconds { get; init; }

    /// <summary>Gets a value indicating whether the timer is paused.</summary>
    public bool IsPaused { get; init; }

    /// <summary>Gets the seconds counted so far.</summary>
    public int ElapsedSeconds { get; init; }

    /// <summary>Gets the server time.</summary>
    public DateTime ServerTime { get; init; }

    /// <summary>Gets the entry logged by the timer that was running before this one was started.</summary>
    public TimeEntryDto? StoppedEntry { get; init; }
}
