// <copyright file="WmsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// The errors of the WMS module: every code is the key "problems.&lt;code&gt;" of the translations.
/// </summary>
public static class WmsErrors
{
    /// <summary>The code of a dock door that does not exist.</summary>
    public const string DockDoorNotFoundCode = "wms_dock_door_not_found";

    /// <summary>The code of a carrier service that does not exist.</summary>
    public const string CarrierServiceNotFoundCode = "wms_carrier_service_not_found";

    /// <summary>The code of a carton type that does not exist.</summary>
    public const string CartonTypeNotFoundCode = "wms_carton_type_not_found";

    /// <summary>The code of a carton whose maximum weight is not above its tare.</summary>
    public const string CartonMaxBelowTareCode = "wms_carton_max_below_tare";

    /// <summary>The code of a stock item that does not exist.</summary>
    public const string StockItemNotFoundCode = "wms_stock_item_not_found";

    /// <summary>The code of a picking cart that does not exist.</summary>
    public const string PickingCartNotFoundCode = "wms_picking_cart_not_found";

    /// <summary>The code of a packing station that does not exist.</summary>
    public const string PackingStationNotFoundCode = "wms_packing_station_not_found";

    /// <summary>The code of a cart that is in use and cannot be changed or removed.</summary>
    public const string CartInUseCode = "wms_cart_in_use";

    /// <summary>The code of a cart whose "in use" status cannot be set by hand.</summary>
    public const string CartStatusManagedCode = "wms_cart_status_managed";

    /// <summary>The code of a scale reading pushed to a station that is not fed by a bridge.</summary>
    public const string ScaleNotBridgeCode = "wms_scale_not_bridge";

    /// <summary>The code of a scanner profile that does not exist.</summary>
    public const string ScannerProfileNotFoundCode = "wms_scanner_profile_not_found";

    /// <summary>The code of a scanner device that does not exist.</summary>
    public const string ScannerDeviceNotFoundCode = "wms_scanner_device_not_found";

    /// <summary>The code of a scanner profile that devices still use.</summary>
    public const string ScannerProfileInUseCode = "wms_scanner_profile_in_use";

    /// <summary>The code of a wave rule that does not exist.</summary>
    public const string WaveRuleNotFoundCode = "wms_wave_rule_not_found";

    /// <summary>The code of a slotting rule that does not exist.</summary>
    public const string SlottingRuleNotFoundCode = "wms_slotting_rule_not_found";

    /// <summary>The code of a warehouse that does not exist.</summary>
    public const string WarehouseNotFoundCode = "wms_warehouse_not_found";

    /// <summary>The code of a wave rule whose minimum number of tasks exceeds the maximum.</summary>
    public const string WaveRuleBoundsCode = "wms_wave_rule_bounds";

    /// <summary>The code of a slotting rule whose minimum velocity exceeds the maximum.</summary>
    public const string SlottingRuleBoundsCode = "wms_slotting_rule_bounds";

    /// <summary>Gets the error of a scanner profile that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ScannerProfileNotFound() => new(ScannerProfileNotFoundCode, "The scanner profile does not exist.", parameters: null);

    /// <summary>Gets the error of a scanner device that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ScannerDeviceNotFound() => new(ScannerDeviceNotFoundCode, "The scanner device does not exist.", parameters: null);

    /// <summary>Gets the error of a scanner profile that cannot be deleted because devices use it.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException ScannerProfileInUse() => new(ScannerProfileInUseCode, "The scanner profile is used by devices and cannot be deleted.");

    /// <summary>Gets the error of a stock item that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException StockItemNotFound() => new(StockItemNotFoundCode, "The stock item does not exist.", parameters: null);

    /// <summary>Gets the error of a picking cart that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException PickingCartNotFound() => new(PickingCartNotFoundCode, "The picking cart does not exist.", parameters: null);

    /// <summary>Gets the error of a packing station that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException PackingStationNotFound() => new(PackingStationNotFoundCode, "The packing station does not exist.", parameters: null);

    /// <summary>Gets the error of a cart in use that cannot be changed or removed.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException CartInUse() => new(CartInUseCode, "The cart is in use and cannot be changed or removed.");

    /// <summary>Gets the error of a cart put "in use" by hand.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException CartStatusManaged() => new(CartStatusManagedCode, "The in use status is set by the picking workflow.");

    /// <summary>Gets the error of a scale reading pushed to a station that is not fed by a serial bridge.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException ScaleNotBridge() => new(ScaleNotBridgeCode, "The station does not read its scale from a serial bridge.");

    /// <summary>Gets the error of a dock door that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException DockDoorNotFound() => new(DockDoorNotFoundCode, "The dock door does not exist.", parameters: null);

    /// <summary>Gets the error of a carrier service that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException CarrierServiceNotFound() => new(CarrierServiceNotFoundCode, "The carrier service does not exist.", parameters: null);

    /// <summary>Gets the error of a carton type that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException CartonTypeNotFound() => new(CartonTypeNotFoundCode, "The carton type does not exist.", parameters: null);

    /// <summary>Gets the error of a carton whose maximum weight does not exceed its tare.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException CartonMaxBelowTare() =>
        new(CartonMaxBelowTareCode, "max_weight_kg", "The maximum weight must be greater than the tare weight.");

    /// <summary>Gets the error of a wave rule that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException WaveRuleNotFound() => new(WaveRuleNotFoundCode, "The wave rule does not exist.", parameters: null);

    /// <summary>Gets the error of a slotting rule that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException SlottingRuleNotFound() => new(SlottingRuleNotFoundCode, "The slotting rule does not exist.", parameters: null);

    /// <summary>Gets the error of a warehouse that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException WarehouseNotFound() => new(WarehouseNotFoundCode, "The warehouse does not exist.", parameters: null);

    /// <summary>Gets the error of a wave rule whose minimum number of tasks exceeds the maximum.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException WaveRuleBounds() =>
        new(WaveRuleBoundsCode, "min_tasks", "The minimum number of tasks cannot exceed the maximum.");

    /// <summary>Gets the error of a slotting rule whose minimum velocity exceeds the maximum.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SlottingRuleBounds() =>
        new(SlottingRuleBoundsCode, "min_velocity", "The minimum velocity cannot exceed the maximum.");
}
