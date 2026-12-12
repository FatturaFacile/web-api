// <copyright file="RmaEngineErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.RmaEngine.Common;

/// <summary>
/// The errors of the RMA engine endpoints: stable codes (translated under "problems.*", Laravel "rma_errors.*") with the field they
/// belong to.
/// </summary>
public static class RmaEngineErrors
{
    /// <summary>The code of a return that does not exist.</summary>
    public const string NotFound = "rma_engine_not_found";

    /// <summary>The code of a customer that does not exist.</summary>
    public const string CustomerUnknown = "rma_engine_customer_unknown";

    /// <summary>The code of a source document that does not exist.</summary>
    public const string SourceNotFound = "rma_engine_source_not_found";

    /// <summary>The code of a customer that is not the customer of the source document.</summary>
    public const string CustomerMismatch = "rma_engine_customer_mismatch";

    /// <summary>The code of a line that is not a line of the source document.</summary>
    public const string LineNotOfSource = "rma_engine_line_not_of_source";

    /// <summary>The code of a quantity above what can still be returned.</summary>
    public const string QuantityExceeds = "rma_engine_quantity_exceeds";

    /// <summary>The code of a return window that expired.</summary>
    public const string WindowExpired = "rma_engine_window_expired";

    /// <summary>The code of a window override that the caller may not grant.</summary>
    public const string OverrideNotAllowed = "rma_engine_override_not_allowed";

    /// <summary>The code of a warranty that expired.</summary>
    public const string WarrantyExpired = "rma_engine_warranty_expired";

    /// <summary>The code of an unknown lot.</summary>
    public const string LotUnknown = "rma_engine_lot_unknown";

    /// <summary>The code of an unknown serial number.</summary>
    public const string SerialUnknown = "rma_engine_serial_unknown";

    /// <summary>The code of a serial number that was not sold to the customer.</summary>
    public const string SerialNotSold = "rma_engine_serial_not_sold";

    /// <summary>The code of a serial number that is already in an open return.</summary>
    public const string SerialAlreadyReturned = "rma_engine_serial_already_returned";

    /// <summary>The code of a status change the lifecycle does not allow.</summary>
    public const string Transition = "rma_engine_transition";

    /// <summary>The code of an approval line that is not a line of the return.</summary>
    public const string ApproveLineNotOfRma = "rma_engine_approve_line_not_of_rma";

    /// <summary>The code of an approved quantity above the requested one.</summary>
    public const string ApproveQuantityExceeds = "rma_engine_approve_quantity_exceeds";

    /// <summary>The code of an approval that approves nothing.</summary>
    public const string NothingApproved = "rma_engine_nothing_approved";

    /// <summary>The code of a label asked for a return that is not approved.</summary>
    public const string LabelNotApproved = "rma_engine_label_not_approved";

    /// <summary>The code of a carrier that cannot book a label.</summary>
    public const string CarrierUnsupported = "rma_engine_carrier_unsupported";

    /// <summary>The code of a return without a label.</summary>
    public const string LabelNotGenerated = "rma_engine_label_not_generated";

    /// <summary>The code of a warehouse that does not exist.</summary>
    public const string WarehouseUnknown = "rma_engine_warehouse_unknown";

    /// <summary>The error code of an inspection line that is not a line of the return.</summary>
    public const string InspectLineNotOfRma = "rma_engine_inspect_line_not_of_rma";

    /// <summary>The error code of a received quantity above the approved one.</summary>
    public const string InspectReceivedExceeds = "rma_engine_inspect_received_exceeds";

    /// <summary>The error code of a receipt without any received unit.</summary>
    public const string InspectNothingReceived = "rma_engine_inspect_nothing_received";

    /// <summary>The error code of a received line without a disposition.</summary>
    public const string InspectDispositionRequired = "rma_engine_inspect_disposition_required";

    /// <summary>The error code of a return that cannot be received or inspected in its status.</summary>
    public const string InspectNotReceivable = "rma_engine_inspect_not_receivable";

    /// <summary>The error code of goods for the supplier without a known supplier.</summary>
    public const string InspectSupplierRequired = "rma_engine_inspect_supplier_required";

    /// <summary>The error code of a settlement of a return that was not inspected.</summary>
    public const string SettleNotInspected = "rma_engine_settle_not_inspected";

    /// <summary>The error code of a settlement line that is not a line of the return.</summary>
    public const string SettleLineNotOfRma = "rma_engine_settle_line_not_of_rma";

    /// <summary>The error code of a line without a financial resolution.</summary>
    public const string SettleResolutionRequired = "rma_engine_settle_resolution_required";

    /// <summary>The error code of a restocking fee outside 0 to 100.</summary>
    public const string SettleFeeInvalid = "rma_engine_settle_fee_invalid";

    /// <summary>The error code of a credit note without an original invoice.</summary>
    public const string SettleInvoiceRequired = "rma_engine_settle_original_invoice_required";

    /// <summary>The error code of a bank refund without an IBAN.</summary>
    public const string SettleIbanRequired = "rma_engine_settle_iban_required";

