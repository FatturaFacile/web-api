// <copyright file="ReturnsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Returns.Common;

/// <summary>
/// The errors of the returns endpoints: stable codes (translated under "problems.*", Laravel "returns_errors.*") with their
/// English messages.
/// </summary>
public static class ReturnsErrors
{
    /// <summary>The code of a reason code that does not exist.</summary>
    public const string ReasonNotFound = "return_reason_not_found";

    /// <summary>The code of a reason code that already exists.</summary>
    public const string ReasonDuplicate = "return_reason_duplicate";

    /// <summary>The code of a warranty that does not exist.</summary>
    public const string WarrantyNotFound = "warranty_not_found";

    /// <summary>The code of a void warranty, which cannot change.</summary>
    public const string WarrantyVoidLocked = "warranty_void_locked";

    /// <summary>The code of a warranty on a product that does not exist.</summary>
    public const string WarrantyProductUnknown = "warranty_product_unknown";

    /// <summary>The code of a return record of a customer that does not exist.</summary>
    public const string CustomerUnknown = "return_customer_unknown";

    /// <summary>The code of an invoice that is not an invoice of the customer.</summary>
    public const string InvoiceNotReturnable = "return_invoice_not_returnable";

    /// <summary>The code of a warranty that ends before it starts.</summary>
    public const string WarrantyPeriodInvalid = "warranty_period_invalid";

    /// <summary>The code of a serial number that already has an active warranty.</summary>
    public const string WarrantySerialTaken = "warranty_serial_taken";

    /// <summary>The code of a customer return that does not exist.</summary>
    public const string CustomerReturnNotFound = "customer_return_not_found";

    /// <summary>The code of a reason code that does not exist or is not active.</summary>
    public const string ReasonUnknown = "return_reason_unknown";

    /// <summary>The code of a return that names neither an invoice nor a delivery note of the customer.</summary>
    public const string SourceRequired = "return_source_required";

    /// <summary>The code of a delivery note that is not a delivery note of the customer.</summary>
    public const string DeliveryNoteNotReturnable = "return_delivery_note_not_returnable";

    /// <summary>The code of a sales order that is not an order of the company.</summary>
    public const string SalesOrderUnknown = "return_sales_order_unknown";

    /// <summary>The code of a return asked after its window.</summary>
    public const string WindowExpired = "return_window_expired";

    /// <summary>The code of a late return that only an approver can accept.</summary>
    public const string OverrideNotAllowed = "return_override_not_allowed";

    /// <summary>The code of a line that does not belong to the source document of the return.</summary>
    public const string LineNotOfSource = "return_line_not_of_source";

    /// <summary>The code of a line that does not belong to the return.</summary>
    public const string LineNotOfReturn = "return_line_not_of_return";

    /// <summary>The code of a quantity received that is negative or above the quantity authorised.</summary>
    public const string ReceivedExceeds = "return_received_exceeds";

    /// <summary>The code of a status change the return does not allow.</summary>
    public const string StatusTransition = "return_status_transition";

    /// <summary>The code of a warehouse that does not exist.</summary>
    public const string WarehouseRequired = "return_warehouse_required";

    /// <summary>The code of a credit note requested for a return without an invoice.</summary>
    public const string OriginalInvoiceRequired = "return_credit_note_original_invoice_required";

    /// <summary>The code of a return that already has a credit note.</summary>
    public const string CreditNoteAlreadyIssued = "return_credit_note_already_issued";

    /// <summary>The code of a return authorisation that does not exist.</summary>
    public const string RmaNotFound = "rma_not_found";

    /// <summary>The code of a sales order that is not an order of the customer.</summary>
    public const string SalesOrderNotReturnable = "return_sales_order_not_returnable";

    /// <summary>The code of a line that names neither an invoice line nor a sales order line.</summary>
    public const string LineSourceRequired = "return_line_source_required";

    /// <summary>The code of a quantity above what the source line can still return.</summary>
    public const string QuantityExceeds = "return_quantity_exceeds";

