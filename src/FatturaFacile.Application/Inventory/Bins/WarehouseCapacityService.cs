// <copyright file="WarehouseCapacityService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Bins;

/// <summary>
/// Describes bins with their occupancy and checks whether stock fits in them (the legacy "WarehouseCapacityService").
/// </summary>
/// <param name="quants">The stock quants.</param>
/// <param name="items">The stock items.</param>
/// <param name="locator">The bin locator.</param>
public sealed class WarehouseCapacityService(IRepository<StockQuant> quants, IRepository<StockItem> items, BinLocator locator)
{
    /// <summary>
    /// Tells whether a quantity of an item still fits in a bin, given what the bin already holds.
    /// </summary>
    /// <param name="bin">The bin.</param>
    /// <param name="item">The stock item.</param>
    /// <param name="quantity">The quantity to add.</param>
    /// <param name="occupancy">The occupancy of the bin.</param>
    /// <returns><see langword="true"/> when the quantity, the weight and the volume stay within the limits of the bin.</returns>
    public static bool Fits(WarehouseBin bin, StockItem item, decimal quantity, BinOccupancyDto occupancy)
    {
        ArgumentNullException.ThrowIfNull(bin);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(occupancy);
        return Within(bin.MaxQuantity, 1m, quantity, occupancy.Quantity)
            && Within(bin.MaxWeightKg, item.WeightKg, quantity, occupancy.WeightKg)
            && Within(bin.MaxVolumeCbm, item.VolumeM3, quantity, occupancy.VolumeM3);
    }

    /// <summary>
    /// Describes bins.
    /// </summary>
    /// <param name="bins">The bins.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One description per bin, in the order given.</returns>
    public Task<IReadOnlyList<BinDescriptionDto>> DescribeAsync(IReadOnlyList<WarehouseBin> bins, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bins);
        return DescribeCoreAsync(bins, cancellationToken);
    }

    private static bool Within(decimal? limit, decimal? unitSize, decimal quantity, string occupied) =>
        limit is not { } max || unitSize is not { } size || Parse(occupied) + (quantity * size) <= max;

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    private static string Format(decimal value, int decimals) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero).ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private async Task<IReadOnlyList<BinDescriptionDto>> DescribeCoreAsync(IReadOnlyList<WarehouseBin> bins, CancellationToken cancellationToken)
    {
        var binIds = bins.Select(b => b.Id).ToArray();
        var located = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        var occupancy = await OccupancyAsync(binIds, cancellationToken).ConfigureAwait(false);
        var result = new List<BinDescriptionDto>(bins.Count);
        foreach (var bin in bins)
        {
            _ = located.TryGetValue(bin.Id, out var location);
            result.Add(new BinDescriptionDto(
                bin.Id,
                location?.WarehouseId,
                location?.ZoneId,
                location?.ZoneCode,
                location?.ZoneType,
                location?.AisleCode,
                location?.RackCode,
                bin.Code,
                bin.Barcode,
                bin.BinType,
                bin.PickSequence,
                bin.IsLocked,
                bin.MaxQuantity is { } quantity ? Format(quantity, 4) : null,
                bin.MaxWeightKg is { } weight ? Format(weight, 2) : null,
                bin.MaxVolumeCbm is { } volume ? Format(volume, 4) : null,
                occupancy[bin.Id]));
        }

        return result;
    }

    private async Task<IReadOnlyDictionary<Guid, BinOccupancyDto>> OccupancyAsync(Guid[] binIds, CancellationToken cancellationToken)
    {
        var stocked = (await quants.ListAsync(q => binIds.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false)).Where(q => q.QuantityOnHand > 0m).ToList();
        var itemIds = stocked.Select(q => q.StockItemId).Distinct().ToArray();
        var itemRows = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var result = new Dictionary<Guid, BinOccupancyDto>();
        foreach (var binId in binIds)
        {
            var rows = stocked.Where(q => q.WarehouseBinId == binId).ToList();
            var quantity = rows.Sum(q => q.QuantityOnHand);
            var weight = rows.Sum(q => q.QuantityOnHand * (itemRows.GetValueOrDefault(q.StockItemId)?.WeightKg ?? 0m));
            var volume = rows.Sum(q => q.QuantityOnHand * (itemRows.GetValueOrDefault(q.StockItemId)?.VolumeM3 ?? 0m));
            result[binId] = new BinOccupancyDto(Format(quantity, 4), Format(weight, 3), Format(volume, 5), rows.Select(q => q.StockItemId).Distinct().Count());
        }

        return result;
    }
}
