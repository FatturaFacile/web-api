// <copyright file="BinDescriptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Bins;

/// <summary>
/// A bin with its place in the warehouse, its limits and its occupancy (the legacy "WarehouseCapacityService::describe").
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="ZoneCode">The zone code.</param>
/// <param name="ZoneType">The zone type.</param>
/// <param name="AisleCode">The aisle code.</param>
/// <param name="RackCode">The rack code.</param>
/// <param name="Code">The bin code.</param>
/// <param name="Barcode">The bin barcode.</param>
/// <param name="BinType">The bin type.</param>
/// <param name="PickSequence">The position in the pick route.</param>
/// <param name="IsLocked">Whether the bin is blocked.</param>
/// <param name="MaxQuantity">The maximum quantity, four decimals.</param>
/// <param name="MaxWeightKg">The maximum weight, two decimals.</param>
/// <param name="MaxVolumeCbm">The maximum volume, four decimals.</param>
/// <param name="Occupancy">What the bin holds.</param>
public sealed record BinDescriptionDto(
    Guid Id,
    Guid? WarehouseId,
    Guid? ZoneId,
    string? ZoneCode,
    string? ZoneType,
    string? AisleCode,
    string? RackCode,
    string Code,
    string Barcode,
    string BinType,
    int? PickSequence,
    bool IsLocked,
    string? MaxQuantity,
    string? MaxWeightKg,
    string? MaxVolumeCbm,
    BinOccupancyDto Occupancy);
