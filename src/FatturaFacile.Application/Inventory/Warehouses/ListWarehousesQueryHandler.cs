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
    private static readonly GridColumnMap<Warehouse> Columns = new GridColumnMap<Warehouse>()
        .Add("id", w => w.Id)
        .Add("company_id", w => w.CompanyId)
        .Add("code", w => w.Code)
        .Add("name", w => w.Name)
        .Add("is_primary", w => w.IsPrimary)
        .Add("warehouse_type", w => w.WarehouseType)
        .Add("is_active", w => w.IsActive)
        .Add("is_virtual", w => w.IsVirtual)
        .Add("city", w => w.City)
        .Add("country", w => w.Country)
        .Add("legal_owner_type", w => w.LegalOwnerType)
        .Add("primary_state", w => w.IsPrimary ? "primary" : "secondary");

    /// <inheritdoc/>
    public Task<GridResult<WarehouseDto>> Handle(ListWarehousesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gridQuery.ExecuteAsync(
            warehouses.Query().OrderBy(w => w.Name).ThenBy(w => w.Id),
            Columns,
            request.Grid,
            q => q.ProjectTo<WarehouseDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
