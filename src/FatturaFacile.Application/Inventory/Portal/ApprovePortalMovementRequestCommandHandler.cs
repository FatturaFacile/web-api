// <copyright file="ApprovePortalMovementRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Reservations;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// Handles <see cref="ApprovePortalMovementRequestCommand"/> (the legacy "PortalMovementRequestController::approve"): a withdrawal or
/// a transfer reserves the stock for the customer, a return waits for the goods and reserves nothing. A request that was decided
/// already, or stock that cannot cover the reservation, is a 422.
/// </summary>
/// <param name="requests">The movement requests.</param>
/// <param name="items">The stock items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="allocator">The stock reservation allocator.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ApprovePortalMovementRequestCommandHandler(
    IRepository<PortalMovementRequest> requests,
    IRepository<StockItem> items,
    IRepository<Warehouse> warehouses,
    StockReservationAllocator allocator,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<ApprovePortalMovementRequestCommand, PortalMovementRequestDto>
{
    /// <summary>
    /// The table the reservations of a movement request name as the document they are held for.
    /// </summary>
    public const string ReservedForType = "portal_movement_requests";

    /// <inheritdoc/>
    public Task<PortalMovementRequestDto> Handle(ApprovePortalMovementRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalMovementRequestDto> HandleCoreAsync(ApprovePortalMovementRequestCommand command, CancellationToken cancellationToken)
    {
        var movementRequest = await requests.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PortalMovementRequest), command.Id);
        if (!movementRequest.IsPending)
        {
            throw InventoryErrors.PortalRequestAlreadyDecided();
        }

        Guid? reservationId = null;
        if (!string.Equals(movementRequest.RequestType, PortalMovementRequest.Return, StringComparison.Ordinal))
        {
            var item = await items.GetByIdAsync(movementRequest.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), movementRequest.StockItemId);
            var warehouse = await warehouses.GetByIdAsync(movementRequest.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), movementRequest.WarehouseId);
            var reservation = await allocator
                .AllocateAsync(item, warehouse, movementRequest.LotId, movementRequest.Quantity, ReservedForType, movementRequest.Id, cancellationToken)
                .ConfigureAwait(false);
            reservationId = reservation.Id;
        }

        movementRequest.Approve(currentUser.UserId, clock.UtcNow, command.DecisionNote.Value, reservationId);
        requests.Update(movementRequest);
        return PortalMovementRequestDto.From(movementRequest);
    }
}
