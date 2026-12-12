// <copyright file="MapBinDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// A bin on the map of a warehouse, with what it holds.
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="Code">The code.</param>
/// <param name="FullPathCode">The code with the zone, the aisle and the rack in front.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="BinType">The bin type.</param>
/// <param name="StorageType">The storage type.</param>
/// <param name="CoordX">The X coordinate.</param>
/// <param name="CoordY">The Y coordinate.</param>
/// <param name="CoordZ">The Z coordinate.</param>
/// <param name="AbcVelocityClass">The ABC velocity class.</param>
/// <param name="MaxWeightKg">The weight limit in kilograms.</param>
/// <param name="MaxVolumeCbm">The volume limit in cubic metres.</param>
/// <param name="MaxHandlingUnits">The limit of handling units.</param>
/// <param name="IsHazmatAllowed">Whether dangerous goods are allowed.</param>
/// <param name="MinTempC">The lowest temperature in degrees Celsius.</param>
/// <param name="MaxTempC">The highest temperature in degrees Celsius.</param>
/// <param name="IsLocked">Whether the bin is blocked.</param>
/// <param name="BlockReason">Why the bin is blocked.</param>
/// <param name="OccupancyPct">The fill level in percent, null when stock is there but no limit is set.</param>
/// <param name="WeightKg">The weight held, in kilograms.</param>
/// <param name="VolumeM3">The volume held, in cubic metres.</param>
/// <param name="SkuCount">The number of distinct stock items held.</param>
/// <param name="LoadUnits">The number of load units held.</param>
/// <param name="Bucket">The bucket the bin falls in for the chosen metric.</param>
public sealed record MapBinDto(
    Guid Id,
    string Code,
    string FullPathCode,
    string Barcode,
    string BinType,
    string StorageType,
    decimal? CoordX,
    decimal? CoordY,
    decimal? CoordZ,
    string? AbcVelocityClass,
    decimal? MaxWeightKg,
    decimal? MaxVolumeCbm,
    int? MaxHandlingUnits,
    bool IsHazmatAllowed,
    decimal? MinTempC,
    decimal? MaxTempC,
    bool IsLocked,
    string? BlockReason,
    double? OccupancyPct,
    decimal WeightKg,
    decimal VolumeM3,
    int SkuCount,
    int LoadUnits,
    string Bucket);
