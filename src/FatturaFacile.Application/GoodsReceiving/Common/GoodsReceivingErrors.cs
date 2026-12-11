// <copyright file="GoodsReceivingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The errors of the goods receiving endpoints: stable codes (translated under "problems.*", Laravel
/// "goods_receiving.errors.*") with their English messages.
/// </summary>
public static class GoodsReceivingErrors
{
    /// <summary>The code of a receipt that does not exist.</summary>
    public const string ReceiptNotFound = "receipt_not_found";

    /// <summary>The code of a tolerance setting that does not exist.</summary>
    public const string ToleranceSettingNotFound = "tolerance_setting_not_found";

    /// <summary>The code of a quality-control rule that does not exist.</summary>
    public const string QcRuleNotFound = "qc_rule_not_found";

    /// <summary>The code of an order that cannot receive goods.</summary>
    public const string PurchaseOrderNotReceivable = "po_not_receivable";

    /// <summary>The code of a receipt without a receiving warehouse.</summary>
    public const string WarehouseRequired = "warehouse_required";

    /// <summary>The code of a line that is not a line of the order.</summary>
    public const string LineNotInOrder = "line_not_in_order";

    /// <summary>The code of an order line sent twice.</summary>
    public const string LineDuplicate = "line_duplicate";

    /// <summary>The code of a line with an impossible received or rejected quantity.</summary>
    public const string QuantityInvalid = "quantity_invalid";

    /// <summary>The code of a storage location outside the receiving warehouse.</summary>
    public const string LocationWrongWarehouse = "location_wrong_warehouse";

    /// <summary>The code of tracking entries that do not add up to the accepted quantity.</summary>
    public const string TrackingQuantityMismatch = "tracking_quantity_mismatch";

    /// <summary>The code of a serial-tracked line without a serial number.</summary>
    public const string SerialRequired = "serial_required";

    /// <summary>The code of a lot-tracked line without a lot number.</summary>
    public const string LotRequired = "lot_required";

    /// <summary>The code of an item with a shelf life received without an expiration date.</summary>
    public const string ExpiryRequired = "expiry_required";

    /// <summary>The code of a serial number entry whose quantity is not 1.</summary>
    public const string SerialQuantityMustBeOne = "serial_quantity_must_be_one";

    /// <summary>The code of a serial number that is repeated or already in stock.</summary>
    public const string SerialDuplicate = "serial_duplicate";

    /// <summary>The code of a scope that names no record of the company.</summary>
    public const string ScopeInvalid = "scope_invalid";

    /// <summary>The code of the tenant default tolerance, which cannot be removed.</summary>
    public const string TenantDefaultNotRemovable = "tenant_default_not_removable";

    /// <summary>The code of a line that is not waiting for the incoming inspection.</summary>
    public const string QualityNotPending = "qc_not_pending";

    /// <summary>The code of a released quantity outside what sits in quarantine.</summary>
    public const string ResolutionQuantityInvalid = "resolution_quantity_invalid";

    /// <summary>The code of a downgrade without a destination location.</summary>
    public const string DowngradeDestinationRequired = "destination_required_for_downgrade";

    /// <summary>The code of a line that already has a Non-Conformity Report.</summary>
    public const string NcrAlreadyRaised = "ncr_already_raised";

    /// <summary>The code of a Non-Conformity Report quantity above the received one.</summary>
    public const string NcrQuantityInvalid = "ncr_quantity_invalid";

    /// <summary>The code of a receipt whose warehouse has no bin to put the goods in.</summary>
    public const string NoReceivingLocation = "no_receiving_location";

    /// <summary>Gets the error of a line that is not waiting for the incoming inspection.</summary>
    /// <param name="status">The quality status of the line.</param>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException QualityNotWaiting(string status) =>
        new(QualityNotPending, "The line is not waiting for the incoming inspection.", Parameters(("status", status)));

    /// <summary>Gets the error of a released quantity outside what sits in quarantine.</summary>
    /// <param name="max">The quantity in quarantine.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException InvalidResolutionQuantity(decimal max) =>
        new(ResolutionQuantityInvalid, "The released quantity must be between zero and the quarantined quantity.", Parameters(("max", max)));

    /// <summary>Gets the error of a downgrade without a destination location.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException DowngradeNeedsDestination() =>
        new(DowngradeDestinationRequired, "Choose the location the downgraded goods go to.");

