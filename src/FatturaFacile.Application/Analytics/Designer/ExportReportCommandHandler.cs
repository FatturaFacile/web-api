// <copyright file="ExportReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Export;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Exports a report that is not saved.</summary>
/// <param name="planner">The planner.</param>
/// <param name="exporter">The exporter.</param>
public sealed class ExportReportCommandHandler(ReportPlanner planner, ReportExporter exporter)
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
        return await exporter.ExportAsync(export, cancellationToken).ConfigureAwait(false);
    }
}
