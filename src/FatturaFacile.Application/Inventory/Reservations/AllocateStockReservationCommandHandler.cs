// <copyright file="AllocateStockReservationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Handles <see cref="AllocateStockReservationCommand"/> (the legacy "StockReservationController::store").
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="allocator">The reservation allocator.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class AllocateStockReservationCommandHandler(
    IRepository<StockItem> items,
    IRepository<Warehouse> warehouses,
    StockReservationAllocator allocator,
    StockReservationDtoBuilder builder,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : IRequestHandler<AllocateStockReservationCommand, StockReservationDto>
{
    /// <inheritdoc/>
    public Task<StockReservationDto> Handle(AllocateStockReservationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockReservationDto> HandleCoreAsync(AllocateStockReservationCommand command, CancellationToken cancellationToken)
    {
        var itemId = command.StockItemId.Value!.Value;
        var warehouseId = command.WarehouseId.Value!.Value;
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var expiresAt = command.ExpiresAt.Value;
        if (expiresAt is { } moment && moment <= clock.UtcNow)
        {
            throw InventoryReservationErrors.ExpiryInPast();
        }

        var request = new StockReservationRequest(command.Quantity.Value!.Value, command.SourceType.Value!, command.SourceId.Value!.Value)
        {
            LotId = command.LotId.Value,
            BinId = command.WarehouseBinId.Value,
            ExpiresAt = expiresAt,
        };
        var reservation = await allocator.AllocateAsync(item, warehouse, request, cancellationToken).ConfigureAwait(false);

        // Saved before the answer is built: the allocations are read back from the database
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await builder.BuildAsync([reservation], cancellationToken).ConfigureAwait(false))[0];
    }
}
