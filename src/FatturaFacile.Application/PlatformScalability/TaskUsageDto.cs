// <copyright file="TaskUsageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The current usage of the tenant.</summary>
/// <param name="RunningTasks">The tasks running.</param>
/// <param name="QueuedTasks">The tasks waiting.</param>
public sealed record TaskUsageDto(int RunningTasks, int QueuedTasks);
