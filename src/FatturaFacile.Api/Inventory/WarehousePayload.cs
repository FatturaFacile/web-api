// <copyright file="WarehousePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Warehouses;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the commands of the warehouse endpoints.
/// </summary>
public static class WarehousePayload
{
    /// <summary>
    /// Reads the command that creates a warehouse.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static CreateWarehouseCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateWarehouseCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Type = reader.ReadString(body, "type"),
            WarehouseType = reader.ReadString(body, "warehouse_type"),
            PickingStrategy = reader.ReadString(body, "picking_strategy"),
            IsVirtual = reader.ReadBoolean(body, "is_virtual"),
            OwnerContactId = reader.ReadGuid(body, "owner_contact_id"),
            Address = reader.ReadString(body, "address"),
            City = reader.ReadString(body, "city"),
            PostalCode = reader.ReadString(body, "postal_code"),
            Country = reader.ReadString(body, "country"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ManagerUserId = reader.ReadGuid(body, "manager_user_id"),
            LegalOwnerType = reader.ReadString(body, "legal_owner_type"),
        };
    }

    /// <summary>
    /// Reads the command that changes a warehouse.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The warehouse.</param>
    /// <returns>The command.</returns>
    public static UpdateWarehouseCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateWarehouseCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Type = reader.ReadString(body, "type"),
            WarehouseType = reader.ReadString(body, "warehouse_type"),
            PickingStrategy = reader.ReadString(body, "picking_strategy"),
            IsVirtual = reader.ReadBoolean(body, "is_virtual"),
            OwnerContactId = reader.ReadGuid(body, "owner_contact_id"),
            Address = reader.ReadString(body, "address"),
            City = reader.ReadString(body, "city"),
            PostalCode = reader.ReadString(body, "postal_code"),
            Country = reader.ReadString(body, "country"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ManagerUserId = reader.ReadGuid(body, "manager_user_id"),
            LegalOwnerType = reader.ReadString(body, "legal_owner_type"),
        };
    }

    /// <summary>
    /// Reads the command that adds a bin to a warehouse.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <returns>The command.</returns>
    public static AddWarehouseLocationCommand Location(JsonElement body, JsonFieldReader reader, Guid warehouseId)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new AddWarehouseLocationCommand(warehouseId)
        {
            ZoneCode = reader.ReadString(body, "zone_code"),
            ZoneName = reader.ReadString(body, "zone_name"),
            ZoneType = reader.ReadString(body, "zone_type"),
            AisleCode = reader.ReadString(body, "aisle_code"),
            RackCode = reader.ReadString(body, "rack_code"),
            BinCode = reader.ReadString(body, "bin_code"),
            ShelfCode = reader.ReadString(body, "shelf_code"),
            Barcode = reader.ReadString(body, "barcode"),
            PickSequence = reader.ReadInt(body, "pick_sequence"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            MaxVolumeCbm = reader.ReadDecimal(body, "max_volume_cbm"),
            MaxQuantity = reader.ReadDecimal(body, "max_quantity"),
            BinType = reader.ReadString(body, "bin_type"),
            CoordX = reader.ReadDecimal(body, "coord_x"),
            CoordY = reader.ReadDecimal(body, "coord_y"),
            CoordZ = reader.ReadDecimal(body, "coord_z"),
            LengthCm = reader.ReadDecimal(body, "length_cm"),
            WidthCm = reader.ReadDecimal(body, "width_cm"),
            HeightCm = reader.ReadDecimal(body, "height_cm"),
            AllowMixedSkus = reader.ReadBoolean(body, "allow_mixed_skus"),
            AllowMixedLots = reader.ReadBoolean(body, "allow_mixed_lots"),
        };
    }

    /// <summary>
    /// Reads the command that generates the layout of a zone.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <returns>The command.</returns>
    public static BulkGenerateWarehouseLocationsCommand Bulk(JsonElement body, JsonFieldReader reader, Guid warehouseId)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new BulkGenerateWarehouseLocationsCommand(warehouseId)
        {
            ZoneCode = reader.ReadString(body, "zone_code"),
            ZoneName = reader.ReadString(body, "zone_name"),
            ZoneType = reader.ReadString(body, "zone_type"),
            Aisles = reader.ReadInt(body, "aisles"),
            Racks = reader.ReadInt(body, "racks"),
            Shelves = reader.ReadInt(body, "shelves"),
            Bins = reader.ReadInt(body, "bins"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            MaxVolumeCbm = reader.ReadDecimal(body, "max_volume_cbm"),
            MaxQuantity = reader.ReadDecimal(body, "max_quantity"),
            LengthCm = reader.ReadDecimal(body, "length_cm"),
            WidthCm = reader.ReadDecimal(body, "width_cm"),
            HeightCm = reader.ReadDecimal(body, "height_cm"),
            Spacing = reader.ReadDecimal(body, "spacing"),
            StorageType = reader.ReadString(body, "storage_type"),
            MinTempC = reader.ReadDecimal(body, "min_temp_c"),
            MaxTempC = reader.ReadDecimal(body, "max_temp_c"),
            IsHazmatAllowed = reader.ReadBoolean(body, "is_hazmat_allowed"),
            AbcVelocityClass = reader.ReadString(body, "abc_velocity_class"),
            MaxHandlingUnits = reader.ReadInt(body, "max_handling_units"),
        };
    }

    /// <summary>
    /// Reads the command that changes a zone.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The zone.</param>
    /// <returns>The command.</returns>
    public static UpdateWarehouseZoneCommand Zone(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateWarehouseZoneCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            ZoneType = reader.ReadString(body, "zone_type"),
        };
    }
}
