// <copyright file="ExportAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="ExportAuditQuery"/>.</summary>
/// <param name="reports">The reports.</param>
/// <param name="renderer">The renderer.</param>
public sealed class ExportAuditQueryHandler(AttendanceReports reports, AttReportRenderer renderer) : IRequestHandler<ExportAuditQuery, TimeExportFile>
{
    /// <inheritdoc/>
    public Task<TimeExportFile> Handle(ExportAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeExportFile> HandleCoreAsync(ExportAuditQuery request, CancellationToken cancellationToken)
    {
        var report = await reports.AuditAsync(request.Jurisdiction!, request.From!.Value, request.To!.Value, request.EmployeeId, request.DepartmentId, cancellationToken).ConfigureAwait(false);
        return await renderer.RenderAsync(report, request.Format ?? AttReportKinds.Csv, cancellationToken).ConfigureAwait(false);
    }
}
