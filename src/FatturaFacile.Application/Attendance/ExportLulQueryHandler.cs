// <copyright file="ExportLulQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="ExportLulQuery"/>.</summary>
/// <param name="reports">The reports.</param>
/// <param name="renderer">The renderer.</param>
public sealed class ExportLulQueryHandler(AttendanceReports reports, AttReportRenderer renderer) : IRequestHandler<ExportLulQuery, TimeExportFile>
{
    /// <inheritdoc/>
    public Task<TimeExportFile> Handle(ExportLulQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeExportFile> HandleCoreAsync(ExportLulQuery request, CancellationToken cancellationToken)
    {
        _ = AttExportRules.TryMonth(request.Month, out var year, out var month);
        var report = await reports.LulAsync(year, month, request.EmployeeId, request.DepartmentId, cancellationToken).ConfigureAwait(false);
        return await renderer.RenderAsync(report, request.Format ?? AttReportKinds.Csv, cancellationToken).ConfigureAwait(false);
    }
}