    /// <summary>The code of a return that cannot change any more.</summary>
    public const string RmaLocked = "return_rma_locked";

    /// <summary>The code of a receipt of nothing.</summary>
    public const string NothingReceived = "return_nothing_received";

    /// <summary>The code of a received line left without a disposition.</summary>
    public const string DispositionRequired = "return_disposition_required";

    /// <summary>The code of a quantity inspected that is zero or above the quantity received.</summary>
    public const string InspectedExceeds = "return_inspected_exceeds";

    /// <summary>The code of a return to supplier without a supplier of the company.</summary>
    public const string SupplierRequired = "return_supplier_required";

    /// <summary>The code of a credit note resolution without a credit note reference.</summary>
    public const string CreditNoteReferenceRequired = "return_credit_note_reference_required";

    /// <summary>The code of a warehouse without a bin to put the goods in.</summary>
    public const string NoStockBin = "return_stock_no_bin";

    /// <summary>Gets the error of a return authorisation that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Rma() => new(RmaNotFound, "Return authorisation not found.", parameters: null);

    /// <summary>Gets the error of a sales order that is not an order of the customer.</summary>
    /// <returns>The exception (HTTP 422, on "sales_order_id").</returns>
    public static FieldRuleViolationException OrderUnknown() =>
        new(SalesOrderNotReturnable, "sales_order_id", "The sales order does not exist or is not an order of the customer.");

    /// <summary>Gets the error of a line that names no line of its source document.</summary>
    /// <param name="index">The position of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines.n.invoice_item_id").</returns>
    public static FieldRuleViolationException LineWithoutSource(int index) =>
        new(LineSourceRequired, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".invoice_item_id", "A line must name an invoice line or a sales order line.");

    /// <summary>Gets the error of a quantity above what the source line can still return.</summary>
    /// <param name="index">The position of the line.</param>
    /// <param name="available">The quantity that can still be returned.</param>
    /// <param name="line">The description of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines.n.quantity").</returns>
    public static FieldRuleViolationException TooMuchReturned(int index, decimal available, string line) =>
        new(QuantityExceeds, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".quantity", "The quantity exceeds what can still be returned.", Parameters(("available", available), ("line", line)));

    /// <summary>Gets the error of a line reason code that does not exist or is not active.</summary>
    /// <param name="index">The position of the line.</param>
    /// <param name="code">The code.</param>
    /// <returns>The exception (HTTP 422, on "lines.n.reason_code").</returns>
    public static FieldRuleViolationException UnknownLineReason(int index, string code) =>
        new(ReasonUnknown, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".reason_code", "The reason code does not exist or is not active.", Parameters(("code", code)));

    /// <summary>Gets the error of a return that cannot change any more.</summary>
    /// <returns>The exception (HTTP 422, on "status").</returns>
    public static FieldRuleViolationException Locked() => new(RmaLocked, "status", "A return changes only while it is requested.");

    /// <summary>Gets the error of a receipt of nothing.</summary>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException NothingArrived() => new(NothingReceived, "lines", "At least one line must be received.");

    /// <summary>Gets the error of a received line left without a disposition.</summary>
    /// <param name="line">The description of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException NoDisposition(string line) =>
        new(DispositionRequired, "lines", "Every received line needs a disposition.", Parameters(("line", line)));

    /// <summary>Gets the error of a quantity inspected that is zero or above the quantity received.</summary>
    /// <param name="line">The description of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException InspectedTooMuch(string line) =>
        new(InspectedExceeds, "lines", "The quantity inspected must be above zero and not above the quantity received.", Parameters(("line", line)));

    /// <summary>Gets the error of a return to supplier without a supplier of the company.</summary>
    /// <param name="line">The description of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException NoSupplier(string line) =>
        new(SupplierRequired, "lines", "A return to supplier needs a supplier of the company.", Parameters(("line", line)));

