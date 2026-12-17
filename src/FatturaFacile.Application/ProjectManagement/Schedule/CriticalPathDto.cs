// <copyright file="CriticalPathDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>The critical path of the tasks of a project, in calendar days.</summary>
/// <param name="ProjectStart">The first day of the network.</param>
/// <param name="ProjectFinish">The last day of the network.</param>
/// <param name="DurationDays">The length in days.</param>
/// <param name="CriticalPath">The critical tasks by early start.</param>
/// <param name="Tasks">The computed dates by task.</param>
public sealed record CriticalPathDto(DateOnly ProjectStart, DateOnly ProjectFinish, int DurationDays, IReadOnlyList<Guid> CriticalPath, IReadOnlyDictionary<Guid, TaskScheduleDto> Tasks);
