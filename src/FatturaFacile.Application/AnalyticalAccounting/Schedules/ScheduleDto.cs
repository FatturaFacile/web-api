// <copyright file="ScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>A step-down schedule with its steps (Laravel "ScheduleResource").</summary>
public sealed record ScheduleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets a value indicating whether the schedule can be used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the steps, by position.</summary>
    public IReadOnlyList<ScheduleStepDto> Steps { get; init; } = [];
}
