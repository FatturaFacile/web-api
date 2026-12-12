// <copyright file="ExpiredLotQuarantineSweeper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Moves the stock of the lots past their governing date out of the pickable stock (the legacy "ExpiredLotQuarantineService"): every
/// unpicked hold on the lot is released (reservations and pending pick stops), the stock goes to the scrap area of its warehouse and the
/// lot is marked as expired and quarantined. Running it again finds nothing left to do.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="items">The items.</param>
/// <param name="quants">The stock records.</param>
/// <param name="holds">The release of the holds.</param>
/// <param name="mover">The move of the stock.</param>
/// <param name="clock">The clock.</param>
public sealed class ExpiredLotQuarantineSweeper(
    IRepository<StockLot> lots,
    IRepository<StockItem> items,
    IRepository<StockQuant> quants,
    ExpiredLotHolds holds,
    ExpiredLotStockMover mover,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Sweeps the lots of the active tenant that are past their governing date on a day.
    /// </summary>
    /// <param name="asOf">The day to treat as today.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the sweep did.</returns>
    public Task<QuarantineSweepDto> SweepAsync(DateOnly asOf, CancellationToken cancellationToken) => SweepCoreAsync(asOf, cancellationToken);

    private static bool IsOpen(StockLot lot) =>
        !string.Equals(lot.ComplianceStatus, StockLot.ComplianceBlocked, StringComparison.Ordinal) && !string.Equals(lot.ComplianceStatus, StockLot.ComplianceRecalled, StringComparison.Ordinal);

    private async Task<QuarantineSweepDto> SweepCoreAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var candidates = await lots.ListAsync(l => (l.ExpirationDate != null && l.ExpirationDate < asOf) || (l.BestBeforeDate != null && l.BestBeforeDate < asOf), cancellationToken).ConfigureAwait(false);
        var itemIds = candidates.Select(l => l.StockItemId).Distinct().ToArray();
        var itemMap = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var swept = 0;
        var moved = 0m;
        var reservations = 0;
        var pickLines = 0;
        foreach (var lot in candidates.Where(IsOpen).OrderBy(l => l.Id))
        {
            if (!itemMap.TryGetValue(lot.StockItemId, out var item) || ShelfLifeCalculator.GoverningDate(lot.ExpirationDate, lot.BestBeforeDate, item.ExpiryBasis) is not { } governing || governing >= asOf)
            {
                continue;
            }

            if (await QuarantineAsync(lot, item, cancellationToken).ConfigureAwait(false) is not { } done)
            {
                continue;
            }

            swept++;
            moved += done.Moved;
            reservations += done.Reservations;
            pickLines += done.PickLines;
        }

        return new QuarantineSweepDto(swept, Math.Round(moved, 4, MidpointRounding.AwayFromZero), reservations, pickLines);
    }

    private async Task<(decimal Moved, int Reservations, int PickLines)?> QuarantineAsync(StockLot lot, StockItem item, CancellationToken cancellationToken)
    {
        var lotId = lot.Id;
        var stock = await quants.ListAsync(q => q.LotId == lotId, cancellationToken).ConfigureAwait(false);
        var movable = await mover.MovableAsync(stock, cancellationToken).ConfigureAwait(false);
        var done = string.Equals(lot.ComplianceStatus, StockLot.ComplianceExpired, StringComparison.Ordinal) && lot.QuarantinedAt is not null;
        if (movable.Count == 0 && done)
        {
            return null;
        }

        // Stock under a count or in a closed period cannot move today: the lot waits for a later run.
        if (await mover.IsBlockedAsync(movable, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var (reservations, pickLines) = await holds.ReleaseAsync(lot, stock, cancellationToken).ConfigureAwait(false);
        var (moved, destination) = await mover.MoveAsync(lot, item, movable, cancellationToken).ConfigureAwait(false);
        lot.Expire(destination, ExpiredLotStockMover.Reason, clock.UtcNow);
        lots.Update(lot);
        return (moved, reservations, pickLines);
    }
}
