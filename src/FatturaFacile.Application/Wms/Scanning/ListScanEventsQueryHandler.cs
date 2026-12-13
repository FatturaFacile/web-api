// <copyright file="ListScanEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Handles <see cref="ListScanEventsQuery"/>.
/// </summary>
/// <param name="events">The events.</param>
/// <param name="devices">The devices.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListScanEventsQueryHandler(IRepository<WmsScanEvent> events, IRepository<ScannerDevice> devices, IMapper mapper, IGridQuery gridQuery)
    : IRequestHandler<ListScanEventsQuery, GridResult<ScanEventDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ScanEventDto>> Handle(ListScanEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<WmsScanEvent> Narrow(IQueryable<WmsScanEvent> query, ListScanEventsQuery request)
    {
        if (Guid.TryParse(request.DeviceId, out var deviceId))
        {
            query = query.Where(e => e.DeviceId == deviceId);
        }

        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(e => e.WarehouseId == warehouseId);
        }

        if (Guid.TryParse(request.UserId, out var userId))
        {
            query = query.Where(e => e.UserId == userId);
        }

        if (!string.IsNullOrEmpty(request.Workflow))
        {
            var workflow = request.Workflow;
            query = query.Where(e => e.Workflow == workflow);
        }

        if (!string.IsNullOrEmpty(request.Signal))
        {
            var signal = request.Signal;
            query = query.Where(e => e.Signal == signal);
        }

        if (request.From is { } from)
        {
            query = query.Where(e => e.ScannedAt >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(e => e.ScannedAt <= to);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL LOWER, the case insensitive search of both engines.
            var term = request.Search.Trim().ToLower();
            query = query.Where(e => e.RawScan.ToLower().Contains(term) || e.Message.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        return query;
    }

    private async Task<GridResult<ScanEventDto>> HandleCoreAsync(ListScanEventsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(events.Query(), request).OrderByDescending(e => e.ScannedAt).ThenByDescending(e => e.Id);
        var result = await gridQuery.ExecuteAsync(source, ScanEventGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ScanEventDto>(values);
        }

        var page = result.Page!;
        var ids = page.Items.Select(e => e.DeviceId).OfType<Guid>().Distinct().ToList();
        var names = (await devices.ListAsync(d => ids.Contains(d.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id, d => d.Name);
        var rows = page.Items.Select(e => mapper.Map<ScanEventDto>(e) with { DeviceName = e.DeviceId is { } id ? names.GetValueOrDefault(id) : null }).ToList();
        return GridResult.FromPage(new GridPagedResult<ScanEventDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
