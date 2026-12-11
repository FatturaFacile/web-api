// <copyright file="ListStockReservationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Handles <see cref="ListStockReservationsQuery"/> (the legacy "StockReservationController::index").
/// </summary>
/// <param name="reservations">The reservations.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListStockReservationsQueryHandler(IRepository<StockReservation> reservations, StockReservationDtoBuilder builder, IGridQuery gridQuery)
    : IRequestHandler<ListStockReservationsQuery, GridResult<StockReservationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<StockReservationDto>> Handle(ListStockReservationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<StockReservationDto>> HandleCoreAsync(ListStockReservationsQuery request, CancellationToken cancellationToken)
    {
        var query = reservations.Query();
        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(r => r.WarehouseId == warehouseId);
        }

        if (request.ItemFilterRequested)
        {
            var itemId = request.StockItemId ?? Guid.Empty;
            query = query.Where(r => r.StockItemId == itemId);
        }

        if (request.Status is { } status)
        {
            query = query.Where(r => r.Status == status);
        }

        var ordered = query.OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, StockReservationListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var rowsOfPage = page.Page is { } found ? found.Items : [];
        var dtos = await builder.BuildAsync([.. rowsOfPage], cancellationToken).ConfigureAwait(false);
        var byId = dtos.ToDictionary(d => d.Id);
        return page.Map(r => byId[r.Id]);
    }
}
