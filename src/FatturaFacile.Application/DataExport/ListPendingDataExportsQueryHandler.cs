// <copyright file="ListPendingDataExportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Lists the pending work.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="jobs">The exports.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListPendingDataExportsQueryHandler(
    IRepository<DataExportSchedule> schedules,
    IRepository<DataExportJob> jobs,
    ITenantCalendar calendar,
    IQueryExecutor executor)
    : IRequestHandler<ListPendingDataExportsQuery, PendingDataExportsDto>
{
    private const int BatchSize = 50;

    /// <inheritdoc/>
    public async Task<PendingDataExportsDto> Handle(ListPendingDataExportsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var due = await executor
            .ToListAsync(schedules.Query().Where(s => s.IsActive && s.NextRunOn <= today).Select(s => s.Id), cancellationToken)
            .ConfigureAwait(false);
        var queued = await executor
            .ToListAsync(
                jobs.Query().Where(j => j.Status == DataExportStatuses.Queued).OrderBy(j => j.CreatedAt).Select(j => j.Id).Take(BatchSize),
                cancellationToken)
            .ConfigureAwait(false);
        return new PendingDataExportsDto(due, queued);
    }
}
