// <copyright file="ListExportRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The latest runs the caller sees.</summary>
/// <param name="DesignedReportId">The report filter.</param>
/// <param name="ScheduleId">The schedule filter.</param>
public sealed record ListExportRunsQuery(string? DesignedReportId, string? ScheduleId) : IQuery<IReadOnlyList<ExportRunDto>>;
