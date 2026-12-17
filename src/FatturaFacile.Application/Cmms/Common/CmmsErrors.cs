// <copyright file="CmmsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Cmms.Common;

/// <summary>The errors of the CMMS module.</summary>
public static class CmmsErrors
{
    /// <summary>The asset does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException AssetNotFound() => new("cmms_asset_not_found", "Asset not found.", parameters: null);

    /// <summary>The parent asset does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ParentInvalid() => new("cmms_parent_invalid", "parent_id", "The selected parent asset is invalid.");

    /// <summary>A child must be on a deeper level than its parent.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LevelInvalid() => new("cmms_asset_level_invalid", "asset_level", "An asset must be on a deeper level than its parent and above its children.");

    /// <summary>An asset cannot be moved below itself.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MoveIntoDescendant() => new("cmms_asset_move_into_descendant", "parent_id", "An asset cannot be moved below itself.");

    /// <summary>Another asset uses the code.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CodeExists() => new("cmms_asset_code_exists", "code", "Another asset already uses this code.");

    /// <summary>Another asset uses the barcode.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BarcodeExists() => new("cmms_asset_barcode_exists", "barcode", "Another asset already uses this barcode.");

    /// <summary>An asset with children cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException HasChildren() => new("cmms_asset_has_children", "asset", "The asset has components below it.");

    /// <summary>An asset with maintenance history cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException HasHistory() => new("cmms_asset_has_history", "asset", "The asset has maintenance plans, rules or work orders.");

    /// <summary>An asset kept in the books is removed by the asset register.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InRegister() => new("cmms_asset_in_register", "asset", "The asset is in the fixed asset register: dispose of it there.");

    /// <summary>A reading cannot be in the future.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReadingInFuture() => new("cmms_reading_in_future", "recorded_at", "The reading date is in the future.");

    /// <summary>A counter only grows.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReadingDecreasing() => new("cmms_reading_decreasing", "reading_value", "The reading is lower than the previous one.");

    /// <summary>A telemetry message must name its asset.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException IdentifierRequired() => new("cmms_asset_identifier_required", "asset_id", "Send the asset id, code or barcode.");

    /// <summary>Another plan uses the code.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanCodeExists() => new("cmms_plan_code_exists", "code", "Another maintenance plan already uses this code.");

    /// <summary>A plan has one open work order at a time.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanHasOpenWorkOrder() => new("cmms_plan_has_open_work_order", "plan", "The maintenance plan already has an open work order.");

    /// <summary>The product does not exist.</summary>
    /// <param name="field">The field name.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProductInvalid(string field) => new("cmms_product_invalid", field, "The selected product is invalid.");

    /// <summary>The warehouse does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WarehouseInvalid() => new("cmms_warehouse_invalid", "warehouse_id", "The selected warehouse is invalid.");

    /// <summary>The supplier does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SupplierInvalid() => new("cmms_supplier_invalid", "supplier_id", "The selected supplier is invalid.");

    /// <summary>A product is a spare part of an asset once.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SparePartDuplicate() => new("cmms_spare_part_duplicate", "product_id", "The product is already a spare part of this asset.");

    /// <summary>The spare part does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException SparePartNotFound() => new("cmms_spare_part_not_found", "Spare part not found.", parameters: null);

    /// <summary>A trigger misses its interval.</summary>
    /// <param name="trigger">The trigger.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanTriggerIncomplete(string trigger) => new("cmms_plan_trigger_incomplete", "trigger_type", $"The {trigger} trigger needs its interval.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["trigger"] = trigger });

    /// <summary>A work order moves along its lifecycle only.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkOrderInvalidTransition(string from, string to) => new("cmms_work_order_invalid_transition", "to", $"A {from} work order cannot move to {to}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>Only a draft work order is deleted.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkOrderNotDraft() => new("cmms_work_order_not_draft", "work_order", "Only a draft work order can be deleted.");

    /// <summary>A finished work order cannot change.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkOrderNotEditable(string status) => new("cmms_work_order_not_editable", "work_order", $"A {status} work order cannot be changed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Completion needs the required steps.</summary>
    /// <param name="missing">The number of open steps.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkOrderChecklistIncomplete(int missing) => new("cmms_work_order_checklist_incomplete", "to", string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{missing} required checklist steps have no result."), new Dictionary<string, object?>(StringComparer.Ordinal) { ["missing"] = missing });

    /// <summary>An asset cannot be restored before it failed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkOrderRestoredBeforeFailure() => new("cmms_work_order_restored_before_failure", "restored_at", "The restoration is before the failure.");

    /// <summary>One timer per user and work order.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TimerAlreadyRunning() => new("cmms_timer_already_running", "work_order", "Your timer is already running on this work order.");

    /// <summary>There is no timer to stop.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TimerNotRunning() => new("cmms_timer_not_running", "work_order", "No timer of yours is running on this work order.");

    /// <summary>The checklist step does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException WorkOrderTaskNotFound() => new("cmms_work_order_task_not_found", "Checklist step not found.", parameters: null);

    /// <summary>A step needs the result of its kind.</summary>
    /// <param name="field">The field name.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TaskResultRequired(string field) => new("cmms_task_result_required", field, "The result of the step is required.");

    /// <summary>The planned part does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException WorkOrderPartNotFound() => new("cmms_work_order_part_not_found", "Planned part not found.", parameters: null);

    /// <summary>There is nothing left to consume.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PartQuantityInvalid() => new("cmms_part_quantity_invalid", "quantity", "Give the quantity to consume.");

    /// <summary>The reorder request does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ReorderNotFound() => new("cmms_reorder_not_found", "Reorder request not found.", parameters: null);

    /// <summary>A product waits for one reorder at a time.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReorderAlreadyPending() => new("cmms_reorder_already_pending", "spare_part_id", "A reorder request of this product is already pending.");

    /// <summary>Only a pending request is decided.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReorderNotPending() => new("cmms_reorder_not_pending", "reorder_request", "The reorder request is not pending.");

    /// <summary>The spare part of a request does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReorderSparePartInvalid() => new("cmms_reorder_spare_part_invalid", "spare_part_id", "The selected spare part is invalid.");

    /// <summary>The asset of a report is not in the registry.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReportAssetInvalid() => new("cmms_report_asset_invalid", "asset_id", "The selected asset is invalid.");
}
