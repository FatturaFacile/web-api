// <copyright file="WarehouseMapBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// Builds the map of a warehouse (Laravel "WarehouseMapService"): the structure of its zones, aisles, racks and bins with what each bin
/// holds. Load units are a later WMS slice, so a bin always holds none.
/// </summary>
/// <param name="zones">The zones.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="racks">The racks.</param>
/// <param name="bins">The bins.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="items">The stock items.</param>
public sealed class WarehouseMapBuilder(
    IRepository<WarehouseZone> zones,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseBin> bins,
    IRepository<StockQuant> quants,
    IRepository<StockItem> items)
{
    private const string AmbientTemperature = "ambient";

    /// <summary>Builds the map.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="metric">The metric; "occupancy" when it is not a known one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The map.</returns>
    public Task<WarehouseMapDto> BuildAsync(Guid warehouseId, string? metric, CancellationToken cancellationToken) =>
        BuildCoreAsync(warehouseId, metric is not null && WarehouseMapMetrics.All.Contains(metric, StringComparer.Ordinal) ? metric : WarehouseMapMetrics.Occupancy, cancellationToken);

    private static Dictionary<Guid, Holding> Holdings(IReadOnlyList<StockQuant> quantRows, IReadOnlyDictionary<Guid, StockItem> itemRows)
    {
        var result = new Dictionary<Guid, Holding>();
        foreach (var group in quantRows.Where(q => q.QuantityOnHand > 0m).GroupBy(q => q.WarehouseBinId))
        {
            var weight = group.Sum(q => q.QuantityOnHand * (itemRows.GetValueOrDefault(q.StockItemId)?.WeightKg ?? 0m));
            var volume = group.Sum(q => q.QuantityOnHand * (itemRows.GetValueOrDefault(q.StockItemId)?.VolumeM3 ?? 0m));
            result[group.Key] = new Holding(weight, volume, group.Select(q => q.StockItemId).Distinct().Count());
        }

        return result;
    }

    private static MapZoneDto BuildZone(WarehouseZone zone, IEnumerable<PlacedBin> placed)
    {
        var aisleDtos = new List<MapAisleDto>();
        foreach (var aisle in placed.GroupBy(p => p.Aisle.Code, StringComparer.Ordinal))
        {
            var rackDtos = new List<MapRackDto>();
            foreach (var rack in aisle.GroupBy(p => p.Rack.Code, StringComparer.Ordinal))
            {
                var levelDtos = new List<MapLevelDto>();
                foreach (var level in rack.GroupBy(p => p.Level).OrderByDescending(g => g.Key))
                {
                    levelDtos.Add(new MapLevelDto(level.Key, level.Select(p => p.Dto).ToList()));
                }

                rackDtos.Add(new MapRackDto(rack.Key, levelDtos));
            }

            aisleDtos.Add(new MapAisleDto(aisle.Key, rackDtos));
        }

        return new MapZoneDto(zone.Id, zone.Code, zone.Name, zone.ZoneType, AmbientTemperature, aisleDtos);
    }

    private static MapBinDto Describe(WarehouseBin bin, string fullPath, Holding held, double? percent, string bucket) =>
        new(
            bin.Id,
            bin.Code,
            fullPath,
            bin.Barcode,
            bin.BinType,
            bin.StorageType,
            bin.CoordX,
            bin.CoordY,
            bin.CoordZ,
            bin.AbcVelocityClass,
            bin.MaxWeightKg,
            bin.MaxVolumeCbm,
            bin.MaxHandlingUnits,
            bin.IsHazmatAllowed,
            bin.MinTempC,
            bin.MaxTempC,
            bin.IsLocked,
            bin.BlockReason,
            percent,
            Math.Round(held.WeightKg, 3, MidpointRounding.AwayFromZero),
            Math.Round(held.VolumeM3, 5, MidpointRounding.AwayFromZero),
            held.Items,
            LoadUnits: 0,
            bucket);

    private async Task<WarehouseMapDto> BuildCoreAsync(Guid warehouseId, string metric, CancellationToken cancellationToken)
    {
        var zoneRows = await zones.ListAsync(z => z.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
        var zoneIds = zoneRows.Select(z => z.Id).ToArray();
        var aisleRows = (await aisles.ListAsync(a => zoneIds.Contains(a.WarehouseZoneId), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var aisleIds = aisleRows.Keys.ToArray();
        var rackRows = (await racks.ListAsync(r => aisleIds.Contains(r.WarehouseAisleId), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        var rackIds = rackRows.Keys.ToArray();
        var binRows = (await bins.ListAsync(b => rackIds.Contains(b.WarehouseRackId), cancellationToken).ConfigureAwait(false)).OrderBy(b => b.Code, StringComparer.Ordinal).ToList();
        var binIds = binRows.Select(b => b.Id).ToArray();
        var quantRows = binIds.Length == 0 ? [] : await quants.ListAsync(q => binIds.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false);
        var itemIds = quantRows.Select(q => q.StockItemId).Distinct().ToArray();
        var itemRows = itemIds.Length == 0
            ? []
            : (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var holdings = Holdings(quantRows, itemRows);
        var zoneById = zoneRows.ToDictionary(z => z.Id);

        var placed = new List<PlacedBin>(binRows.Count);
        var buckets = new Dictionary<string, int>(StringComparer.Ordinal);
        var percents = new List<double>();
        foreach (var bin in binRows)
        {
            var rack = rackRows[bin.WarehouseRackId];
            var aisle = aisleRows[rack.WarehouseAisleId];
            var zone = zoneById[aisle.WarehouseZoneId];
            var held = holdings.GetValueOrDefault(bin.Id, new Holding(0m, 0m, 0));
            var percent = WarehouseMapMetrics.OccupancyPercent(bin, held.WeightKg, held.VolumeM3, held.Items, loadUnits: 0);
            var bucket = WarehouseMapMetrics.Bucket(metric, bin, percent);
            buckets[bucket] = buckets.GetValueOrDefault(bucket) + 1;
            if (percent is { } value)
            {
                percents.Add(value);
            }

            var dto = Describe(bin, $"{zone.Code}-{aisle.Code}-{rack.Code}-{bin.Code}", held, percent, bucket);
            placed.Add(new PlacedBin(zone, aisle, rack, (int)(bin.CoordZ ?? 0m), dto));
        }

        var mapZones = new List<MapZoneDto>();
        foreach (var group in placed.GroupBy(p => p.Zone.Id))
        {
            mapZones.Add(BuildZone(group.First().Zone, group));
        }

        var average = percents.Count == 0 ? 0d : Math.Round(percents.Sum() / percents.Count, 1, MidpointRounding.AwayFromZero);
        var summary = new WarehouseMapSummaryDto(binRows.Count, placed.Count(p => p.Dto.SkuCount > 0), binRows.Count(b => b.IsLocked), average);
        return new WarehouseMapDto(warehouseId, metric, summary, buckets, mapZones);
    }

    private sealed record Holding(decimal WeightKg, decimal VolumeM3, int Items);

    private sealed record PlacedBin(WarehouseZone Zone, WarehouseAisle Aisle, WarehouseRack Rack, int Level, MapBinDto Dto);
}
