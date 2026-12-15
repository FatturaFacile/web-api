// <copyright file="ListScanSyncLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>Handles <see cref="ListScanSyncLogsQuery"/>.</summary>
/// <param name="logs">The logs.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListScanSyncLogsQueryHandler(IRepository<WmsScanSyncLog> logs, IMapper mapper, IGridQuery gridQuery)
    : IRequestHandler<ListScanSyncLogsQuery, GridResult<ScanSyncLogDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ScanSyncLogDto>> Handle(ListScanSyncLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<WmsScanSyncLog> Narrow(IQueryable<WmsScanSyncLog> query, ListScanSyncLogsQuery request)
    {
        if (Guid.TryParse(request.DeviceId, out var deviceId))
        {
            query = query.Where(l => l.DeviceId == deviceId);
        }

        if (Guid.TryParse(request.UserId, out var userId))
        {
            query = query.Where(l => l.UserId == userId);
        }

        if (!string.IsNullOrEmpty(request.Workflow))
        {
            var workflow = request.Workflow;
            query = query.Where(l => l.Workflow == workflow);
        }

        var status = request.ConflictsOnly ? WmsScanSyncStatuses.Conflict : request.SyncStatus;
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(l => l.Status == status);
        }

        if (request.From is { } from)
        {
            query = query.Where(l => l.ScannedAt >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(l => l.ScannedAt <= to);
        }

        return query;
    }

    private async Task<GridResult<ScanSyncLogDto>> HandleCoreAsync(ListScanSyncLogsQuery request, CancellationToken cancellationToken)
    {
        var filtered = Narrow(logs.Query(), request);
        var source = request.ConflictsOnly
            ? filtered.OrderBy(l => l.ScannedAt).ThenBy(l => l.Id)
            : filtered.OrderByDescending(l => l.ScannedAt).ThenByDescending(l => l.Id);
        var result = await gridQuery.ExecuteAsync(source, ScanSyncLogGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ScanSyncLogDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<ScanSyncLogDto>([.. page.Items.Select(mapper.Map<ScanSyncLogDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
