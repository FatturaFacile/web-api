// <copyright file="ZoneCapacityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// The weight, volume and bin utilisation of one zone, from the limits the bins declare and the stock they hold.
/// </summary>
/// <param name="ZoneId">The zone.</param>
/// <param name="ZoneCode">The code of the zone.</param>
/// <param name="Bins">How many bins the zone has.</param>
/// <param name="BlockedBins">How many of them are blocked.</param>
/// <param name="OccupiedBins">How many of them hold stock.</param>
/// <param name="WeightKg">The weight held.</param>
/// <param name="MaxWeightKg">The sum of the weight limits the bins declare.</param>
/// <param name="VolumeM3">The volume held.</param>
/// <param name="MaxVolumeM3">The sum of the volume limits the bins declare.</param>
/// <param name="WeightUtilizationPct">The share of the weight limit in use, or <see langword="null"/> when no bin declares one.</param>
/// <param name="VolumeUtilizationPct">The share of the volume limit in use, or <see langword="null"/> when no bin declares one.</param>
public sealed record ZoneCapacityDto(
    Guid ZoneId,
    string ZoneCode,
    int Bins,
    int BlockedBins,
    int OccupiedBins,
    decimal WeightKg,
    decimal MaxWeightKg,
    decimal VolumeM3,
    decimal MaxVolumeM3,
    decimal? WeightUtilizationPct,
    decimal? VolumeUtilizationPct);
