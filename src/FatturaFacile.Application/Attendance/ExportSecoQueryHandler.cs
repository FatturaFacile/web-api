// <copyright file="ExportSecoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="ExportSecoQuery"/>.</summary>
/// <param name="reports">The reports.</param>
/// <param name="renderer">The renderer.</param>
public sealed class ExportSecoQueryHandler(AttendanceReports reports, AttReportRenderer renderer) : IRequestHandler<ExportSecoQuery, TimeExportFile>
{
    /// <inheritdoc/>
    public Task<TimeExportFile> Handle(ExportSecoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeExportFile> HandleCoreAsync(ExportSecoQuery request, CancellationToken cancellationToken)
    {
        var report = await reports.SecoAsync(request.From!.Value, request.To!.Value, request.EmployeeId, request.DepartmentId, cancellationToken).ConfigureAwait(false);
        return await renderer.RenderAsync(report, request.Format ?? AttReportKinds.Csv, cancellationToken).ConfigureAwait(false);
    }
}
