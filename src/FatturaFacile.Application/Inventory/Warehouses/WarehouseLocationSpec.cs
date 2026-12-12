// <copyright file="WarehouseLocationSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Where a new bin goes (zone, aisle and rack, each created when missing) and how it is set up.
/// </summary>
/// <param name="ZoneCode">The code of the zone.</param>
/// <param name="ZoneName">The name given to the zone when it is created (the code when null).</param>
/// <param name="ZoneType">The type given to the zone when it is created.</param>
/// <param name="AisleCode">The code of the aisle.</param>
/// <param name="RackCode">The code of the rack.</param>
/// <param name="BinCode">The code of the bin (unique per rack).</param>
/// <param name="Barcode">The barcode of the bin (unique per tenant).</param>
public sealed record WarehouseLocationSpec(string ZoneCode, string? ZoneName, string ZoneType, string AisleCode, string RackCode, string BinCode, string Barcode)
{
    /// <summary>
    /// Gets the bin type, or <see langword="null"/> to derive it from the zone type.
    /// </summary>
    public string? BinType { get; init; }

    /// <summary>
    /// Gets the storage type.
    /// </summary>
    public string StorageType { get; init; } = WarehouseBin.DefaultStorageType;

    /// <summary>
    /// Gets the position in the pick route.
    /// </summary>
    public int? PickSequence { get; init; }

    /// <summary>
    /// Gets the maximum quantity.
    /// </summary>
    public decimal? MaxQuantity { get; init; }

    /// <summary>
    /// Gets the maximum weight in kilograms.
    /// </summary>
    public decimal? MaxWeightKg { get; init; }

    /// <summary>
    /// Gets the maximum volume in cubic metres.
    /// </summary>
    public decimal? MaxVolumeCbm { get; init; }

    /// <summary>
    /// Gets the maximum number of handling units.
    /// </summary>
    public int? MaxHandlingUnits { get; init; }

    /// <summary>
    /// Gets the x coordinate.
    /// </summary>
    public decimal? CoordX { get; init; }

    /// <summary>
    /// Gets the y coordinate.
    /// </summary>
    public decimal? CoordY { get; init; }

    /// <summary>
    /// Gets the z coordinate.
    /// </summary>
    public decimal? CoordZ { get; init; }

    /// <summary>
    /// Gets the length in centimetres.
    /// </summary>
    public decimal? LengthCm { get; init; }

    /// <summary>
    /// Gets the width in centimetres.
    /// </summary>
    public decimal? WidthCm { get; init; }

    /// <summary>
    /// Gets the height in centimetres.
    /// </summary>
    public decimal? HeightCm { get; init; }

    /// <summary>
    /// Gets a value indicating whether the bin may hold several SKUs.
    /// </summary>
    public bool AllowMixedSkus { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the bin may hold several lots.
    /// </summary>
    public bool AllowMixedLots { get; init; } = true;

    /// <summary>
    /// Gets the lowest storage temperature.
    /// </summary>
    public decimal? MinTempC { get; init; }

    /// <summary>
    /// Gets the highest storage temperature.
    /// </summary>
    public decimal? MaxTempC { get; init; }

    /// <summary>
    /// Gets a value indicating whether hazardous goods may be stored.
    /// </summary>
    public bool IsHazmatAllowed { get; init; }

    /// <summary>
    /// Gets the velocity class ("A", "B" or "C").
    /// </summary>
    public string? AbcVelocityClass { get; init; }
}
