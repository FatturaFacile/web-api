// <copyright file="ListSalesOrderAutoReservationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Handles <see cref="ListSalesOrderAutoReservationsQuery"/> (the legacy "SalesOrderAutoReservationController::index").
/// </summary>
/// <param name="runs">The reservation runs.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListSalesOrderAutoReservationsQueryHandler(IRepository<SalesOrderAutoReservation> runs, IGridQuery gridQuery)
    : IRequestHandler<ListSalesOrderAutoReservationsQuery, GridResult<SalesOrderAutoReservationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SalesOrderAutoReservationDto>> Handle(ListSalesOrderAutoReservationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SalesOrderAutoReservationDto>> HandleCoreAsync(ListSalesOrderAutoReservationsQuery request, CancellationToken cancellationToken)
    {
        var query = runs.Query();
        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(r => r.WarehouseId == warehouseId);
        }

        if (request.Status is { } status)
        {
            query = query.Where(r => r.Status == status);
        }

        var ordered = query.OrderByDescending(r => r.ProcessedAt).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, SalesOrderAutoReservationListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(SalesOrderAutoReservationDto.From);
    }
}
