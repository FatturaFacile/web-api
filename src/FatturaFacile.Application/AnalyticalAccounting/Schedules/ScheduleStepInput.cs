// <copyright file="ScheduleStepInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>A step of a step-down schedule as the form sends it (Laravel "ScheduleRequest" "steps.*").</summary>
/// <param name="StepOrder">The position of the step in the cascade, from 1, distinct in the schedule.</param>
/// <param name="SourceCenterId">The sending center, distinct in the schedule.</param>
/// <param name="DriverType">The driver type: AREA_SQM, HEADCOUNT_FTE, MACHINE_HOURS, REVENUE_VOLUME, FIXED_PERCENTAGE or CUSTOM.</param>
/// <param name="AllocationDriverId">The allocation driver; the first active driver of the type is used when it is not sent.</param>
/// <param name="IncludeDescendants">Whether the descendants of the sender send with it.</param>
/// <param name="FixedWeights">The fixed percentages by receiving center, as a JSON object; they must add up to 100 for FIXED_PERCENTAGE.</param>
/// <param name="TargetFilter">The filter on the receivers ("center_ids", "categories"), as a JSON object.</param>
public sealed record ScheduleStepInput(
    int? StepOrder,
    Guid? SourceCenterId,
    string? DriverType,
    Guid? AllocationDriverId,
    bool? IncludeDescendants,
    JsonElement? FixedWeights,
    JsonElement? TargetFilter);
