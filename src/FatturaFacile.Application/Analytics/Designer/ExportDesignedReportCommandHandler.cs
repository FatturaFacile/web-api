// <copyright file="ExportDesignedReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Export;
using FatturaFacile.Application.Analytics.Schedules;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Exports a saved report with the permissions of the caller.</summary>
/// <param name="access">The access rules.</param>
/// <param name="planner">The planner.</param>
/// <param name="exporter">The exporter.</param>
/// <param name="recorder">The execution log.</param>
public sealed class ExportDesignedReportCommandHandler(DesignedReportAccess access, ReportPlanner planner, ReportExporter exporter, ExportRunRecorder recorder)
    : IRequestHandler<ExportDesignedReportCommand, AnalyticsExport>
{
    /// <inheritdoc/>
    public Task<AnalyticsExport> Handle(ExportDesignedReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AnalyticsExport> HandleCoreAsync(ExportDesignedReportCommand request, CancellationToken cancellationToken)
    {
        var report = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var plan = await planner.BuildAsync(StoredReport.Document(report), string.Empty, requirePivot: false, cancellationToken).ConfigureAwait(false);
        var export = new ExportRequest(plan, report.Name, report.Id, request.Format!, request.Locale);
        var started = TimeProvider.System.GetTimestamp();
        var file = await exporter.ExportAsync(export, cancellationToken).ConfigureAwait(false);
        await recorder.RecordAsync(file, export, started, cancellationToken).ConfigureAwait(false);
        return file;
    }
}
