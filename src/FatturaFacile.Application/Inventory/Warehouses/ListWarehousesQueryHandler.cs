// <copyright file="ListWarehousesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="ListWarehousesQuery"/>.
/// </summary>
/// <param name="warehouses">The warehouse repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWarehousesQueryHandler(IRepository<Warehouse> warehouses, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListWarehousesQuery, GridResult<WarehouseDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WarehouseDto>> Handle(ListWarehousesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gridQuery.ExecuteAsync(
            warehouses.Query().OrderBy(w => w.Name).ThenBy(w => w.Id),
            WarehouseListing.Columns,
            request.Grid,
            q => q.ProjectTo<WarehouseDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
