// <copyright file="GetAvailabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Availability;

/// <summary>
/// Handles <see cref="GetAvailabilityQuery"/>; an unknown item or warehouse is a 404.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="planner">The allocation planner.</param>
public sealed class GetAvailabilityQueryHandler(IRepository<StockItem> items, IRepository<Warehouse> warehouses, StockAllocationPlanner planner)
    : IRequestHandler<GetAvailabilityQuery, AvailabilityDto>
{
    /// <inheritdoc/>
    public Task<AvailabilityDto> Handle(GetAvailabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AvailabilityDto> HandleCoreAsync(GetAvailabilityQuery request, CancellationToken cancellationToken)
    {
        var itemId = request.StockItemId!.Value;
        var warehouseId = request.WarehouseId!.Value;
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var quants = await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false);
        return new AvailabilityDto(StockAllocationPlanner.StrategyFor(item, warehouse), quants);
    }
}
