// <copyright file="StockReservationAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Reserves stock for a document (the legacy "StockReservationService::allocate"): takes the quantity from the stock records of a
/// warehouse in the picking order of the item (FEFO, FIFO or LIFO), holds it on them and remembers the share of each record so the hold
/// can be given back. Stock in quarantine, locked bins, expired lots and blocked lots are never taken.
/// </summary>
/// <param name="reservations">The reservations.</param>
/// <param name="lines">The reservation lines.</param>
/// <param name="quants">The stock records.</param>
/// <param name="planner">The allocation planner.</param>
/// <param name="currentUser">The current user.</param>
public sealed class StockReservationAllocator(
    IRepository<StockReservation> reservations,
    IRepository<StockReservationLine> lines,
    IRepository<StockQuant> quants,
    StockAllocationPlanner planner,
    ICurrentUserService currentUser)
{
    /// <summary>
    /// Reserves a quantity of an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="lotId">The lot to take, or <see langword="null"/> for any lot.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="reservedForType">The table of the document the stock is held for.</param>
    /// <param name="reservedForId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reservation.</returns>
    /// <exception cref="BusinessRuleViolationException">The stock available does not cover the quantity.</exception>
    public Task<StockReservation> AllocateAsync(StockItem item, Warehouse warehouse, Guid? lotId, decimal quantity, string reservedForType, Guid reservedForId, CancellationToken cancellationToken) =>
        AllocateAsync(item, warehouse, new StockReservationRequest(quantity, reservedForType, reservedForId) { LotId = lotId }, cancellationToken);

    /// <summary>
    /// Reserves a quantity of an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="request">What to reserve.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reservation.</returns>
    /// <exception cref="BusinessRuleViolationException">The stock available does not cover the quantity.</exception>
    public Task<StockReservation> AllocateAsync(StockItem item, Warehouse warehouse, StockReservationRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(request);
        return AllocateCoreAsync(item, warehouse, request, cancellationToken);
    }

    private async Task<StockReservation> AllocateCoreAsync(StockItem item, Warehouse warehouse, StockReservationRequest request, CancellationToken cancellationToken)
    {
        var wanted = InventoryMath.Quantity(request.Quantity);
        var shares = new List<(Guid QuantId, decimal Share)>();
        var remaining = wanted;
        foreach (var available in await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false))
        {
            if (remaining <= 0m)
            {
                break;
            }

            if ((request.LotId is not null && available.LotId != request.LotId) || (request.BinId is not null && available.WarehouseBinId != request.BinId))
            {
                continue;
            }

            var share = Math.Min(decimal.Parse(available.QuantityAvailable, CultureInfo.InvariantCulture), remaining);
            if (share > 0m)
            {
                shares.Add((available.QuantId, share));
                remaining -= share;
            }
        }

        if (remaining > 0m)
        {
            throw InventoryErrors.ReservationNotCovered(item.Sku, wanted, wanted - remaining);
        }

        var reservation = new StockReservation(item.Id, warehouse.Id, wanted);
        reservation.AssignCompany(warehouse.CompanyId);
        reservation.HeldFor(request.LotId, request.ReservedForType, request.ReservedForId, currentUser.UserId);
        reservation.ExpireAt(request.ExpiresAt);
        await reservations.AddAsync(reservation, cancellationToken).ConfigureAwait(false);
        foreach (var (quantId, share) in shares)
        {
            var quant = await quants.GetByIdAsync(quantId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockQuant), quantId);
            quant.SetReserved(InventoryMath.Quantity(quant.QuantityReserved + share));
            quants.Update(quant);
            await lines.AddAsync(new StockReservationLine(reservation.Id, quantId, share), cancellationToken).ConfigureAwait(false);
        }

        return reservation;
    }
}
