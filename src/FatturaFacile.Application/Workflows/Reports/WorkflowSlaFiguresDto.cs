// <copyright file="WorkflowSlaFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The service level of a group of steps.</summary>
public record WorkflowSlaFiguresDto
{
    /// <summary>Gets the number of steps.</summary>
    public int Steps { get; init; }

    /// <summary>Gets the steps decided inside their time limit.</summary>
    public int DecidedOnTime { get; init; }

    /// <summary>Gets the steps decided late.</summary>
    public int DecidedLate { get; init; }

    /// <summary>Gets the steps that timed out.</summary>
    public int TimedOut { get; init; }

    /// <summary>Gets the open steps past their time limit.</summary>
    public int PendingOverdue { get; init; }

    /// <summary>Gets the open steps inside their time limit.</summary>
    public int PendingOnTrack { get; init; }

    /// <summary>Gets the escalated steps.</summary>
    public int Escalated { get; init; }

    /// <summary>Gets the late, timed out and overdue steps.</summary>
    public int Breached { get; init; }

    /// <summary>Gets the share of breached steps, null without steps.</summary>
    public decimal? BreachRatePercent { get; init; }

    /// <summary>Gets the average hours to decide, null when nothing was decided.</summary>
    public decimal? AvgHoursToDecide { get; init; }
}
