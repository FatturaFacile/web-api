// <copyright file="ExportPayrollReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Handles <see cref="ExportPayrollReconciliationQuery"/>: the month has to be locked, the file is built from its snapshot.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="periods">The closed months.</param>
/// <param name="exporter">The exporter.</param>
public sealed class ExportPayrollReconciliationQueryHandler(IRepository<PayrollReconciliation> snapshots, TimePeriods periods, ReconciliationExporter exporter)
    : IRequestHandler<ExportPayrollReconciliationQuery, TimeExportFile>
{
    /// <inheritdoc/>
    public Task<TimeExportFile> Handle(ExportPayrollReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeExportFile> HandleCoreAsync(ExportPayrollReconciliationQuery request, CancellationToken cancellationToken)
    {
        var (year, month) = (request.Year, request.Month);
        var snapshot = await periods.IsClosedAsync(year, month, cancellationToken).ConfigureAwait(false)
            ? (await snapshots.ListAsync(x => x.Year == year && x.Month == month && x.Status == PayrollReconciliationStatuses.Active, cancellationToken).ConfigureAwait(false))
                .OrderByDescending(x => x.LockedAt).FirstOrDefault()
            : null;
        return snapshot is null
            ? throw ReconciliationErrors.NotLocked(year, month)
            : await exporter.ExportAsync(snapshot, request.Format!, request.Jurisdiction, cancellationToken).ConfigureAwait(false);
    }
}
