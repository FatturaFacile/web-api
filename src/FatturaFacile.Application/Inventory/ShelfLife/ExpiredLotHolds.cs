// <copyright file="ExpiredLotHolds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Reservations;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Frees the reservations and the pending pick stops that hold stock of an expired lot (the legacy "ExpiredLotQuarantineService::releaseHolds").
/// </summary>
/// <param name="reservations">The reservations.</param>
/// <param name="reservationLines">The reservation lines.</param>
/// <param name="pickLines">The pick lines.</param>
/// <param name="quants">The stock records.</param>
/// <param name="releaser">The reservation releaser.</param>
public sealed class ExpiredLotHolds(
    IRepository<StockReservation> reservations,
    IRepository<StockReservationLine> reservationLines,
    IRepository<StockPickLine> pickLines,
    IRepository<StockQuant> quants,
    StockReservationReleaser releaser)
{
    /// <summary>
    /// Releases the holds on a lot.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="stock">The stock records of the lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reservations released and the pick stops cancelled.</returns>
    public Task<(int Reservations, int PickLines)> ReleaseAsync(StockLot lot, IReadOnlyList<StockQuant> stock, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        ArgumentNullException.ThrowIfNull(stock);
        return ReleaseCoreAsync(lot, stock, cancellationToken);
    }

    private async Task<(int Reservations, int PickLines)> ReleaseCoreAsync(StockLot lot, IReadOnlyList<StockQuant> stock, CancellationToken cancellationToken)
    {
        var released = await ReleaseReservationsAsync(lot, stock, cancellationToken).ConfigureAwait(false);
        var cancelled = await CancelPickLinesAsync(lot, stock, cancellationToken).ConfigureAwait(false);
        return (released, cancelled);
    }

    private async Task<int> ReleaseReservationsAsync(StockLot lot, IReadOnlyList<StockQuant> stock, CancellationToken cancellationToken)
    {
        var lotId = lot.Id;
        var quantIds = stock.Select(q => q.Id).ToArray();
        var held = await reservationLines.ListAsync(l => quantIds.Contains(l.StockQuantId), cancellationToken).ConfigureAwait(false);
        var reservationIds = held.Select(l => l.StockReservationId).Distinct().ToArray();
        var active = await reservations.ListAsync(r => (reservationIds.Contains(r.Id) || r.LotId == lotId) && r.Status == StockReservation.Active, cancellationToken).ConfigureAwait(false);
        var count = 0;
        foreach (var reservation in active.OrderBy(r => r.Id))
        {
            if (await releaser.ReleaseAsync(reservation, cancellationToken).ConfigureAwait(false))
            {
                count++;
            }
        }

        return count;
    }

    private async Task<int> CancelPickLinesAsync(StockLot lot, IReadOnlyList<StockQuant> stock, CancellationToken cancellationToken)
    {
        var lotId = lot.Id;
        var pending = await pickLines.ListAsync(l => l.LotId == lotId && l.Status == StockPickLine.Pending, cancellationToken).ConfigureAwait(false);
        foreach (var line in pending.OrderBy(l => l.Id))
        {
            var quant = stock.FirstOrDefault(q => q.WarehouseBinId == line.WarehouseBinId && q.StockItemId == line.StockItemId);
            if (quant is not null)
            {
                quant.SetReserved(Math.Max(0m, Math.Round(quant.QuantityReserved - line.QuantityToPick, 4, MidpointRounding.AwayFromZero)));
                quants.Update(quant);
            }

            line.Cancel();
            pickLines.Update(line);
        }

        return pending.Count;
    }
}
