// <copyright file="ListInventoryAdjustmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Handles <see cref="ListInventoryAdjustmentsQuery"/>.
/// </summary>
/// <param name="adjustments">The adjustments.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListInventoryAdjustmentsQueryHandler(IRepository<InventoryAdjustment> adjustments, IRepository<Warehouse> warehouses, IGridQuery gridQuery)
    : IRequestHandler<ListInventoryAdjustmentsQuery, GridResult<InventoryAdjustmentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InventoryAdjustmentDto>> Handle(ListInventoryAdjustmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InventoryAdjustmentDto>> HandleCoreAsync(ListInventoryAdjustmentsQuery request, CancellationToken cancellationToken)
    {
        var query = adjustments.Query();
        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(a => a.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(a => a.Status == status);
        }

        var ordered = query.OrderByDescending(a => a.CreatedAt).ThenBy(a => a.Id);
        var page = await gridQuery.ExecuteAsync(ordered, InventoryAdjustmentListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var ids = page.Page is { } rowsOfPage ? rowsOfPage.Items.Select(a => a.WarehouseId).Distinct().ToArray() : [];
        var found = ids.Length == 0 ? [] : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var byId = found.ToDictionary(w => w.Id);
        return page.Map(a => InventoryAdjustmentDto.From(a, byId.GetValueOrDefault(a.WarehouseId)));
    }
}