    /// <summary>Gets the error of a credit note resolution without a credit note reference.</summary>
    /// <returns>The exception (HTTP 422, on "credit_note_reference").</returns>
    public static FieldRuleViolationException NoCreditNoteReference() =>
        new(CreditNoteReferenceRequired, "credit_note_reference", "A credit note resolution needs the reference of the credit note.");

    /// <summary>Gets the error of a warehouse without a bin to put the goods in.</summary>
    /// <returns>The exception (HTTP 422, on "warehouse_id").</returns>
    public static FieldRuleViolationException WarehouseWithoutBin() =>
        new(NoStockBin, "warehouse_id", "The warehouse has no bin to put the goods in.");

    /// <summary>Gets the error of a reason code that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Reason() => new(ReasonNotFound, "Reason code not found.", parameters: null);

    /// <summary>Gets the error of a warranty that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Warranty() => new(WarrantyNotFound, "Warranty not found.", parameters: null);

    /// <summary>Gets the error of a reason code that already exists.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception (HTTP 422, on "code").</returns>
    public static FieldRuleViolationException DuplicateReason(string code) =>
        new(ReasonDuplicate, "code", "The reason code already exists.", Parameters(("code", code)));

    /// <summary>Gets the error of a void warranty, which cannot change.</summary>
    /// <returns>The exception (HTTP 422, on "status").</returns>
    public static FieldRuleViolationException VoidLocked() => new(WarrantyVoidLocked, "status", "A void warranty cannot change.");

    /// <summary>Gets the error of a warranty on a product that does not exist.</summary>
    /// <returns>The exception (HTTP 422, on "product_id").</returns>
    public static FieldRuleViolationException ProductUnknown() => new(WarrantyProductUnknown, "product_id", "The product does not exist in the company.");

    /// <summary>Gets the error of a customer that does not exist.</summary>
    /// <returns>The exception (HTTP 422, on "contact_id").</returns>
    public static FieldRuleViolationException UnknownCustomer() => new(CustomerUnknown, "contact_id", "The customer does not exist in the company.");

    /// <summary>Gets the error of an invoice that is not an invoice of the customer.</summary>
    /// <returns>The exception (HTTP 422, on "invoice_id").</returns>
    public static FieldRuleViolationException InvoiceUnknown() =>
        new(InvoiceNotReturnable, "invoice_id", "The invoice does not exist or is not an invoice of the customer.");

    /// <summary>Gets the error of a warranty that ends before it starts.</summary>
    /// <returns>The exception (HTTP 422, on "ends_on").</returns>
    public static FieldRuleViolationException PeriodInvalid() => new(WarrantyPeriodInvalid, "ends_on", "The warranty cannot end before it starts.");

    /// <summary>Gets the error of a serial number that already has an active warranty.</summary>
    /// <param name="serial">The serial number.</param>
    /// <returns>The exception (HTTP 422, on "serial_number").</returns>
    public static FieldRuleViolationException SerialTaken(string serial) =>
        new(WarrantySerialTaken, "serial_number", "The serial number already has an active warranty for this product.", Parameters(("serial", serial)));

    /// <summary>Gets the error of a customer return that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException CustomerReturn() => new(CustomerReturnNotFound, "Customer return not found.", parameters: null);

    /// <summary>Gets the error of a reason code that does not exist or is not active.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception (HTTP 422, on "reason_code").</returns>
    public static FieldRuleViolationException UnknownReason(string code) =>
        new(ReasonUnknown, "reason_code", "The reason code does not exist or is not active.", Parameters(("code", code)));

    /// <summary>Gets the error of a return that names neither an invoice nor a delivery note of the customer.</summary>
    /// <returns>The exception (HTTP 422, on "invoice_id").</returns>
    public static FieldRuleViolationException NoSource() =>
        new(SourceRequired, "invoice_id", "An invoice or a delivery note of the customer is required.");

    /// <summary>Gets the error of a delivery note that is not a delivery note of the customer.</summary>
    /// <returns>The exception (HTTP 422, on "delivery_note_id").</returns>
    public static FieldRuleViolationException DeliveryNoteUnknown() =>
        new(DeliveryNoteNotReturnable, "delivery_note_id", "The delivery note does not exist or is not a delivery note of the customer.");

