// <copyright file="ExportScheduleOutcomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>A saved schedule with the webhook secret, which is shown only when it is created.</summary>
/// <param name="Schedule">The schedule.</param>
/// <param name="WebhookSecret">The new secret, if any.</param>
public sealed record ExportScheduleOutcomeDto(ExportScheduleDto Schedule, string? WebhookSecret);
