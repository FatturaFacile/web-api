// <copyright file="StockReservationReleaser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Gives the stock of a reservation back (the legacy "StockReservationService::release"): the share each line holds on its stock record
/// is taken off the reserved quantity and the reservation is marked as released.
/// </summary>
/// <param name="lines">The reservation lines.</param>
/// <param name="quants">The stock records.</param>
/// <param name="reservations">The reservations.</param>
public sealed class StockReservationReleaser(
    IRepository<StockReservationLine> lines,
    IRepository<StockQuant> quants,
    IRepository<StockReservation> reservations)
{
    /// <summary>
    /// Releases a reservation; one that is released already stays as it is.
    /// </summary>
    /// <param name="reservation">The reservation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the reservation held stock and was released now.</returns>
    public Task<bool> ReleaseAsync(StockReservation reservation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(reservation);
        return ReleaseCoreAsync(reservation, cancellationToken);
    }

    private async Task<bool> ReleaseCoreAsync(StockReservation reservation, CancellationToken cancellationToken)
    {
        if (!reservation.IsActive)
        {
            return false;
        }

        var reservationId = reservation.Id;
        var held = await lines.ListAsync(l => l.StockReservationId == reservationId, cancellationToken).ConfigureAwait(false);
        var quantIds = held.Select(l => l.StockQuantId).Distinct().ToArray();
        var stock = (await quants.ListAsync(q => quantIds.Contains(q.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(q => q.Id);
        foreach (var line in held)
        {
            if (stock.TryGetValue(line.StockQuantId, out var quant))
            {
                quant.SetReserved(Math.Max(0m, InventoryMath.Quantity(quant.QuantityReserved - line.Quantity)));
                quants.Update(quant);
            }
        }

        reservation.Release();
        reservations.Update(reservation);
        return true;
    }
}
