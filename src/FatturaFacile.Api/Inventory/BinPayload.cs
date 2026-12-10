// <copyright file="BinPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Inventory.Scanning;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the bin and barcode requests from request bodies.
/// </summary>
public static class BinPayload
{
    /// <summary>
    /// Reads the body of a bin update.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The bin.</param>
    /// <returns>The command.</returns>
    public static UpdateWarehouseBinCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateWarehouseBinCommand(id)
        {
            BinType = reader.ReadString(body, "bin_type"),
            MaxQuantity = reader.ReadDecimal(body, "max_quantity"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            MaxVolumeCbm = reader.ReadDecimal(body, "max_volume_cbm"),
            IsLocked = reader.ReadBoolean(body, "is_locked"),
            PickSequence = reader.ReadInt(body, "pick_sequence"),
            BlockReason = reader.ReadString(body, "block_reason"),
            CoordX = reader.ReadDecimal(body, "coord_x"),
            CoordY = reader.ReadDecimal(body, "coord_y"),
            CoordZ = reader.ReadDecimal(body, "coord_z"),
            LengthCm = reader.ReadDecimal(body, "length_cm"),
            WidthCm = reader.ReadDecimal(body, "width_cm"),
            HeightCm = reader.ReadDecimal(body, "height_cm"),
            AllowMixedSkus = reader.ReadBoolean(body, "allow_mixed_skus"),
            AllowMixedLots = reader.ReadBoolean(body, "allow_mixed_lots"),
            StorageType = reader.ReadString(body, "storage_type"),
            MinTempC = reader.ReadDecimal(body, "min_temp_c"),
            MaxTempC = reader.ReadDecimal(body, "max_temp_c"),
            IsHazmatAllowed = reader.ReadBoolean(body, "is_hazmat_allowed"),
            AbcVelocityClass = reader.ReadString(body, "abc_velocity_class"),
            MaxHandlingUnits = reader.ReadInt(body, "max_handling_units"),
        };
    }

    /// <summary>
    /// Reads the body of a barcode scan.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The query.</returns>
    public static ScanBarcodeQuery Scan(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ScanBarcodeQuery
        {
            RawPayload = reader.ReadString(body, "raw_payload"),
            Symbology = reader.ReadString(body, "symbology"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
        };
    }
}
