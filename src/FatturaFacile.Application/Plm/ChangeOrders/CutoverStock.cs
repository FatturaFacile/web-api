// <copyright file="CutoverStock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Reservations;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>The effects of a cutover on the warehouse stock of an item.</summary>
/// <param name="quants">The stock quantities.</param>
/// <param name="lots">The lots.</param>
/// <param name="reservations">The reservations.</param>
/// <param name="releaser">The release of reserved quantities.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
public sealed class CutoverStock(
    IRepository<StockQuant> quants,
    IRepository<StockLot> lots,
    IRepository<StockReservation> reservations,
    StockReservationReleaser releaser,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Totals the stock on hand.</summary>
    /// <param name="stockItemId">The inventory item, if the item has one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity.</returns>
    public async Task<decimal> OnHandAsync(Guid? stockItemId, CancellationToken cancellationToken)
    {
        if (stockItemId is not { } id)
        {
            return 0m;
        }

        var rows = await quants.ListAsync(q => q.StockItemId == id, cancellationToken).ConfigureAwait(false);
        return rows.Sum(q => q.QuantityOnHand);
    }

    /// <summary>Quarantines the lots and releases the active reservations of an inventory item.</summary>
    /// <param name="stockItemId">The inventory item, if the item has one.</param>
    /// <param name="orderCode">The change order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of lots quarantined.</returns>
    public async Task<int> BlockAsync(Guid? stockItemId, string orderCode, CancellationToken cancellationToken)
    {
        if (stockItemId is not { } id)
        {
            return 0;
        }

        var reason = $"ECO {orderCode} immediate safety cutover quarantine";
        var free = await lots.ListAsync(l => l.StockItemId == id && !l.IsQuarantined, cancellationToken).ConfigureAwait(false);
        foreach (var lot in free)
        {
            lot.Block(StockLot.ComplianceQuarantine, reason, currentUser.UserId, clock.UtcNow);
            lot.MoveToQuarantine(locationId: null, reason, clock.UtcNow);
            lots.Update(lot);
        }

        foreach (var reservation in await reservations.ListAsync(r => r.StockItemId == id && r.Status == StockReservation.Active, cancellationToken).ConfigureAwait(false))
        {
            _ = await releaser.ReleaseAsync(reservation, cancellationToken).ConfigureAwait(false);
        }

        return free.Count;
    }
}
