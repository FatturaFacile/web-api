// <copyright file="PickRouteOptimizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Orders the stops of a pick list as an S-shaped walk (the legacy "PickRouteOptimizer"): zone by zone, up one aisle and down the next.
/// Bins with an explicit pick sequence come first in that order, for warehouses that mapped their route by hand. The warehouse stores no
/// distances, so this reduces walking without proving a shortest path.
/// </summary>
public static class PickRouteOptimizer
{
    /// <summary>
    /// Puts the stops in walking order.
    /// </summary>
    /// <param name="stops">The stops.</param>
    /// <param name="locations">The location of every bin of the stops.</param>
    /// <param name="bins">The bins of the stops.</param>
    /// <returns>The stops in walking order.</returns>
    public static IReadOnlyList<PickStop> Sequence(IReadOnlyList<PickStop> stops, IReadOnlyDictionary<Guid, BinLocation> locations, IReadOnlyDictionary<Guid, WarehouseBin> bins)
    {
        ArgumentNullException.ThrowIfNull(stops);
        ArgumentNullException.ThrowIfNull(locations);
        ArgumentNullException.ThrowIfNull(bins);
        var aisleKeys = stops
            .Select(s => AisleKey(locations, s.WarehouseBinId))
            .Distinct(StringComparer.Ordinal)
            .Order(NaturalOrderComparer.Instance)
            .Select((key, index) => (key, index))
            .ToDictionary(x => x.key, x => x.index, StringComparer.Ordinal);

        var comparer = Comparer<PickStop>.Create((left, right) => Compare(left, right, locations, bins, aisleKeys));
        return [.. stops.Order(comparer)];
    }

    private static string AisleKey(IReadOnlyDictionary<Guid, BinLocation> locations, Guid binId) =>
        locations.TryGetValue(binId, out var place) ? place.ZoneCode + "\0" + place.AisleCode : "\0";

    private static int Compare(PickStop left, PickStop right, IReadOnlyDictionary<Guid, BinLocation> locations, IReadOnlyDictionary<Guid, WarehouseBin> bins, Dictionary<string, int> aisles)
    {
        var leftBin = bins.GetValueOrDefault(left.WarehouseBinId);
        var rightBin = bins.GetValueOrDefault(right.WarehouseBinId);
        var leftManual = leftBin?.PickSequence;
        var rightManual = rightBin?.PickSequence;
        var leftCode = leftBin?.Code ?? string.Empty;
        var rightCode = rightBin?.Code ?? string.Empty;
        if (leftManual is not null || rightManual is not null)
        {
            var byManual = (leftManual ?? int.MaxValue).CompareTo(rightManual ?? int.MaxValue);
            return byManual != 0 ? byManual : NaturalOrderComparer.Instance.Compare(leftCode, rightCode);
        }

        var leftAisle = aisles[AisleKey(locations, left.WarehouseBinId)];
        var rightAisle = aisles[AisleKey(locations, right.WarehouseBinId)];
        if (leftAisle != rightAisle)
        {
            return leftAisle.CompareTo(rightAisle);
        }

        var leftRack = locations.TryGetValue(left.WarehouseBinId, out var leftPlace) ? leftPlace.RackCode : string.Empty;
        var rightRack = locations.TryGetValue(right.WarehouseBinId, out var rightPlace) ? rightPlace.RackCode : string.Empty;
        var walk = NaturalOrderComparer.Instance.Compare(leftRack, rightRack);
        if (walk == 0)
        {
            walk = NaturalOrderComparer.Instance.Compare(leftCode, rightCode);
        }

        return leftAisle % 2 == 0 ? walk : -walk;
    }
}
