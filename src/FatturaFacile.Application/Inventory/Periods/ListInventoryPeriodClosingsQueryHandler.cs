// <copyright file="ListInventoryPeriodClosingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Handles <see cref="ListInventoryPeriodClosingsQuery"/>.
/// </summary>
/// <param name="closings">The closings.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListInventoryPeriodClosingsQueryHandler(IRepository<InventoryPeriodClosing> closings, IRepository<Warehouse> warehouses, IGridQuery gridQuery)
    : IRequestHandler<ListInventoryPeriodClosingsQuery, GridResult<InventoryPeriodClosingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InventoryPeriodClosingDto>> Handle(ListInventoryPeriodClosingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InventoryPeriodClosingDto>> HandleCoreAsync(ListInventoryPeriodClosingsQuery request, CancellationToken cancellationToken)
    {
        var query = closings.Query();
        if (!string.IsNullOrEmpty(request.Period))
        {
            var period = request.Period;
            query = query.Where(c => c.Period == period);
        }

        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(c => c.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(c => c.Status == status);
        }

        var ordered = query.OrderByDescending(c => c.Period).ThenBy(c => c.WarehouseId);
        var page = await gridQuery.ExecuteAsync(ordered, InventoryPeriodClosingListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var ids = page.Page is { } rowsOfPage ? rowsOfPage.Items.Select(c => c.WarehouseId).Distinct().ToArray() : [];
        var found = ids.Length == 0 ? [] : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var byId = found.ToDictionary(w => w.Id);
        return page.Map(c => InventoryPeriodClosingDto.From(c, byId.GetValueOrDefault(c.WarehouseId), lines: null));
    }
}
