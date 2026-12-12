// <copyright file="ListInventoryWarehousesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="ListInventoryWarehousesQuery"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListInventoryWarehousesQueryHandler(IRepository<Warehouse> warehouses, WarehouseDetailBuilder builder, IGridQuery gridQuery)
    : IRequestHandler<ListInventoryWarehousesQuery, GridResult<WarehouseDetailDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WarehouseDetailDto>> Handle(ListInventoryWarehousesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WarehouseDetailDto>> HandleCoreAsync(ListInventoryWarehousesQuery request, CancellationToken cancellationToken)
    {
        var query = warehouses.Query();
        if (request.Type is { } type)
        {
            query = query.Where(w => w.WarehouseType == type);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(w => w.IsActive == active);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(w => w.Code).ThenBy(w => w.Id), WarehouseListing.Columns, request.Grid, found => found, cancellationToken).ConfigureAwait(false);
        var rows = page.Page is { } current ? current.Items : [];
        var dtos = await builder.BuildAsync([.. rows], cancellationToken).ConfigureAwait(false);
        var byId = dtos.ToDictionary(d => d.Id);
        return page.Map(w => byId[w.Id]);
    }
}
