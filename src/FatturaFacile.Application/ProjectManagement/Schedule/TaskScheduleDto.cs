// <copyright file="TaskScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>The computed dates of a task.</summary>
/// <param name="EarlyStart">The earliest start.</param>
/// <param name="EarlyFinish">The earliest finish.</param>
/// <param name="LateStart">The latest start.</param>
/// <param name="LateFinish">The latest finish.</param>
/// <param name="TotalFloatDays">The total float in days.</param>
/// <param name="IsCritical">Whether the task is on the critical path.</param>
public sealed record TaskScheduleDto(DateOnly EarlyStart, DateOnly EarlyFinish, DateOnly LateStart, DateOnly LateFinish, int TotalFloatDays, bool IsCritical);
