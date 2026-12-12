// <copyright file="ListScannerDevicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Handles <see cref="ListScannerDevicesQuery"/>.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="reader">The presenter.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListScannerDevicesQueryHandler(IRepository<ScannerDevice> devices, ScannerDeviceReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListScannerDevicesQuery, GridResult<ScannerDeviceDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ScannerDeviceDto>> Handle(ListScannerDevicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ScannerDevice> Narrow(IQueryable<ScannerDevice> query, ListScannerDevicesQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(d => d.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.VendorDriver))
        {
            var driver = request.VendorDriver;
            query = query.Where(d => d.VendorDriver == driver);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(d => d.Status == status);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(d => d.Name.ToUpperInvariant().Contains(term) || d.DeviceUid.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<ScannerDeviceDto>> HandleCoreAsync(ListScannerDevicesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(devices.Query(), request).OrderBy(d => d.Name).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(source, ScannerDeviceGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ScannerDeviceDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<ScannerDeviceDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
