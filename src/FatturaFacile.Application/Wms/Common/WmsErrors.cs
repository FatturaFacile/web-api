// <copyright file="WmsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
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

    /// <summary>The code of a picking wave rule that does not exist.</summary>
    public const string PickingWaveRuleNotFoundCode = "wms_picking_wave_rule_not_found";

    /// <summary>The code of a picking wave rule that is not active and cannot be previewed.</summary>
    public const string PickingWaveRuleInactiveCode = "wms_picking_wave_rule_inactive";

    /// <summary>The code of a dock appointment that does not exist.</summary>
    public const string DockAppointmentNotFoundCode = "wms_dock_appointment_not_found";

    /// <summary>The code of a dock door that still has live appointments and cannot be deleted.</summary>
    public const string DockDoorInUseCode = "wms_dock_door_in_use";

    /// <summary>The code of a dock door whose direction cannot change while appointments of the other direction are live.</summary>
    public const string DockDirectionInUseCode = "wms_dock_direction_in_use";

    /// <summary>The code of a dock appointment that is no longer scheduled and cannot be changed.</summary>
    public const string DockNotEditableCode = "wms_dock_not_editable";

    /// <summary>The code of a dock appointment booked on an inactive door.</summary>
    public const string DockDoorInactiveCode = "wms_dock_door_inactive";

    /// <summary>The code of a dock appointment whose direction the door does not serve.</summary>
    public const string DockDoorDirectionCode = "wms_dock_door_direction";

    /// <summary>The code of a dock appointment whose slot does not end after it starts.</summary>
    public const string DockEndsBeforeStartCode = "wms_dock_ends_before_start";

    /// <summary>The code of a dock appointment that overlaps another one of the same door.</summary>
    public const string DockConflictCode = "wms_dock_conflict";

    /// <summary>The code of a dock appointment that cannot be deleted in its status.</summary>
    public const string DockNotDeletableCode = "wms_dock_not_deletable";

    /// <summary>The code of a dock appointment that cannot make the requested transition from its status.</summary>
    public const string DockInvalidTransitionCode = "wms_dock_invalid_transition";

    /// <summary>The code of a no-show recorded before the slot starts.</summary>
    public const string DockNoShowTooEarlyCode = "wms_dock_no_show_too_early";

    /// <summary>The code of a wave that does not exist.</summary>
    public const string WaveNotFoundCode = "wms_wave_not_found";

    /// <summary>The code of a wave rule that is not active and cannot plan a wave.</summary>
    public const string WaveRuleInactiveCode = "wms_wave_rule_inactive";

    /// <summary>The code of a wave that fewer tasks than the rule asks for could fill.</summary>
    public const string WaveNotEnoughTasksCode = "wms_wave_not_enough_tasks";

    /// <summary>The code of a wave that cannot be completed because tasks are still open.</summary>
    public const string WaveTasksOpenCode = "wms_wave_tasks_open";

    /// <summary>The code of a wave that cannot be cancelled because work has started.</summary>
    public const string WaveWorkStartedCode = "wms_wave_work_started";

    /// <summary>The code of a wave that cannot make the requested transition from its status.</summary>
    public const string WaveInvalidTransitionCode = "wms_wave_invalid_transition";

    /// <summary>The code of a slotting recommendation that does not exist.</summary>
    public const string SlottingRecommendationNotFoundCode = "wms_slotting_recommendation_not_found";

    /// <summary>The code of a slotting recommendation that was already decided.</summary>
    public const string SlottingNotPendingCode = "wms_slotting_not_pending";

    /// <summary>The code of a slotting recommendation whose item is no longer stocked in the source bin.</summary>
    public const string SlottingStockMovedCode = "wms_slotting_stock_moved";

    /// <summary>The code of a move task into a bin that is locked.</summary>
    public const string TaskBinLockedCode = "wms_task_bin_locked";

    /// <summary>The code of a task bin that does not exist or lies in another warehouse.</summary>
    public const string TaskBinOtherWarehouseCode = "wms_task_bin_other_warehouse";

    /// <summary>The code of a load unit that does not exist.</summary>
    public const string LoadUnitNotFoundCode = "wms_load_unit_not_found";

    /// <summary>The code of a load unit that cannot be deleted because it holds goods, holds units or was shipped.</summary>
    public const string LoadUnitNotEmptyCode = "wms_load_unit_not_empty";

    /// <summary>The code of a load unit placed in a bin of another warehouse.</summary>
    public const string LoadUnitBinOtherWarehouseCode = "wms_load_unit_bin_other_warehouse";

    /// <summary>Gets the error of a wave that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException WaveNotFound() => new(WaveNotFoundCode, "The wave does not exist.", parameters: null);

    /// <summary>Gets the error of a wave rule that is not active.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException WaveRuleInactive() =>
        new(WaveRuleInactiveCode, "wave_rule_id", "The wave rule is not active.");

    /// <summary>Gets the error of a wave rule that finds too few open pick tasks.</summary>
    /// <param name="found">The pick tasks that match the rule.</param>
    /// <param name="minimum">The minimum the rule asks for.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException WaveNotEnoughTasks(int found, int minimum) =>
        new(
            WaveNotEnoughTasksCode,
            "wave_rule_id",
            $"Only {found.ToString(CultureInfo.InvariantCulture)} open pick tasks match the rule, the minimum is {minimum.ToString(CultureInfo.InvariantCulture)}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["found"] = found, ["minimum"] = minimum });

    /// <summary>Gets the error of a wave that still has open tasks.</summary>
    /// <param name="count">The open tasks.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException WaveTasksOpen(int count) =>
        new(
            WaveTasksOpenCode,
            "status",
            $"{count.ToString(CultureInfo.InvariantCulture)} tasks of the wave are still open.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count });

    /// <summary>Gets the error of a wave whose work has started.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException WaveWorkStarted() =>
        new(WaveWorkStartedCode, "status", "Work on the wave has already started: it cannot be cancelled.");

    /// <summary>Gets the error of a wave that cannot make the requested transition.</summary>
    /// <param name="status">The status of the wave.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException WaveInvalidTransition(string status) =>
        new(WaveInvalidTransitionCode, "status", $"The wave is {status}: this step is not possible.", Parameters("status", status));

    /// <summary>Gets the error of a slotting recommendation that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException SlottingRecommendationNotFound() =>
        new(SlottingRecommendationNotFoundCode, "The slotting recommendation does not exist.", parameters: null);

    /// <summary>Gets the error of a slotting recommendation that was already decided.</summary>
    /// <param name="status">The status of the recommendation.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SlottingNotPending(string status) =>
        new(SlottingNotPendingCode, "status", $"The recommendation is already {status}.", Parameters("status", status));

    /// <summary>Gets the error of a recommendation whose item has left the source bin.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SlottingStockMoved() =>
        new(SlottingStockMovedCode, "status", "The item is no longer stocked in the source bin: generate the recommendations again.");

    /// <summary>Gets the error of a move into a locked bin.</summary>
    /// <param name="bin">The code of the bin.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException TaskBinLocked(string bin) =>
        new(TaskBinLockedCode, "destination_bin_id", $"The bin {bin} is locked: nothing can be moved into it.", Parameters("bin", bin));

    /// <summary>Gets the error of a task bin that does not exist or does not belong to the warehouse of the task.</summary>
    /// <param name="field">The field of the bin.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException TaskBinOtherWarehouse(string field) =>
        new(TaskBinOtherWarehouseCode, field, "The bin does not belong to the warehouse of the task.");

    /// <summary>Gets the error of a load unit that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException LoadUnitNotFound() => new(LoadUnitNotFoundCode, "The load unit does not exist.", parameters: null);

    /// <summary>Gets the error of a load unit that cannot be deleted.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException LoadUnitNotEmpty() =>
        new(LoadUnitNotEmptyCode, "Only an empty unit that holds no nested unit and is not yet shipped can be deleted.");

    /// <summary>Gets the error of a load unit placed in a bin of another warehouse.</summary>
    /// <param name="bin">The code of the bin.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException LoadUnitBinOtherWarehouse(string bin) =>
        new(LoadUnitBinOtherWarehouseCode, "bin_id", $"The bin {bin} is not in the warehouse of the unit.", Parameters("bin", bin));

    /// <summary>Gets the error of a picking wave rule that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException PickingWaveRuleNotFound() => new(PickingWaveRuleNotFoundCode, "The picking wave rule does not exist.", parameters: null);

    /// <summary>Gets the error of a picking wave rule that is not active.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException PickingWaveRuleInactive() => new(PickingWaveRuleInactiveCode, "The wave rule is not active.");

    /// <summary>Gets the error of a dock appointment that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException DockAppointmentNotFound() => new(DockAppointmentNotFoundCode, "The dock appointment does not exist.", parameters: null);

    /// <summary>Gets the error of a dock door that cannot be deleted because appointments are still live.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockDoorInUse() =>
        new(DockDoorInUseCode, "id", "The dock door has live appointments and cannot be deleted.");

    /// <summary>Gets the error of a dock door whose direction cannot change because live appointments need the old one.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockDirectionInUse() =>
        new(DockDirectionInUseCode, "direction", "The door has live appointments of the other direction.");

    /// <summary>Gets the error of an appointment that is no longer scheduled.</summary>
    /// <param name="status">The status of the appointment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockNotEditable(string status) =>
        new(DockNotEditableCode, "status", $"The appointment is {status} and cannot be changed.", Parameters("status", status));

    /// <summary>Gets the error of an appointment booked on an inactive door.</summary>
    /// <param name="door">The code of the door.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockDoorInactive(string door) =>
        new(DockDoorInactiveCode, "dock_door_id", $"Dock door {door} is not active.", Parameters("door", door));

    /// <summary>Gets the error of an appointment whose direction the door does not serve.</summary>
    /// <param name="door">The code of the door.</param>
    /// <param name="direction">The direction of the appointment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockDoorDirection(string door, string direction) =>
        new(
            DockDoorDirectionCode,
            "direction",
            $"Dock door {door} does not serve {direction} appointments.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["door"] = door, ["direction"] = direction });

    /// <summary>Gets the error of an appointment that overlaps another one of the same door.</summary>
    /// <param name="door">The code of the door.</param>
    /// <param name="from">The start of the other appointment.</param>
    /// <param name="to">The end of the other appointment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockConflict(string door, DateTime from, DateTime to)
    {
        var start = from.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        var end = to.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        return new(
            DockConflictCode,
            "starts_at",
            $"Dock door {door} is already booked from {start} to {end}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["door"] = door, ["from"] = start, ["to"] = end });
    }

    /// <summary>Gets the error of an appointment whose slot does not end after it starts.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockEndsBeforeStart() =>
        new(DockEndsBeforeStartCode, "ends_at", "The end of the slot must be after its start.");

    /// <summary>Gets the error of an appointment that cannot be deleted in its status.</summary>
    /// <param name="status">The status of the appointment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockNotDeletable(string status) =>
        new(DockNotDeletableCode, "status", $"An appointment that is {status} cannot be deleted.", Parameters("status", status));

    /// <summary>Gets the error of an appointment that cannot make the requested transition.</summary>
    /// <param name="status">The status of the appointment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockInvalidTransition(string status) =>
        new(DockInvalidTransitionCode, "status", $"The appointment is {status}: the operation is not allowed in this state.", Parameters("status", status));

    /// <summary>Gets the error of a no-show recorded before the slot starts.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DockNoShowTooEarly() =>
        new(DockNoShowTooEarlyCode, "status", "A no-show can only be recorded once the slot has started.");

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

    private static Dictionary<string, object?> Parameters(string name, string value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
