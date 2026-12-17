// <copyright file="ShopControlErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ShopControl;

/// <summary>The failures of subcontracting, production quality and OEE.</summary>
public static class ShopControlErrors
{
    /// <summary>The subcontract order does not exist.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException SubcontractNotFound() => new("mfg_subcontract_not_found", "Subcontract order not found.", parameters: null);

    /// <summary>The non-conformance does not exist.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException NonConformanceNotFound() => new("mfg_non_conformance_not_found", "Non-conformance not found.", parameters: null);

    /// <summary>The operation is not a subcontracted one of the order.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException NotSubcontracted() =>
        new("mfg_operation_not_subcontracted", "production_order_operation_id", "The operation is not a subcontracted operation of the order.");

    /// <summary>The quantity to send is over the open quantity of the operation.</summary>
    /// <param name="open">The open quantity.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException SubcontractQuantity(decimal open) =>
        new("mfg_subcontract_quantity", "quantity", $"The quantity must be greater than zero and at most the open quantity {Text(open)} of the operation.", One("open", open));

    /// <summary>The quantity received is over the quantity at the subcontractor.</summary>
    /// <param name="held">The quantity held.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException SubcontractReceipt(decimal held) =>
        new("mfg_subcontract_receipt", "good_quantity", $"The quantity received must be greater than zero and at most the quantity {Text(held)} still at the subcontractor.", One("held", held));

    /// <summary>The status of the subcontract order does not allow the action.</summary>
    /// <param name="number">The number.</param>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException SubcontractStatus(string number, string status) =>
        new("mfg_subcontract_status", "status", $"Subcontract order {number} is {status}: the action is not allowed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>The source and destination warehouses are the same.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException SameWarehouse() =>
        new("mfg_subcontract_warehouse", "subcontract_warehouse_id", "The source and the destination warehouse must differ.");

    /// <summary>The order still has components at a subcontractor.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException SubcontractOpen() =>
        new("mfg_subcontract_open", "status", "The order still has components at a subcontractor: receive or cancel the subcontract orders first.");

    /// <summary>The operation is not one of the order.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException ForeignOperation() =>
        new("mfg_operation_foreign", "production_order_operation_id", "The operation does not belong to the production order.");

    /// <summary>The receipt is not one of the order.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException ForeignReceipt() =>
        new("mfg_receipt_foreign", "material_movement_id", "The receipt does not belong to the production order.");

    /// <summary>The characteristic is not one of the plan.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException ForeignCharacteristic() =>
        new("mfg_characteristic_foreign", "characteristic_results", "The characteristic does not belong to the inspection plan.");

    /// <summary>More rejected than inspected.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException RejectedOverInspected() =>
        new("mfg_rejected_over_inspected", "quantity_rejected", "The rejected quantity cannot exceed the quantity inspected.");

    /// <summary>The machine is not one of the work center.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException ForeignMachine() =>
        new("mfg_machine_foreign", "machine_center_id", "The machine does not belong to the work center.");

    /// <summary>The non-conformance is already closed.</summary>
    /// <param name="number">The number.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException NonConformanceClosed(string number) =>
        new("mfg_non_conformance_closed", "status", $"Non-conformance {number} is already closed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    private static string Text(decimal value) => value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> One(string name, decimal value) => new(StringComparer.Ordinal) { [name] = value };
}
