// <copyright file="ExportRunRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Writes the on-demand exports to the execution log. No file is kept.</summary>
/// <param name="runs">The runs.</param>
/// <param name="access">The access rules.</param>
public sealed class ExportRunRecorder(IRepository<ExportRun> runs, DesignedReportAccess access)
{
    /// <summary>Records a completed export.</summary>
    /// <param name="export">The file.</param>
    /// <param name="request">What was exported.</param>
    /// <param name="startedAt">The timestamp the export started at.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the run is added.</returns>
    public Task RecordAsync(AnalyticsExport export, Export.ExportRequest request, long startedAt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(export);
        ArgumentNullException.ThrowIfNull(request);
        return runs.AddAsync(
            new ExportRun
            {
                UserId = access.UserId,
                DesignedReportId = request.ReportId,
                Dataset = request.Plan.Dataset.Key,
                Format = request.Format,
                Locale = request.Locale,
                Status = ScheduleVocabulary.Completed,
                RowCount = export.RowCount,
                Truncated = export.Truncated,
                DurationMs = (int)TimeProvider.System.GetElapsedTime(startedAt).TotalMilliseconds,
                SizeBytes = export.Content.Length,
            },
            cancellationToken);
    }
}
