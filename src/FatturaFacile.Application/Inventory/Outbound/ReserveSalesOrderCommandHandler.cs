// <copyright file="ReserveSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Handles <see cref="ReserveSalesOrderCommand"/> (the legacy "OutboundController::reserve").
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="reserver">The sales order reserver.</param>
/// <param name="clock">The clock.</param>
public sealed class ReserveSalesOrderCommandHandler(IRepository<SalesOrder> orders, IRepository<Warehouse> warehouses, SalesOrderStockReserver reserver, IDateTimeProvider clock)
    : IRequestHandler<ReserveSalesOrderCommand, SalesOrderAutoReservationDto>
{
    /// <inheritdoc/>
    public Task<SalesOrderAutoReservationDto> Handle(ReserveSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesOrderAutoReservationDto> HandleCoreAsync(ReserveSalesOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(SalesOrder), command.Id);
        var warehouseId = command.WarehouseId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var expiresAt = command.ExpiresAt.Value;
        if (expiresAt is { } moment && moment <= clock.UtcNow)
        {
            throw InventoryReservationErrors.ExpiryInPast();
        }

        var run = await reserver.ReserveAsync(order, warehouse, expiresAt, cancellationToken).ConfigureAwait(false);
        return SalesOrderAutoReservationDto.From(run);
    }
}
