// <copyright file="ListShipmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Lists shipments, newest first.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListShipmentsQueryHandler(IRepository<WmsShipment> shipments, ShipmentReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListShipmentsQuery, GridResult<ShipmentDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ShipmentDto>> Handle(ListShipmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<WmsShipment> Narrow(IQueryable<WmsShipment> query, ListShipmentsQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(s => s.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(s => s.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL LOWER, the case insensitive search of both engines.
            var term = request.Search.Trim().ToLower();
            query = query.Where(s => s.ShipmentNumber.ToLower().Contains(term) || (s.TrackingNumber != null && s.TrackingNumber.ToLower().Contains(term)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        return query;
    }

    private async Task<GridResult<ShipmentDto>> HandleCoreAsync(ListShipmentsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(shipments.Query(), request).OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, ShipmentGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ShipmentDto>(values);
        }

        var page = result.Page!;
        var rows = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<ShipmentDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
