// <copyright file="WarehouseMapSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// The totals of the map of a warehouse.
/// </summary>
/// <param name="Bins">The number of bins.</param>
/// <param name="OccupiedBins">The number of bins that hold stock or load units.</param>
/// <param name="BlockedBins">The number of blocked bins.</param>
/// <param name="AverageOccupancyPct">The average fill level of the bins that have a limit, one decimal.</param>
public sealed record WarehouseMapSummaryDto(int Bins, int OccupiedBins, int BlockedBins, double AverageOccupancyPct);
