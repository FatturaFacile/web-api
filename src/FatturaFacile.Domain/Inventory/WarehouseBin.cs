// <copyright file="WarehouseBin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A bin, the granular storage location of a warehouse rack (table "warehouse_bins").
/// </summary>
/// <param name="warehouseRackId">The rack.</param>
/// <param name="code">The code (at most 50 characters, unique per rack).</param>
/// <param name="barcode">The barcode (at most 100 characters, unique per tenant).</param>
public sealed class WarehouseBin(Guid warehouseRackId, string code, string barcode) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of a barcode.
    /// </summary>
    public const int BarcodeMaxLength = 100;

    /// <summary>
    /// The default bin type.
    /// </summary>
    public const string StorageBinType = "storage";

    /// <summary>
    /// The default storage type.
    /// </summary>
    public const string DefaultStorageType = "pallet_rack";

    /// <summary>
    /// The bin types.
    /// </summary>
    public static readonly IReadOnlyList<string> BinTypes = ["storage", "picking", "bulk", "receiving", "staging", "shipping", "quarantine", "transit"];

    /// <summary>
    /// The storage types.
    /// </summary>
    public static readonly IReadOnlyList<string> StorageTypes = ["pallet_rack", "flow_rack", "cantilever", "floor_bulk", "bin_box", "staging_lane"];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the rack.
    /// </summary>
    public Guid WarehouseRackId { get; } = warehouseRackId;

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; } = code;

    /// <summary>
    /// Gets the barcode.
    /// </summary>
    public string Barcode { get; } = barcode;

    /// <summary>
    /// Gets the bin type.
    /// </summary>
    public string BinType { get; private set; } = StorageBinType;

    /// <summary>
    /// Gets the storage type.
    /// </summary>
    public string StorageType { get; private set; } = DefaultStorageType;

    /// <summary>
    /// Gets the maximum quantity, if limited.
    /// </summary>
    public decimal? MaxQuantity { get; private set; }

    /// <summary>
    /// Gets the maximum weight in kilograms, if limited.
    /// </summary>
    public decimal? MaxWeightKg { get; private set; }

    /// <summary>
    /// Gets the maximum volume in cubic metres, if limited.
    /// </summary>
    public decimal? MaxVolumeCbm { get; private set; }

    /// <summary>
    /// Gets the maximum number of handling units, if limited.
    /// </summary>
    public int? MaxHandlingUnits { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the bin is blocked.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets the reason the bin is blocked, if given.
    /// </summary>
    public string? BlockReason { get; private set; }

    /// <summary>
    /// Gets the position of the bin in the pick route, if set.
    /// </summary>
    public int? PickSequence { get; private set; }

    /// <summary>
    /// Gets the x coordinate, if set.
    /// </summary>
    public decimal? CoordX { get; private set; }

    /// <summary>
    /// Gets the y coordinate, if set.
    /// </summary>
    public decimal? CoordY { get; private set; }

    /// <summary>
    /// Gets the z coordinate, if set.
    /// </summary>
    public decimal? CoordZ { get; private set; }

    /// <summary>
    /// Gets the length in centimetres, if set.
    /// </summary>
    public decimal? LengthCm { get; private set; }

    /// <summary>
    /// Gets the width in centimetres, if set.
    /// </summary>
    public decimal? WidthCm { get; private set; }

    /// <summary>
    /// Gets the height in centimetres, if set.
    /// </summary>
    public decimal? HeightCm { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the bin may hold several SKUs.
    /// </summary>
    public bool AllowMixedSkus { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the bin may hold several lots.
    /// </summary>
    public bool AllowMixedLots { get; private set; } = true;

    /// <summary>
    /// Gets the lowest storage temperature in degrees Celsius, if set.
    /// </summary>
    public decimal? MinTempC { get; private set; }

    /// <summary>
    /// Gets the highest storage temperature in degrees Celsius, if set.
    /// </summary>
    public decimal? MaxTempC { get; private set; }

    /// <summary>
    /// Gets a value indicating whether hazardous goods may be stored.
    /// </summary>
    public bool IsHazmatAllowed { get; private set; }

    /// <summary>
    /// Gets the velocity class of the bin ("A", "B" or "C"), if set.
    /// </summary>
    public string? AbcVelocityClass { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the bin type and the storage type.
    /// </summary>
    /// <param name="binType">The bin type.</param>
    /// <param name="storageType">The storage type.</param>
    public void SetTypes(string binType, string storageType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(binType);
        ArgumentException.ThrowIfNullOrWhiteSpace(storageType);
        BinType = binType;
        StorageType = storageType;
    }

    /// <summary>
    /// Sets the capacity limits.
    /// </summary>
    /// <param name="maxQuantity">The maximum quantity.</param>
    /// <param name="maxWeightKg">The maximum weight in kilograms.</param>
    /// <param name="maxVolumeCbm">The maximum volume in cubic metres.</param>
    /// <param name="maxHandlingUnits">The maximum number of handling units.</param>
    public void SetCapacity(decimal? maxQuantity, decimal? maxWeightKg, decimal? maxVolumeCbm, int? maxHandlingUnits)
    {
        MaxQuantity = maxQuantity;
        MaxWeightKg = maxWeightKg;
        MaxVolumeCbm = maxVolumeCbm;
        MaxHandlingUnits = maxHandlingUnits;
    }

    /// <summary>
    /// Blocks or releases the bin.
    /// </summary>
    /// <param name="isLocked">Whether the bin is blocked.</param>
    /// <param name="blockReason">The reason.</param>
    public void SetLock(bool isLocked, string? blockReason)
    {
        IsLocked = isLocked;
        BlockReason = blockReason;
    }

    /// <summary>
    /// Sets the position and the size of the bin.
    /// </summary>
    /// <param name="pickSequence">The position in the pick route.</param>
    /// <param name="coordX">The x coordinate.</param>
    /// <param name="coordY">The y coordinate.</param>
    /// <param name="coordZ">The z coordinate.</param>
    /// <param name="lengthCm">The length in centimetres.</param>
    /// <param name="widthCm">The width in centimetres.</param>
    /// <param name="heightCm">The height in centimetres.</param>
    public void SetGeometry(int? pickSequence, decimal? coordX, decimal? coordY, decimal? coordZ, decimal? lengthCm, decimal? widthCm, decimal? heightCm)
    {
        PickSequence = pickSequence;
        CoordX = coordX;
        CoordY = coordY;
        CoordZ = coordZ;
        LengthCm = lengthCm;
        WidthCm = widthCm;
        HeightCm = heightCm;
    }

    /// <summary>
    /// Sets the storage rules.
    /// </summary>
    /// <param name="allowMixedSkus">Whether several SKUs may be stored.</param>
    /// <param name="allowMixedLots">Whether several lots may be stored.</param>
    /// <param name="isHazmatAllowed">Whether hazardous goods may be stored.</param>
    /// <param name="minTempC">The lowest storage temperature.</param>
    /// <param name="maxTempC">The highest storage temperature.</param>
    /// <param name="abcVelocityClass">The velocity class.</param>
    public void SetRules(bool allowMixedSkus, bool allowMixedLots, bool isHazmatAllowed, decimal? minTempC, decimal? maxTempC, string? abcVelocityClass)
    {
        AllowMixedSkus = allowMixedSkus;
        AllowMixedLots = allowMixedLots;
        IsHazmatAllowed = isHazmatAllowed;
        MinTempC = minTempC;
        MaxTempC = maxTempC;
        AbcVelocityClass = abcVelocityClass;
    }
}
