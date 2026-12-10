// <copyright file="ListInventoryCountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="ListInventoryCountsQuery"/>.
/// </summary>
/// <param name="sessions">The count sessions.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListInventoryCountsQueryHandler(IRepository<InventoryCountSession> sessions, IRepository<Warehouse> warehouses, IGridQuery gridQuery)
    : IRequestHandler<ListInventoryCountsQuery, GridResult<InventoryCountSessionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InventoryCountSessionDto>> Handle(ListInventoryCountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InventoryCountSessionDto>> HandleCoreAsync(ListInventoryCountsQuery request, CancellationToken cancellationToken)
    {
        var query = sessions.Query();
        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(s => s.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(s => s.Status == status);
        }

        var ordered = query.OrderByDescending(s => s.CreatedAt).ThenBy(s => s.Id);
        var page = await gridQuery.ExecuteAsync(ordered, InventoryCountListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var ids = page.Page is { } rowsOfPage ? rowsOfPage.Items.Select(s => s.WarehouseId).Distinct().ToArray() : [];
        var found = ids.Length == 0 ? [] : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var byId = found.ToDictionary(w => w.Id);
        return page.Map(s => InventoryCountSessionDto.From(s, byId.GetValueOrDefault(s.WarehouseId), lines: null, revealFirstCount: false));
    }
}
