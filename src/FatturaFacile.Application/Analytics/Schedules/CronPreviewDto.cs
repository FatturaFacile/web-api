// <copyright file="CronPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The next runs of a cron expression.</summary>
/// <param name="NextRuns">The runs, with the offset of the time zone.</param>
public sealed record CronPreviewDto(IReadOnlyList<DateTimeOffset> NextRuns);
