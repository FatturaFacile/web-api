// <copyright file="StockItemPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Items;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the stock item commands from request bodies.
/// </summary>
public static class StockItemPayload
{
    /// <summary>
    /// Reads the body of the creation of an item.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateStockItemCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateStockItemCommand
        {
            CategoryId = reader.ReadGuid(body, "category_id"),
            Sku = reader.ReadString(body, "sku"),
            Name = reader.ReadString(body, "name"),
            Uom = reader.ReadString(body, "uom"),
            Description = reader.ReadString(body, "description"),
            BarcodeEan13 = reader.ReadString(body, "barcode_ean13"),
            BarcodeCustom = reader.ReadString(body, "barcode_custom"),
            TrackingType = reader.ReadString(body, "tracking_type"),
            StandardCost = reader.ReadDecimal(body, "standard_cost"),
            MovingAverageCost = reader.ReadDecimal(body, "moving_average_cost"),
            ProductId = reader.ReadGuid(body, "product_id"),
            PickingStrategy = reader.ReadString(body, "picking_strategy"),
            ShelfLifeDays = reader.ReadInt(body, "shelf_life_days"),
            MinRemainingShelfLifeDays = reader.ReadInt(body, "min_remaining_shelf_life_days"),
            ShelfLifeTrackingMode = reader.ReadString(body, "shelf_life_tracking_mode"),
            DefaultMinResidualPercent = reader.ReadDecimal(body, "default_min_residual_percent"),
            AlertLeadDays = reader.ReadInt(body, "alert_lead_days"),
            ExpiryBasis = reader.ReadString(body, "expiry_basis"),
            NetWeightKg = reader.ReadDecimal(body, "net_weight_kg"),
            VolumeM3 = reader.ReadDecimal(body, "volume_m3"),
            UnitsPerCarton = reader.ReadInt(body, "units_per_carton"),
            CartonsPerPallet = reader.ReadInt(body, "cartons_per_pallet"),
            CartonTareKg = reader.ReadDecimal(body, "carton_tare_kg"),
            PalletTareKg = reader.ReadDecimal(body, "pallet_tare_kg"),
            WeightKg = reader.ReadDecimal(body, "weight_kg"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
    }

    /// <summary>
    /// Reads the body of the change of an item.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The item.</param>
    /// <returns>The command.</returns>
    public static UpdateStockItemCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateStockItemCommand(id)
        {
            CategoryId = reader.ReadGuid(body, "category_id"),
            Sku = reader.ReadString(body, "sku"),
            Name = reader.ReadString(body, "name"),
            Uom = reader.ReadString(body, "uom"),
            Description = reader.ReadString(body, "description"),
            BarcodeEan13 = reader.ReadString(body, "barcode_ean13"),
            BarcodeCustom = reader.ReadString(body, "barcode_custom"),
            TrackingType = reader.ReadString(body, "tracking_type"),
            StandardCost = reader.ReadDecimal(body, "standard_cost"),
            MovingAverageCost = reader.ReadDecimal(body, "moving_average_cost"),
            ProductId = reader.ReadGuid(body, "product_id"),
            PickingStrategy = reader.ReadString(body, "picking_strategy"),
            ShelfLifeDays = reader.ReadInt(body, "shelf_life_days"),
            MinRemainingShelfLifeDays = reader.ReadInt(body, "min_remaining_shelf_life_days"),
            ShelfLifeTrackingMode = reader.ReadString(body, "shelf_life_tracking_mode"),
            DefaultMinResidualPercent = reader.ReadDecimal(body, "default_min_residual_percent"),
            AlertLeadDays = reader.ReadInt(body, "alert_lead_days"),
            ExpiryBasis = reader.ReadString(body, "expiry_basis"),
            NetWeightKg = reader.ReadDecimal(body, "net_weight_kg"),
            VolumeM3 = reader.ReadDecimal(body, "volume_m3"),
            UnitsPerCarton = reader.ReadInt(body, "units_per_carton"),
            CartonsPerPallet = reader.ReadInt(body, "cartons_per_pallet"),
            CartonTareKg = reader.ReadDecimal(body, "carton_tare_kg"),
            PalletTareKg = reader.ReadDecimal(body, "pallet_tare_kg"),
            WeightKg = reader.ReadDecimal(body, "weight_kg"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
    }
}
