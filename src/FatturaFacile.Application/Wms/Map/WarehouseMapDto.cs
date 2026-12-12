// <copyright file="WarehouseMapDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// The map of a warehouse: its zones, aisles, racks, levels and bins with a bucket per bin for one metric.
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Metric">The metric ("occupancy", "abc", "temperature" or "blocked").</param>
/// <param name="Summary">The totals.</param>
/// <param name="Buckets">The number of bins per bucket.</param>
/// <param name="Zones">The zones.</param>
public sealed record WarehouseMapDto(
    Guid WarehouseId,
    string Metric,
    WarehouseMapSummaryDto Summary,
    IReadOnlyDictionary<string, int> Buckets,
    IReadOnlyList<MapZoneDto> Zones);
