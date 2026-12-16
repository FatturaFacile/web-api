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
    /// <summary>The error code "wms_picking_wave_not_found".</summary>
    public const string PickingWaveNotFoundCode = "wms_picking_wave_not_found";

    /// <summary>The error code "wms_picking_wave_invalid_transition".</summary>
    public const string PickingWaveInvalidTransitionCode = "wms_picking_wave_invalid_transition";

    /// <summary>The error code "wms_picking_wave_without_tasks".</summary>
    public const string PickingWaveWithoutTasksCode = "wms_picking_wave_without_tasks";

    /// <summary>The error code "wms_picking_wave_cart_required".</summary>
    public const string PickingWaveCartRequiredCode = "wms_picking_wave_cart_required";

    /// <summary>The error code "wms_picking_wave_cart_not_applicable".</summary>
    public const string PickingWaveCartNotApplicableCode = "wms_picking_wave_cart_not_applicable";

    /// <summary>The error code "wms_picking_wave_cart_not_available".</summary>
    public const string PickingWaveCartNotAvailableCode = "wms_picking_wave_cart_not_available";

    /// <summary>The error code "wms_picking_wave_cart_too_small".</summary>
    public const string PickingWaveCartTooSmallCode = "wms_picking_wave_cart_too_small";

    /// <summary>The error code "wms_picking_wave_no_eligible_orders".</summary>
    public const string PickingWaveNoEligibleOrdersCode = "wms_picking_wave_no_eligible_orders";

    /// <summary>The error code "wms_picking_wave_orders_taken".</summary>
    public const string PickingWaveOrdersInActiveWaveCode = "wms_picking_wave_orders_taken";

    /// <summary>The error code "wms_picking_wave_staging_bin".</summary>
    public const string PickingWaveStagingBinInvalidCode = "wms_picking_wave_staging_bin";

    /// <summary>The error code "wms_picking_wave_bin_unknown".</summary>
    public const string PickingWaveBinUnknownCode = "wms_picking_wave_bin_unknown";

    /// <summary>The error code "wms_picking_wave_work_started".</summary>
    public const string PickingWaveWorkStartedCode = "wms_picking_wave_work_started";

    /// <summary>The error code "wms_picking_wave_not_a_member".</summary>
    public const string PickingWaveNotAMemberCode = "wms_picking_wave_not_a_member";

    /// <summary>The error code "wms_scan_sync_log_not_found".</summary>
    public const string ScanSyncLogNotFoundCode = "wms_scan_sync_log_not_found";

    /// <summary>The error code "wms_scan_sync_not_a_conflict".</summary>
    public const string ScanSyncNotAConflictCode = "wms_scan_sync_not_a_conflict";

    /// <summary>The code of a pick task that does not exist.</summary>
    public const string PickingTaskNotFoundCode = "wms_picking_task_not_found";

    /// <summary>The code of a pick line that does not exist.</summary>
    public const string PickingTaskLineNotFoundCode = "wms_picking_task_line_not_found";

    /// <summary>The code of a pick line that is already closed.</summary>
    public const string PickingLineClosedCode = "wms_picking_line_closed";

    /// <summary>The code of a wave that cannot be picked now.</summary>
    public const string PickingWaveNotPickableCode = "wms_picking_wave_not_pickable";

    /// <summary>The code of a pick task that is already closed.</summary>
    public const string PickingTaskClosedCode = "wms_picking_task_closed";

    /// <summary>The code of a pick task taken by another operator.</summary>
    public const string PickingTaskAssignedToOtherCode = "wms_picking_task_assigned_to_other";

    /// <summary>The code of a picked quantity above the requested one.</summary>
    public const string PickingOverPickedCode = "wms_picking_over_picked";

    /// <summary>The code of a picked quantity below the requested one.</summary>
    public const string PickingUseShortCode = "wms_picking_use_short";

    /// <summary>The code of a short quantity that is not below the requested one.</summary>
    public const string PickingShortBelowRequestedCode = "wms_picking_short_below_requested";

    /// <summary>The code of a pick line that is not of the task.</summary>
    public const string PickingLineNotInTaskCode = "wms_picking_line_not_in_task";

    /// <summary>The code of a stock that left the bin of the pick line.</summary>
    public const string PickingStockNotInBinCode = "wms_picking_stock_not_in_bin";

    /// <summary>The code of a stock posting the inventory refused.</summary>
    public const string PickingStockRejectedCode = "wms_picking_stock_rejected";

    /// <summary>The code of a packing session that does not exist.</summary>
    public const string PackingSessionNotFoundCode = "wms_packing_session_not_found";

    /// <summary>The code of a packing session that is closed.</summary>
    public const string PackingSessionClosedCode = "wms_packing_session_closed";

    /// <summary>The code of a packing session that packs no order.</summary>
    public const string PackingSessionWithoutOrderCode = "wms_packing_session_without_order";

    /// <summary>The code of an order with nothing left to pack.</summary>
    public const string CartonizationNothingToPackCode = "wms_cartonization_nothing_to_pack";

    /// <summary>The code of an order with too many units to be cartonized.</summary>
    public const string CartonizationTooLargeCode = "wms_cartonization_too_large";

    /// <summary>The code of a company without usable carton types.</summary>
    public const string CartonizationNoCartonsCode = "wms_cartonization_no_cartons";

    /// <summary>The code of a parcel that does not exist.</summary>
    public const string PackingParcelNotFoundCode = "wms_packing_parcel_not_found";

    /// <summary>The code of a barcode that stands for nothing at the workbench.</summary>
    public const string PackingBarcodeUnknownCode = "wms_packing_barcode_unknown";

    /// <summary>The code of a barcode that matches no stock item.</summary>
    public const string PackingItemUnknownCode = "wms_packing_item_unknown";

    /// <summary>The code of a wave without any order waiting to be packed.</summary>
    public const string PackingWaveNothingToPackCode = "wms_packing_wave_nothing_to_pack";

    /// <summary>The code of an order that is already packed.</summary>
    public const string PackingOrderAlreadyPackedCode = "wms_packing_order_already_packed";

    /// <summary>The code of an order that was not picked yet.</summary>
    public const string PackingOrderNotPickedCode = "wms_packing_order_not_picked";

    /// <summary>The code of an order with nothing picked.</summary>
    public const string PackingNothingPickedCode = "wms_packing_nothing_picked";

    /// <summary>The code of a packaging type that is not known.</summary>
    public const string PackingPackagingUnknownCode = "wms_packing_packaging_unknown";

    /// <summary>The code of a parcel without content.</summary>
    public const string PackingParcelEmptyCode = "wms_packing_parcel_empty";

    /// <summary>The code of a parcel that is not closed yet.</summary>
    public const string PackingParcelNotClosedCode = "wms_packing_parcel_not_closed";

    /// <summary>The code of a parcel that is already closed.</summary>
    public const string PackingParcelClosedCode = "wms_packing_parcel_closed";

    /// <summary>The code of an order without parcels.</summary>
    public const string PackingNoParcelsCode = "wms_packing_no_parcels";

    /// <summary>The code of an order with items still to pack.</summary>
    public const string PackingItemsUnpackedCode = "wms_packing_items_unpacked";

    /// <summary>The code of an order line with nothing left to pack.</summary>
    public const string PackingLineNotPackableCode = "wms_packing_line_not_packable";

    /// <summary>The code of more units in parcels than were picked.</summary>
    public const string PackingOverPackedCode = "wms_packing_over_packed";

    /// <summary>The code of a weight that is missing.</summary>
    public const string PackingWeightRequiredCode = "wms_packing_weight_required";

    /// <summary>The code of a packing station with an open session.</summary>
    public const string PackingStationInUseCode = "wms_packing_station_in_use";

    /// <summary>The code of an order the stock cannot cover.</summary>
    public const string PackingStockShortCode = "wms_packing_stock_short";

    /// <summary>The code of a delivery note that cannot be issued.</summary>
    public const string PackingDeliveryNoteRejectedCode = "wms_packing_delivery_note_rejected";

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

    /// <summary>The problem code of <see cref="TaskNotFound"/>.</summary>
    public const string TaskNotFoundCode = "wms_task_not_found";

    /// <summary>The problem code of <see cref="TaskNotEditable"/>.</summary>
    public const string TaskNotEditableCode = "wms_task_not_editable";

    /// <summary>The problem code of <see cref="TaskNotDeletable"/>.</summary>
    public const string TaskNotDeletableCode = "wms_task_not_deletable";

    /// <summary>The problem code of <see cref="TaskInvalidTransition"/>.</summary>
    public const string TaskInvalidTransitionCode = "wms_task_invalid_transition";

    /// <summary>The problem code of <see cref="TaskFieldRequired"/>.</summary>
    public const string TaskFieldRequiredCode = "wms_task_field_required";

    /// <summary>The problem code of <see cref="TaskSameBin"/>.</summary>
    public const string TaskSameBinCode = "wms_task_same_bin";

    /// <summary>The problem code of <see cref="TaskNotAMember"/>.</summary>
    public const string TaskNotAMemberCode = "wms_task_not_a_member";

    /// <summary>The problem code of <see cref="TaskAssignedToOther"/>.</summary>
    public const string TaskAssignedToOtherCode = "wms_task_assigned_to_other";

    /// <summary>The problem code of <see cref="TaskWaveNotReleased"/>.</summary>
    public const string TaskWaveNotReleasedCode = "wms_task_wave_not_released";

    /// <summary>The problem code of <see cref="TaskOverPlanned"/>.</summary>
    public const string TaskOverPlannedCode = "wms_task_over_planned";

    /// <summary>The problem code of <see cref="TaskUseShort"/>.</summary>
    public const string TaskUseShortCode = "wms_task_use_short";

    /// <summary>The problem code of <see cref="TaskShortBelowPlanned"/>.</summary>
    public const string TaskShortBelowPlannedCode = "wms_task_short_below_planned";

    /// <summary>The problem code of <see cref="TaskStockRejected"/>.</summary>
    public const string TaskStockRejectedCode = "wms_task_stock_rejected";

    /// <summary>The problem code of <see cref="PutawayNeedsContent"/>.</summary>
    public const string PutawayNeedsContentCode = "wms_putaway_needs_content";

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

    /// <summary>The task does not exist.</summary>
    /// <returns>The violation.</returns>
    public static EntityNotFoundException TaskNotFound() => new(TaskNotFoundCode, "The task does not exist.", parameters: null);

    /// <summary>Only a queued task can be changed.</summary>
    /// <param name="status">The status of the task.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskNotEditable(string status) =>
        new(TaskNotEditableCode, "status", $"The task is {status}: only open or assigned tasks can be changed.", Parameters("status", status));

    /// <summary>Only an open or cancelled task can be deleted.</summary>
    /// <param name="status">The status of the task.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskNotDeletable(string status) =>
        new(TaskNotDeletableCode, "status", $"The task is {status}: only open or cancelled tasks can be deleted.", Parameters("status", status));

    /// <summary>The step does not fit the status of the task.</summary>
    /// <param name="status">The status of the task.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskInvalidTransition(string status) =>
        new(TaskInvalidTransitionCode, "status", $"The task is {status}: this step is not possible.", Parameters("status", status));

    /// <summary>A field the kind of task needs is missing.</summary>
    /// <param name="field">The field.</param>
    /// <param name="type">The kind of task.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskFieldRequired(string field, string type) =>
        new(TaskFieldRequiredCode, field, $"This field is required for a {type} task.", Parameters("type", type));

    /// <summary>Source and destination are the same bin.</summary>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskSameBin() =>
        new(TaskSameBinCode, "destination_bin_id", "The destination bin must differ from the source bin.");

    /// <summary>The operator is not a member of the company.</summary>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskNotAMember() =>
        new(TaskNotAMemberCode, "assigned_to", "The operator is not an active member of the company.");

    /// <summary>The task belongs to another operator.</summary>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskAssignedToOther() =>
        new(TaskAssignedToOtherCode, "assigned_to", "The task is assigned to another operator.");

    /// <summary>The wave of the task is still planned.</summary>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskWaveNotReleased() =>
        new(TaskWaveNotReleasedCode, "wave_id", "The wave of the task is not released yet.");

    /// <summary>More than planned was confirmed.</summary>
    /// <param name="planned">The planned quantity.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskOverPlanned(decimal planned)
    {
        var text = planned.ToString("0.0000", CultureInfo.InvariantCulture);
        return new(TaskOverPlannedCode, "quantity", $"The quantity cannot exceed the planned {text}.", Parameters("planned", text));
    }

    /// <summary>A confirmation below plan must use short.</summary>
    /// <param name="planned">The planned quantity.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskUseShort(decimal planned)
    {
        var text = planned.ToString("0.0000", CultureInfo.InvariantCulture);
        return new(TaskUseShortCode, "quantity", $"Less than the planned {text}: close the task with short.", Parameters("planned", text));
    }

    /// <summary>A short quantity must be below the plan.</summary>
    /// <param name="planned">The planned quantity.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskShortBelowPlanned(decimal planned)
    {
        var text = planned.ToString("0.0000", CultureInfo.InvariantCulture);
        return new(TaskShortBelowPlannedCode, "quantity", $"A short quantity must be below the planned {text}.", Parameters("planned", text));
    }

    /// <summary>The stock movement of the task was refused.</summary>
    /// <param name="reason">Why.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException TaskStockRejected(string reason) =>
        new(TaskStockRejectedCode, "quantity", $"The stock movement was rejected: {reason}", Parameters("reason", reason));

    /// <summary>A putaway suggestion needs content in the unit.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PutawayNeedsContent() => new(PutawayNeedsContentCode, "The load unit is empty: there is nothing to put away.");

    /// <summary>The picking wave does not exist.</summary>
    /// <returns>The violation.</returns>
    public static EntityNotFoundException PickingWaveNotFound() =>
        new(PickingWaveNotFoundCode, "The picking wave does not exist.", parameters: null);

    /// <summary>This step is not possible in the status of the picking wave.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingWaveInvalidTransition(string status) =>
        new(PickingWaveInvalidTransitionCode, "This step is not possible in the status of the picking wave.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The picking wave has no tasks.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingWaveWithoutTasks() =>
        new(PickingWaveWithoutTasksCode, "The picking wave has no tasks.");

    /// <summary>A cluster wave needs a cart of its warehouse.</summary>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingWaveCartRequired() =>
        new(PickingWaveCartRequiredCode, "cart_id", "A cluster wave needs a cart of its warehouse.");

    /// <summary>Only a cluster wave uses a cart.</summary>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingWaveCartNotApplicable() =>
        new(PickingWaveCartNotApplicableCode, "cart_id", "Only a cluster wave uses a cart.");

    /// <summary>The cart is not available.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingWaveCartNotAvailable(string code) =>
        new(PickingWaveCartNotAvailableCode, "cart_id", "The cart is not available.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>The cart has too few compartments for the orders.</summary>
    /// <param name="slots">The slots.</param>
    /// <param name="orders">The orders.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingWaveCartTooSmall(int slots, int orders) =>
        new(PickingWaveCartTooSmallCode, "cart_id", "The cart has too few compartments for the orders.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["slots"] = slots, ["orders"] = orders });

    /// <summary>No open sales order with stock matches the filters.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingWaveNoEligibleOrders() =>
        new(PickingWaveNoEligibleOrdersCode, "No open sales order with stock matches the filters.");

    /// <summary>Some orders are already in an active picking wave.</summary>
    /// <param name="waves">The waves.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingWaveOrdersInActiveWave(string waves) =>
        new(PickingWaveOrdersInActiveWaveCode, "sales_order_ids", "Some orders are already in an active picking wave.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["waves"] = waves });

    /// <summary>There is no usable staging bin in the warehouse.</summary>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingWaveStagingBinInvalid() =>
        new(PickingWaveStagingBinInvalidCode, "staging_bin_id", "There is no usable staging bin in the warehouse.");

    /// <summary>A bin of the wave has no position in the warehouse.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingWaveBinUnknown() =>
        new(PickingWaveBinUnknownCode, "A bin of the wave has no position in the warehouse.");

    /// <summary>Goods of the picking wave were already picked.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingWaveWorkStarted() =>
        new(PickingWaveWorkStartedCode, "Goods of the picking wave were already picked.");

    /// <summary>The operator is not an active member of the company.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingWaveNotAMember(string field) =>
        new(PickingWaveNotAMemberCode, field, "The operator is not an active member of the company.");

    /// <summary>The offline event does not exist.</summary>
    /// <returns>The violation.</returns>
    public static EntityNotFoundException ScanSyncLogNotFound() =>
        new(ScanSyncLogNotFoundCode, "The offline event does not exist.", parameters: null);

    /// <summary>The offline event is not an open conflict.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException ScanSyncNotAConflict() =>
        new(ScanSyncNotAConflictCode, "The offline event is not an open conflict.");

    /// <summary>The pick task does not exist.</summary>
    /// <returns>The violation.</returns>
    public static EntityNotFoundException PickingTaskNotFound() =>
        new(PickingTaskNotFoundCode, "The pick task does not exist.", parameters: null);

    /// <summary>The pick line does not exist.</summary>
    /// <returns>The violation.</returns>
    public static EntityNotFoundException PickingTaskLineNotFound() =>
        new(PickingTaskLineNotFoundCode, "The pick line does not exist.", parameters: null);

    /// <summary>The pick line is already closed.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingLineClosed() =>
        new(PickingLineClosedCode, "This pick line is already closed.");

    /// <summary>The wave cannot be picked in its status.</summary>
    /// <param name="status">The status of the wave.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingWaveNotPickable(string status) =>
        new(PickingWaveNotPickableCode, "The wave cannot be picked now.", Parameters("status", status));

    /// <summary>The pick task is already closed.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingTaskClosed() =>
        new(PickingTaskClosedCode, "The task is already closed.");

    /// <summary>The pick task is assigned to another operator.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingTaskAssignedToOther() =>
        new(PickingTaskAssignedToOtherCode, "The task is assigned to another operator.");

    /// <summary>The picked quantity is above the requested one.</summary>
    /// <param name="requested">The requested quantity.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingOverPicked(decimal requested)
    {
        var text = requested.ToString("0.0000", CultureInfo.InvariantCulture);
        return new(PickingOverPickedCode, "quantity", $"The picked quantity cannot exceed the requested {text}.", Parameters("requested", text));
    }

    /// <summary>The picked quantity is below the requested one: the stop is closed short.</summary>
    /// <param name="requested">The requested quantity.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingUseShort(decimal requested)
    {
        var text = requested.ToString("0.0000", CultureInfo.InvariantCulture);
        return new(PickingUseShortCode, "quantity", $"Less than the requested {text} was found: close the line as short with a reason.", Parameters("requested", text));
    }

    /// <summary>A short quantity must stay below the requested one.</summary>
    /// <param name="requested">The requested quantity.</param>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingShortBelowRequested(decimal requested)
    {
        var text = requested.ToString("0.0000", CultureInfo.InvariantCulture);
        return new(PickingShortBelowRequestedCode, "quantity", $"A short pick must be below the requested {text}.", Parameters("requested", text));
    }

    /// <summary>A pick line does not belong to the task.</summary>
    /// <returns>The violation.</returns>
    public static FieldRuleViolationException PickingLineNotInTask() =>
        new(PickingLineNotInTaskCode, "line_ids", "A pick line does not belong to this task.");

    /// <summary>The stock of the pick line is no longer in its bin.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingStockNotInBin() =>
        new(PickingStockNotInBinCode, "The stock of this pick line is no longer in its bin.");

    /// <summary>The inventory refused a stock posting of the pick.</summary>
    /// <param name="reason">Why it was refused.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PickingStockRejected(string reason) =>
        new(PickingStockRejectedCode, "The stock of the pick cannot be posted: " + reason, Parameters("reason", reason));

    /// <summary>The packing session does not exist.</summary>
    /// <returns>The violation.</returns>
    public static EntityNotFoundException PackingSessionNotFound() =>
        new(PackingSessionNotFoundCode, "The packing session does not exist.", parameters: null);

    /// <summary>The packing session is closed.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingSessionClosed() =>
        new(PackingSessionClosedCode, "The packing session is closed.");

    /// <summary>The packing session packs no order.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingSessionWithoutOrder() =>
        new(PackingSessionWithoutOrderCode, "The packing session has no order to pack.");

    /// <summary>There is nothing left to pack.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException CartonizationNothingToPack() =>
        new(CartonizationNothingToPackCode, "There is nothing left to pack for this order.");

    /// <summary>The order has too many units for an automatic proposal.</summary>
    /// <param name="max">The most units a proposal takes.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException CartonizationTooLarge(int max) =>
        new(CartonizationTooLargeCode, "The order has too many units to be cartonized automatically: pack it by hand or split it.", Parameters("max", max.ToString(CultureInfo.InvariantCulture)));

    /// <summary>No carton type has dimensions.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException CartonizationNoCartons() =>
        new(CartonizationNoCartonsCode, "No carton type with dimensions is available: define the carton types first.");

    /// <summary>The parcel does not exist.</summary>
    /// <returns>The violation.</returns>
    public static EntityNotFoundException PackingParcelNotFound() =>
        new(PackingParcelNotFoundCode, "The parcel does not exist.", parameters: null);

    /// <summary>The barcode stands for nothing at the workbench.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingBarcodeUnknown() =>
        new(PackingBarcodeUnknownCode, "The barcode matches no compartment, tote, wave or order.");

    /// <summary>The barcode matches no stock item.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingItemUnknown() =>
        new(PackingItemUnknownCode, "No item matches this barcode.");

    /// <summary>No order of the wave waits to be packed.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingWaveNothingToPack() =>
        new(PackingWaveNothingToPackCode, "No order of this wave is waiting to be packed.");

    /// <summary>The order is already packed.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingOrderAlreadyPacked() =>
        new(PackingOrderAlreadyPackedCode, "The order is already packed.");

    /// <summary>The order was not picked yet.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingOrderNotPicked() =>
        new(PackingOrderNotPickedCode, "The order has not been picked yet.");

    /// <summary>Nothing was picked for the order.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingNothingPicked() =>
        new(PackingNothingPickedCode, "Nothing was picked for this order.");

    /// <summary>The packaging type is not known.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingPackagingUnknown() =>
        new(PackingPackagingUnknownCode, "The packaging type is not known.");

    /// <summary>The parcel has no content.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingParcelEmpty() =>
        new(PackingParcelEmptyCode, "The parcel is empty.");

    /// <summary>The parcel is not closed yet.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingParcelNotClosed() =>
        new(PackingParcelNotClosedCode, "The parcel is not closed yet.");

    /// <summary>The parcel is already closed.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingParcelClosed() =>
        new(PackingParcelClosedCode, "The parcel is already closed.");

    /// <summary>The order has no parcel to ship.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingNoParcels() =>
        new(PackingNoParcelsCode, "The order has no parcel to ship.");

    /// <summary>Items are still to pack.</summary>
    /// <param name="items">The items and quantities left.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingItemsUnpacked(string items) =>
        new(PackingItemsUnpackedCode, "Items still to pack: " + items, Parameters("items", items));

    /// <summary>The order line has nothing left to pack.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingLineNotPackable() =>
        new(PackingLineNotPackableCode, "The order line has nothing left to pack.");

    /// <summary>More units than were picked.</summary>
    /// <param name="sku">The item.</param>
    /// <param name="available">The units left to pack.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingOverPacked(string sku, decimal available) =>
        new(
            PackingOverPackedCode,
            "Only " + available.ToString("0.####", CultureInfo.InvariantCulture) + " of " + sku + " is left to pack.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["sku"] = sku, ["available"] = available.ToString("0.####", CultureInfo.InvariantCulture) });

    /// <summary>A weight above zero is required.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingWeightRequired() =>
        new(PackingWeightRequiredCode, "A weight above zero is required.");

    /// <summary>The station has an open packing session.</summary>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingStationInUse() =>
        new(PackingStationInUseCode, "The station has an open packing session.");

    /// <summary>The stock cannot cover the order.</summary>
    /// <param name="sku">The item.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingStockShort(string sku) =>
        new(PackingStockShortCode, "The stock of " + sku + " does not cover the packed units.", Parameters("sku", sku));

    /// <summary>The delivery note cannot be issued.</summary>
    /// <param name="reason">Why.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException PackingDeliveryNoteRejected(string reason) =>
        new(PackingDeliveryNoteRejectedCode, "The delivery note cannot be issued: " + reason, Parameters("reason", reason));

    private static Dictionary<string, object?> Parameters(string name, string value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
