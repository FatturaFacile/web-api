// <copyright file="StockAllocationPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Availability;

/// <summary>
/// Plans which stock can be allocated (the availability part of the legacy "StockAllocationPlanner"): the quants of an item in
/// a warehouse that are not blocked (locked bin, quarantine, transit or expired-scrap zone, quarantined or unreleased lot, lot
/// too close to its expiry) and that still have quantity not reserved, in the order of the picking strategy.
/// </summary>
/// <param name="quants">The stock quants.</param>
/// <param name="lots">The lots.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="clock">The clock.</param>
public sealed class StockAllocationPlanner(IRepository<StockQuant> quants, IRepository<StockLot> lots, IRepository<WarehouseBin> bins, BinLocator locator, IDateTimeProvider clock)
{
    /// <summary>
    /// The first-in first-out strategy.
    /// </summary>
    public const string Fifo = "fifo";

    /// <summary>
    /// The last-in first-out strategy.
    /// </summary>
    public const string Lifo = "lifo";

    /// <summary>
    /// The first-expired first-out strategy.
    /// </summary>
    public const string Fefo = "fefo";

    /// <summary>
    /// The expiry basis that uses the best-before date.
    /// </summary>
    public const string BestBeforeBasis = "best_before_date";

    private const string QuarantineBinType = "quarantine";

    private static readonly string[] BlockedWarehouseTypes = ["quarantine", "transit"];
    private static readonly string[] Strategies = [Fifo, Lifo, Fefo];

    /// <summary>
    /// Gets the picking strategy that applies to an item in a warehouse: the shelf-life tracking mode of the item, else its own
    /// strategy, else the one of the warehouse, else first-in first-out.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <returns>The strategy.</returns>
    public static string StrategyFor(StockItem item, Warehouse warehouse)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(warehouse);
        var fromShelfLife = item.ShelfLifeTrackingMode switch
        {
            "fifo" => Fifo,
            "fefo" or "fefo_strict" => Fefo,
            _ => null,
        };
        return fromShelfLife ?? Known(item.PickingStrategy) ?? Known(warehouse.PickingStrategy) ?? Fifo;
    }

    /// <summary>
    /// Lists the quants of an item that can be allocated in a warehouse.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quants, in picking order.</returns>
    public Task<IReadOnlyList<AvailableQuantDto>> AvailabilityAsync(StockItem item, Warehouse warehouse, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(warehouse);
        return AvailabilityCoreAsync(item, warehouse, cancellationToken);
    }

    private static string? Known(string? strategy) =>
        strategy is not null && Strategies.Contains(strategy, StringComparer.Ordinal) ? strategy : null;

    private static bool LotUsable(StockLot lot, DateOnly floor, bool byBestBefore)
    {
        var released = lot.ComplianceStatus is null || string.Equals(lot.ComplianceStatus, StockLot.ComplianceReleased, StringComparison.Ordinal);
        if (lot.IsQuarantined || !released)
        {
            return false;
        }

        var expiry = byBestBefore ? lot.BestBeforeDate ?? lot.ExpirationDate : lot.ExpirationDate;
        return expiry is null || expiry >= floor;
    }

    private static DateTime Received(Candidate candidate) =>
        (candidate.Lot?.ReceivedAt ?? candidate.Lot?.CreatedAt ?? candidate.Quant.CreatedAt ?? DateTime.MinValue).Date;

    private static IEnumerable<Candidate> Order(List<Candidate> eligible, string strategy)
    {
        return strategy switch
        {
            Lifo => eligible.OrderByDescending(Received).ThenByDescending(c => c.Quant.Id),
            Fefo => eligible.OrderBy(c => c.Lot?.ExpirationDate is null).ThenBy(c => c.Lot?.ExpirationDate ?? DateOnly.MinValue).ThenBy(Received).ThenBy(c => c.Quant.Id),
            _ => eligible.OrderBy(Received).ThenBy(c => c.Quant.Id),
        };
    }

    private async Task<IReadOnlyList<AvailableQuantDto>> AvailabilityCoreAsync(StockItem item, Warehouse warehouse, CancellationToken cancellationToken)
    {
        if (BlockedWarehouseTypes.Contains(warehouse.WarehouseType, StringComparer.Ordinal))
        {
            return [];
        }

        var floor = DateOnly.FromDateTime(clock.UtcNow).AddDays(item.MinRemainingShelfLifeDays);
        var itemId = item.Id;
        var candidates = (await quants.ListAsync(q => q.StockItemId == itemId, cancellationToken).ConfigureAwait(false))
            .Where(q => q.QuantityOnHand > q.QuantityReserved)
            .ToList();
        if (candidates.Count == 0)
        {
            return [];
        }

        var binIds = candidates.Select(q => q.WarehouseBinId).Distinct().ToArray();
        var located = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        // A locked bin and a quarantine bin hold goods that must not leave, whatever the type of their zone
        var blockedBins = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false))
            .Where(b => b.IsLocked || string.Equals(b.BinType, QuarantineBinType, StringComparison.Ordinal))
            .Select(b => b.Id)
            .ToHashSet();
        var lotIds = candidates.Where(q => q.LotId is not null).Select(q => q.LotId!.Value).Distinct().ToArray();
        var lotRows = (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var byBestBefore = string.Equals(item.ExpiryBasis, BestBeforeBasis, StringComparison.Ordinal);

        var eligible = new List<Candidate>();
        foreach (var quant in candidates)
        {
            var usableBin = located.TryGetValue(quant.WarehouseBinId, out var location)
                && location.WarehouseId == warehouse.Id
                && !WarehouseZone.BlockedTypes.Contains(location.ZoneType, StringComparer.Ordinal)
                && !blockedBins.Contains(quant.WarehouseBinId);
            if (!usableBin)
            {
                continue;
            }

            StockLot? lot = null;
            if (quant.LotId is { } lotId && (!lotRows.TryGetValue(lotId, out lot) || !LotUsable(lot, floor, byBestBefore)))
            {
                continue;
            }

            eligible.Add(new Candidate(quant, lot));
        }

        var ordered = Order(eligible, StrategyFor(item, warehouse));
        return
        [
            .. ordered.Select(c => new AvailableQuantDto(
                c.Quant.Id,
                c.Quant.WarehouseBinId,
                c.Quant.LotId,
                c.Lot?.LotNumber,
                c.Lot?.ExpirationDate,
                c.Quant.QuantityAvailable.ToString("0.0000", CultureInfo.InvariantCulture))),
        ];
    }

    private sealed record Candidate(StockQuant Quant, StockLot? Lot);
}
