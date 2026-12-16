// <copyright file="ScheduleStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>A step of a step-down schedule (Laravel "ScheduleResource" "steps").</summary>
public sealed record ScheduleStepDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position of the step in the cascade.</summary>
    public int StepOrder { get; init; }

    /// <summary>Gets the sending center.</summary>
    public Guid SourceCenterId { get; init; }

    /// <summary>Gets the allocation driver.</summary>
    public Guid? AllocationDriverId { get; init; }

    /// <summary>Gets the driver type.</summary>
    public string DriverType { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the descendants of the sender send with it.</summary>
    public bool IncludeDescendants { get; init; }

    /// <summary>Gets the fixed percentages by receiving center.</summary>
    public JsonElement? FixedWeightsJson { get; init; }

    /// <summary>Gets the filter on the receivers.</summary>
    public JsonElement? TargetFilterJson { get; init; }
}
