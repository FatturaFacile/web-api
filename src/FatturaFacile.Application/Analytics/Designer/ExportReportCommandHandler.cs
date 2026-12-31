// <copyright file="ExportReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Export;
using FatturaFacile.Application.Analytics.Schedules;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Exports a report that is not saved.</summary>
/// <param name="planner">The planner.</param>
/// <param name="exporter">The exporter.</param>
/// <param name="recorder">The execution log.</param>
public sealed class ExportReportCommandHandler(ReportPlanner planner, ReportExporter exporter, ExportRunRecorder recorder)
    : IRequestHandler<ExportReportCommand, AnalyticsExport>
{
    /// <inheritdoc/>
    public Task<AnalyticsExport> Handle(ExportReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AnalyticsExport> HandleCoreAsync(ExportReportCommand request, CancellationToken cancellationToken)
    {
        var plan = await planner.BuildAsync(request.Document, "spec.", requirePivot: false, cancellationToken).ConfigureAwait(false);
        var export = new ExportRequest(plan, Name: null, ReportId: null, request.Format!, request.Locale);
        var started = TimeProvider.System.GetTimestamp();
        var file = await exporter.ExportAsync(export, cancellationToken).ConfigureAwait(false);
        await recorder.RecordAsync(file, export, started, cancellationToken).ConfigureAwait(false);
        return file;
    }
}
