// <copyright file="GetWarehouseMapQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// Handles <see cref="GetWarehouseMapQuery"/> (Laravel "CommandCenterController::map").
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="builder">The map builder.</param>
public sealed class GetWarehouseMapQueryHandler(IRepository<Warehouse> warehouses, WarehouseMapBuilder builder)
    : IRequestHandler<GetWarehouseMapQuery, WarehouseMapDto>
{
    /// <inheritdoc/>
    public Task<WarehouseMapDto> Handle(GetWarehouseMapQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarehouseMapDto> HandleCoreAsync(GetWarehouseMapQuery query, CancellationToken cancellationToken)
    {
        var warehouse = await warehouses.GetByIdAsync(query.WarehouseId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.WarehouseNotFound();
        return await builder.BuildAsync(warehouse.Id, query.Metric, cancellationToken).ConfigureAwait(false);
    }
}