    /// <summary>Gets the error of a line that already has a Non-Conformity Report.</summary>
    /// <param name="number">The number of the report.</param>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException NcrExists(string number) =>
        new(NcrAlreadyRaised, "A Non-Conformity Report was already raised for the line.", Parameters(("number", number)));

    /// <summary>Gets the error of a Non-Conformity Report quantity above the received one.</summary>
    /// <param name="max">The received quantity.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException InvalidNcrQuantity(decimal max) =>
        new(NcrQuantityInvalid, "The affected quantity must be positive and not above the received quantity.", Parameters(("max", max)));

    /// <summary>Gets the error of a receipt whose warehouse has no bin to put the goods in.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NoLocation() =>
        new(NoReceivingLocation, "The receiving warehouse has no storage location to put the goods in.");

    /// <summary>Gets the error of a receipt that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Receipt() => new(ReceiptNotFound, "Goods receipt not found.", parameters: null);

    /// <summary>Gets the error of a tolerance setting that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ToleranceSetting() => new(ToleranceSettingNotFound, "Tolerance setting not found.", parameters: null);

    /// <summary>Gets the error of a quality-control rule that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException QcRule() => new(QcRuleNotFound, "Quality-control rule not found.", parameters: null);

    /// <summary>Gets the error of an order that cannot receive goods.</summary>
    /// <param name="status">The status of the order, or "missing".</param>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException OrderNotReceivable(string status) =>
        new(PurchaseOrderNotReceivable, "The purchase order cannot receive goods in its current status.", Parameters(("status", status)));

    /// <summary>Gets the error of a receipt without a receiving warehouse.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NoWarehouse() => new(WarehouseRequired, "A receiving warehouse is required.");

    /// <summary>Gets the error of a line that is not a line of the order.</summary>
    /// <param name="line">The position of the line in the request, from 1.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException LineNotOnOrder(int line) =>
        new(LineNotInOrder, "The line does not belong to the purchase order.", Parameters(("line", line)));

    /// <summary>Gets the error of an order line sent twice.</summary>
    /// <param name="line">The position of the line in the request, from 1.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException DuplicateLine(int line) =>
        new(LineDuplicate, "The order line is received twice in the same receipt.", Parameters(("line", line)));

    /// <summary>Gets the error of a line with an impossible quantity.</summary>
    /// <param name="line">The position of the line in the request, from 1.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException InvalidQuantity(int line) =>
        new(QuantityInvalid, "The rejected quantity cannot exceed the received quantity.", Parameters(("line", line)));

    /// <summary>Gets the error of a storage location outside the receiving warehouse.</summary>
    /// <param name="location">The location.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException WrongWarehouseLocation(Guid location) =>
        new(LocationWrongWarehouse, "The storage location is not in the receiving warehouse.", Parameters(("location", location)));

    /// <summary>Gets the error of a scope that names no record of the company.</summary>
    /// <param name="scope">The scope type.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException InvalidScope(string scope) =>
        new(ScopeInvalid, "The scope does not name a record of the company.", Parameters(("scope", scope)));

    /// <summary>Gets the error of the tenant default tolerance, which cannot be removed.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException DefaultNotRemovable() =>
        new(TenantDefaultNotRemovable, "The company default tolerance cannot be removed.");

    /// <summary>Gets a tracking error of a line.</summary>
    /// <param name="code">The code, one of the tracking codes.</param>
    /// <param name="line">The position of the line in the request, from 1.</param>
    /// <param name="serial">The serial number the error is about, if any.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException Tracking(string code, int line, string? serial = null) =>
        new(code, "The technical characteristics of the line are not valid.", serial is null ? Parameters(("line", line)) : Parameters(("line", line), ("serial", serial)));

    /// <summary>Gets the error of tracking entries that do not add up to the accepted quantity.</summary>
    /// <param name="line">The position of the line in the request, from 1.</param>
    /// <param name="expected">The accepted quantity.</param>
    /// <param name="actual">The sum of the entries.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException TrackingMismatch(int line, decimal expected, decimal actual) =>
        new(TrackingQuantityMismatch, "The tracking quantities must add up to the accepted quantity.", Parameters(("line", line), ("expected", expected), ("actual", actual)));

    private static Dictionary<string, object?> Parameters(params (string Name, object Value)[] values) =>
        values.ToDictionary(
            v => v.Name,
            v => (object?)(v.Value is IFormattable formattable ? formattable.ToString(format: null, CultureInfo.InvariantCulture) : v.Value),
            StringComparer.Ordinal);
}
