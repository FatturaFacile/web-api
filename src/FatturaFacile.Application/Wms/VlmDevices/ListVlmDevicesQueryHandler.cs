// <copyright file="ListVlmDevicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Handles <see cref="ListVlmDevicesQuery"/>.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="reader">The presenter.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListVlmDevicesQueryHandler(IRepository<VlmDevice> devices, VlmDeviceReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListVlmDevicesQuery, GridResult<VlmDeviceDto>>
{
    /// <inheritdoc />
    public Task<GridResult<VlmDeviceDto>> Handle(ListVlmDevicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<VlmDevice> Narrow(IQueryable<VlmDevice> query, ListVlmDevicesQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(d => d.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Vendor))
        {
            var vendor = request.Vendor;
            query = query.Where(d => d.Vendor == vendor);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(d => d.Status == status);
        }

        if (WmsRules.ReadBooleanFilter(request.IsActive) is { } active)
        {
            query = query.Where(d => d.IsActive == active);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(d => d.Code.ToUpperInvariant().Contains(term) || d.Name.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<VlmDeviceDto>> HandleCoreAsync(ListVlmDevicesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(devices.Query(), request).OrderBy(d => d.Code).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(source, VlmDeviceGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<VlmDeviceDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<VlmDeviceDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
