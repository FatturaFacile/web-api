// <copyright file="PreviewCronQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The next runs of a cron expression.</summary>
/// <param name="CronExpression">The expression.</param>
/// <param name="Timezone">The time zone.</param>
public sealed record PreviewCronQuery(string? CronExpression, string? Timezone) : IQuery<CronPreviewDto>;