    /// <summary>The error code of a replacement without a product to ship.</summary>
    public const string SettleReplacementUnknown = "rma_engine_settle_replacement_unknown";

    /// <summary>The error code of a photo that does not exist.</summary>
    public const string PhotoMissing = "rma_engine_photo_not_found";

    /// <summary>The error code of an upload that is not an image.</summary>
    public const string PhotoNotImage = "rma_engine_photo_not_image";

    /// <summary>Gets the error of a return that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Rma() => new(NotFound, "Return authorisation not found.", parameters: null);

    /// <summary>Gets the error of a customer that does not exist.</summary>
    /// <returns>The exception (HTTP 422, on "customer_id").</returns>
    public static FieldRuleViolationException UnknownCustomer() =>
        new(CustomerUnknown, "customer_id", "The customer does not exist in the company.");

    /// <summary>Gets the error of a source document that does not exist.</summary>
    /// <returns>The exception (HTTP 422, on "source_id").</returns>
    public static FieldRuleViolationException UnknownSource() =>
        new(SourceNotFound, "source_id", "The source document does not exist in the company.");

    /// <summary>Gets the error of a customer that is not the customer of the source document.</summary>
    /// <returns>The exception (HTTP 422, on "customer_id").</returns>
    public static FieldRuleViolationException MismatchedCustomer() =>
        new(CustomerMismatch, "customer_id", "The customer is not the customer of the source document.");

    /// <summary>Gets the error of a line that is not a line of the source document.</summary>
    /// <param name="index">The position of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines.n.source_line_id").</returns>
    public static FieldRuleViolationException ForeignLine(int index) =>
        new(LineNotOfSource, Field(index, "source_line_id"), "The line does not belong to the source document.");

    /// <summary>Gets the error of a quantity above what the source line can still return.</summary>
    /// <param name="index">The position of the line.</param>
    /// <param name="available">The quantity that can still be returned.</param>
    /// <param name="line">The description of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines.n.requested_qty").</returns>
    public static FieldRuleViolationException TooMuchReturned(int index, decimal available, string line) =>
        new(QuantityExceeds, Field(index, "requested_qty"), "The quantity exceeds what can still be returned.", Parameters(("available", available), ("line", line)));

    /// <summary>Gets the error of a return after its window.</summary>
    /// <param name="days">The days of the window.</param>
    /// <returns>The exception (HTTP 422, on "override_window").</returns>
    public static FieldRuleViolationException WindowPassed(int days) =>
        new(WindowExpired, "override_window", "The return window has passed.", Parameters(("days", days)));

    /// <summary>Gets the error of a window override the caller may not grant.</summary>
    /// <returns>The exception (HTTP 422, on "override_window").</returns>
    public static FieldRuleViolationException OverrideRefused() =>
        new(OverrideNotAllowed, "override_window", "Only an approver can accept a return after its window.");

    /// <summary>Gets the error of a warranty that expired.</summary>
    /// <param name="index">The position of the line.</param>
    /// <param name="months">The months of the warranty.</param>
    /// <returns>The exception (HTTP 422, on "lines.n.return_reason_code").</returns>
    public static FieldRuleViolationException WarrantyOver(int index, int months) =>
        new(WarrantyExpired, Field(index, "return_reason_code"), "The warranty has expired.", Parameters(("months", months)));

    /// <summary>Gets the error of a lot that does not exist.</summary>
    /// <param name="lot">The lot number.</param>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException UnknownLot(string lot) =>
        new(LotUnknown, "lines", "The lot does not exist.", Parameters(("lot", lot)));

    /// <summary>Gets the error of a serial number that does not exist.</summary>
    /// <param name="serial">The serial number.</param>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException UnknownSerial(string serial) =>
        new(SerialUnknown, "lines", "The serial number does not exist.", Parameters(("serial", serial)));

    /// <summary>Gets the error of a serial number that was not sold to the customer.</summary>
    /// <param name="serial">The serial number.</param>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException SerialSoldElsewhere(string serial) =>
        new(SerialNotSold, "lines", "The serial number was not sold to the customer.", Parameters(("serial", serial)));

    /// <summary>Gets the error of a serial number that is already in an open return.</summary>
    /// <param name="index">The position of the line.</param>
    /// <param name="serial">The serial number.</param>
    /// <returns>The exception (HTTP 422, on "lines.n.serial_number").</returns>
    public static FieldRuleViolationException SerialOpen(int index, string serial) =>
        new(SerialAlreadyReturned, Field(index, "serial_number"), "The serial number is already in an open return.", Parameters(("serial", serial)));

    /// <summary>Gets the error of a status change the lifecycle does not allow.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The target status.</param>
    /// <returns>The exception (HTTP 422, on "status").</returns>
    public static FieldRuleViolationException BadTransition(string from, string to) =>
        new(Transition, "status", "The status cannot change.", Parameters(("from", from), ("to", to)));

    /// <summary>Gets the error of an approval line that is not a line of the return.</summary>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException ForeignApprovalLine() =>
        new(ApproveLineNotOfRma, "lines", "A line does not belong to the return.");

