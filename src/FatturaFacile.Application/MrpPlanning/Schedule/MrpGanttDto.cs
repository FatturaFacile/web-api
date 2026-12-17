// <copyright file="MrpGanttDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>The Gantt of a run.</summary>
public sealed record MrpGanttDto
{
    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly To { get; init; }

    /// <summary>Gets the work centers.</summary>
    public IReadOnlyList<MrpGanttWorkCenterDto> WorkCenters { get; init; } = [];
}