    /// <summary>Gets the error of a sales order that is not an order of the company.</summary>
    /// <returns>The exception (HTTP 422, on "sales_order_id").</returns>
    public static FieldRuleViolationException SalesOrderMissing() =>
        new(SalesOrderUnknown, "sales_order_id", "The sales order does not exist in the company.");

    /// <summary>Gets the error of a return asked after its window.</summary>
    /// <param name="days">The days of the window.</param>
    /// <returns>The exception (HTTP 422, on "requested_on").</returns>
    public static FieldRuleViolationException WindowPassed(int days) =>
        new(WindowExpired, "requested_on", "The return window after the date of the document has passed.", Parameters(("days", days)));

    /// <summary>Gets the error of a late return that only an approver can accept.</summary>
    /// <returns>The exception (HTTP 422, on "override_window").</returns>
    public static FieldRuleViolationException OverrideRefused() =>
        new(OverrideNotAllowed, "override_window", "Only an approver can accept a return after the return window.");

    /// <summary>Gets the error of a line that does not belong to the source document of the return.</summary>
    /// <param name="index">The position of the line.</param>
    /// <param name="field">The field that names the line of the document.</param>
    /// <returns>The exception (HTTP 422, on the field of the line).</returns>
    public static FieldRuleViolationException LineOutsideSource(int index, string field) =>
        new(LineNotOfSource, "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + field, "The line does not belong to the source document of the return.");

    /// <summary>Gets the error of a line that does not belong to the return.</summary>
    /// <param name="index">The position of the line in the body.</param>
    /// <returns>The exception (HTTP 422, on "lines.n.id").</returns>
    public static FieldRuleViolationException LineOutsideReturn(int index) =>
        new(LineNotOfReturn, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".id", "A line does not belong to this return.");

    /// <summary>Gets the error of a quantity received that is negative or above the quantity authorised.</summary>
    /// <param name="line">The description of the line.</param>
    /// <returns>The exception (HTTP 422, on "lines").</returns>
    public static FieldRuleViolationException ReceivedTooMuch(string line) =>
        new(ReceivedExceeds, "lines", "The quantity received is negative or exceeds the quantity authorised.", Parameters(("line", line)));

    /// <summary>Gets the error of a status change the return does not allow.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The status asked.</param>
    /// <returns>The exception (HTTP 422, on "status").</returns>
    public static FieldRuleViolationException Transition(string from, string to) =>
        new(StatusTransition, "status", "The status cannot change.", Parameters(("from", from), ("to", to)));

    /// <summary>Gets the error of a warehouse that does not exist, or of a company that has none.</summary>
    /// <returns>The exception (HTTP 422, on "warehouse_id").</returns>
    public static FieldRuleViolationException NoWarehouse() =>
        new(WarehouseRequired, "warehouse_id", "A warehouse of the company is required.");

    /// <summary>Gets the error of a credit note requested for a return without an invoice.</summary>
    /// <returns>The exception (HTTP 422, on "invoice_id").</returns>
    public static FieldRuleViolationException CreditNoteNeedsInvoice() =>
        new(OriginalInvoiceRequired, "invoice_id", "An originating sales invoice is required for the fiscal control and the credit note.");

    /// <summary>Gets the error of a return that already has a credit note.</summary>
    /// <returns>The exception (HTTP 422, on "customer_return_id").</returns>
    public static FieldRuleViolationException CreditNoteDone() =>
        new(CreditNoteAlreadyIssued, "customer_return_id", "A credit note has already been issued for this customer return.");

    private static Dictionary<string, object?> Parameters(params (string Name, object Value)[] values) =>
        values.ToDictionary(
            v => v.Name,
            v => (object?)(v.Value is IFormattable formattable ? formattable.ToString(format: null, CultureInfo.InvariantCulture) : v.Value),
            StringComparer.Ordinal);
}