    /// <summary>Gets the error of an approved quantity above the requested one.</summary>
    /// <param name="line">The description of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException ApprovedTooMuch(string line) =>
        new(ApproveQuantityExceeds, "lines", "The approved quantity exceeds the requested one.", Parameters(("line", line)));

    /// <summary>Gets the error of an approval that approves nothing.</summary>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException NothingToApprove() =>
        new(NothingApproved, "lines", "At least one line must be approved.");

    /// <summary>Gets the error of a label asked for a return that is not approved.</summary>
    /// <returns>The exception (HTTP 422, on "status").</returns>
    public static FieldRuleViolationException NotApproved() =>
        new(LabelNotApproved, "status", "A label can be booked only for an approved return.");

    /// <summary>Gets the error of a carrier that cannot book a label.</summary>
    /// <param name="carrier">The carrier code.</param>
    /// <returns>The exception (HTTP 422, on "carrier_code").</returns>
    public static FieldRuleViolationException UnsupportedCarrier(string carrier) =>
        new(CarrierUnsupported, "carrier_code", "The carrier cannot book a return label.", Parameters(("carrier", carrier)));

    /// <summary>Gets the error of a return without a label.</summary>
    /// <returns>The exception (HTTP 422, on "carrier_code").</returns>
    public static FieldRuleViolationException NoLabel() =>
        new(LabelNotGenerated, "carrier_code", "The return label was not booked yet.");

    /// <summary>Gets the error of a warehouse that does not exist.</summary>
    /// <returns>The exception (HTTP 422, on "warehouse_id").</returns>
    public static FieldRuleViolationException UnknownWarehouse() =>
        new(WarehouseUnknown, "warehouse_id", "The warehouse does not exist in the company.");

    /// <summary>The error of an inspection line that is not a line of the return.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ForeignInspectionLine() =>
        new(InspectLineNotOfRma, "lines", "A line does not belong to the return.");

    /// <summary>The error of a received quantity above the approved one.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ReceivedTooMuch(string line) =>
        new(InspectReceivedExceeds, "lines", "The received quantity exceeds the approved one.", Parameters(("line", line)));

    /// <summary>The error of a receipt without any received unit.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NothingReceived() =>
        new(InspectNothingReceived, "lines", "At least one unit must be received.");

    /// <summary>The error of a received line without a disposition.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DispositionMissing(string line) =>
        new(InspectDispositionRequired, "lines", "Every received line needs a disposition.", Parameters(("line", line)));

    /// <summary>The error of a return that cannot be received or inspected in its status.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CannotReceive(string status) =>
        new(InspectNotReceivable, "status", "The return cannot be received or inspected in its status.", Parameters(("status", status)));

    /// <summary>The error of goods for the supplier without a known supplier.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SupplierMissing(string line) =>
        new(InspectSupplierRequired, "lines", "The goods for the supplier need a supplier of the company.", Parameters(("line", line)));

    /// <summary>The error of a settlement of a return that was not inspected.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotInspected() =>
        new(SettleNotInspected, "status", "Only an inspected return can be settled.");

    /// <summary>The error of a settlement line that is not a line of the return.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ForeignSettlementLine() =>
        new(SettleLineNotOfRma, "resolutions", "A line does not belong to the return.");

    /// <summary>The error of a line without a financial resolution.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ResolutionMissing(string line) =>
        new(SettleResolutionRequired, "resolutions", "Every line needs a financial resolution.", Parameters(("line", line)));

    /// <summary>The error of a restocking fee outside 0 to 100.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException FeeOutOfRange(string line) =>
        new(SettleFeeInvalid, "resolutions", "The restocking fee must be between 0 and 100.", Parameters(("line", line)));

    /// <summary>The error of a credit note without an original invoice.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvoiceRequired() =>
        new(SettleInvoiceRequired, "resolutions", "A credit note needs the original invoice of the return.");

    /// <summary>The error of a bank refund without an IBAN.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException IbanRequired() =>
        new(SettleIbanRequired, "refund_iban", "A bank refund needs the IBAN of the customer.");

    /// <summary>The error of a replacement whose product does not exist.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ReplacementUnknown(string line) =>
        new(SettleReplacementUnknown, "resolutions", "The replacement product does not exist in the company.", Parameters(("line", line)));

    /// <summary>The error of a photo that does not exist.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PhotoNotFound() =>
        new(PhotoMissing, "path", "The photo does not exist.");

    /// <summary>The error of an upload that is not an image.</summary>
    /// <param name="index">The position of the file.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotAnImage(int index) =>
        new(PhotoNotImage, "photos." + index.ToString(CultureInfo.InvariantCulture), "The file must be an image.");

    private static string Field(int index, string name) =>
        "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private static Dictionary<string, object?> Parameters(params (string Name, object Value)[] values) =>
        values.ToDictionary(
            v => v.Name,
            v => (object?)(v.Value is IFormattable formattable ? formattable.ToString(format: null, CultureInfo.InvariantCulture) : v.Value),
            StringComparer.Ordinal);
}
