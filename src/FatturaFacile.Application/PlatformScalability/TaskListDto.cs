// <copyright file="TaskListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>A page of the tasks of the user.</summary>
/// <param name="Items">The tasks.</param>
/// <param name="NextCursor">The next cursor.</param>
/// <param name="HasMore">Whether more exist.</param>
/// <param name="ActiveCount">The tasks pending or running.</param>
/// <param name="ConcurrentHeavyJobs">The tasks the plan runs at once.</param>
public sealed record TaskListDto(IReadOnlyList<BackgroundTaskDto> Items, string? NextCursor, bool HasMore, int ActiveCount, int ConcurrentHeavyJobs);
