// <copyright file="ProductionOrderErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>The business errors of production orders.</summary>
public static class ProductionOrderErrors
{
    /// <summary>The order does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException OrderNotFound() => new("mfg_production_order_not_found", "Production order not found.", parameters: null);

    /// <summary>The operation does not belong to the order.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException OperationNotFound() => new("mfg_production_operation_not_found", "Production order operation not found.", parameters: null);

    /// <summary>The status of the order does not allow the action.</summary>
    /// <param name="number">The order number.</param>
    /// <param name="current">The current status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Status(string number, string current) =>
        new("mfg_order_status", "status", $"Production order {number} is {current}: the action is not allowed.", Values(("number", number), ("status", current)));

    /// <summary>The order already moved material or time.</summary>
    /// <param name="number">The order number.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException HasPostings(string number) =>
        new("mfg_order_has_postings", "status", $"Production order {number} has postings: complete and close it instead of cancelling.", Values(("number", number)));

    /// <summary>The item is bought.</summary>
    /// <param name="code">The item code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Purchased(string code) =>
        new("mfg_item_purchased", "mfg_item_id", $"Item {code} is purchased, not manufactured.", Values(("code", code)));

    /// <summary>There is no released BOM.</summary>
    /// <param name="code">The item code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoReleasedBom(string code) =>
        new("mfg_no_released_bom", "bom_id", $"Item {code} has no released BOM revision for the planned start date.", Values(("code", code)));

    /// <summary>The routing is not usable.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RoutingNotActive() =>
        new("mfg_routing_not_active", "routing_id", "The routing is not an active routing of the item.");

    /// <summary>A work center has not enough free hours.</summary>
    /// <param name="center">The work center code.</param>
    /// <param name="needed">The hours needed.</param>
    /// <param name="free">The free hours.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Overloaded(string center, decimal needed, decimal free) =>
        new(
            "mfg_work_center_overloaded",
            "planned_start_date",
            $"Work center {center} is overloaded: {needed.ToString("0.00", CultureInfo.InvariantCulture)} h needed, {free.ToString("0.00", CultureInfo.InvariantCulture)} h free.",
            Values(("center", center), ("needed", needed), ("free", free)));

    /// <summary>The item has no inventory stock item.</summary>
    /// <param name="code">The item code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ItemWithoutStock(string code) =>
        new("mfg_item_without_stock", "stock_item_id", $"Item {code} is not linked to an inventory stock item.", Values(("code", code)));

    /// <summary>No warehouse is available.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoWarehouse() => new("mfg_no_warehouse", "warehouse_id", "No warehouse is available for the stock movement.");

    /// <summary>The stock does not cover the issue.</summary>
    /// <param name="code">The item code.</param>
    /// <param name="missing">The missing quantity.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException StockShort(string code, decimal missing) =>
        new("mfg_stock_short", "quantity", $"Not enough stock of {code}: short by {missing.ToString(CultureInfo.InvariantCulture)}.", Values(("code", code), ("missing", missing)));

    /// <summary>The issue exceeds the open quantity.</summary>
    /// <param name="open">The open quantity.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OverIssue(decimal open) =>
        new("mfg_over_issue", "lines", $"The quantity exceeds the open quantity {open.ToString(CultureInfo.InvariantCulture)}; confirm the over-issue explicitly.", Values(("open", open)));

    /// <summary>The line is of another order.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ForeignLine() => new("mfg_line_foreign", "lines", "The component line does not belong to the production order.");

    /// <summary>The operation is finished.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OperationCompleted(int sequence) =>
        new("mfg_operation_completed", "operation", $"Operation {sequence.ToString(CultureInfo.InvariantCulture)} is already completed.", Values(("sequence", sequence)));

    /// <summary>A subcontracted operation cannot be confirmed by hand.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Subcontracted() =>
        new("mfg_operation_subcontracted", "operation", "A subcontracted operation is confirmed by receiving its subcontract order.");

    /// <summary>The posting key belongs to another operation.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PostingUuidReused() =>
        new("mfg_posting_uuid_reused", "operation_posting_uuid", "The posting uuid was already used for another operation.");

    /// <summary>The confirmation says nothing.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EmptyConfirmation() => new("mfg_confirmation_empty", "good_quantity", "A confirmation needs a quantity or a time.");

    /// <summary>More than the open quantity was received.</summary>
    /// <param name="open">The open quantity.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReceiptExceeds(decimal open) =>
        new("mfg_receipt_exceeds", "quantity", $"The quantity exceeds the open quantity {open.ToString(CultureInfo.InvariantCulture)} of the order.", Values(("open", open)));

    /// <summary>A lot number is needed.</summary>
    /// <param name="code">The item code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LotRequired(string code) =>
        new("mfg_lot_required", "lot_number", $"Item {code} is lot-tracked: give the lot number of the output.", Values(("code", code)));

    /// <summary>One serial number per unit is needed.</summary>
    /// <param name="code">The item code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SerialsRequired(string code) =>
        new("mfg_serials_required", "serial_numbers", $"Item {code} is serialized: give one serial number per unit received.", Values(("code", code)));

    /// <summary>The serial number exists.</summary>
    /// <param name="serial">The serial number.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SerialExists(string serial) =>
        new("mfg_serial_exists", "serial_numbers", $"Serial number {serial} already exists for this item.", Values(("serial", serial)));

    /// <summary>There is no lot to label.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LabelWithoutLot() => new("mfg_label_no_lot", "lot_id", "The order has no lot-tracked output receipt to label.");

    /// <summary>The item has no GTIN.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LabelWithoutGtin() => new("mfg_label_no_gtin", "barcode_ean13", "The item has no valid EAN-13 to encode on the label.");

    /// <summary>The lot number cannot be encoded.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LabelUnprintable() => new("mfg_label_unprintable", "lot_number", "The lot number cannot be encoded on a GS1-128 label.");

    private static Dictionary<string, object?> Values(params (string Name, object? Value)[] pairs) =>
        pairs.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
