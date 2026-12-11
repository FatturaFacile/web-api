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

    private static Dictionary<string, object?> Parameters(params (string Name, object Value)[] values) =>
        values.ToDictionary(
            v => v.Name,
            v => (object?)(v.Value is IFormattable formattable ? formattable.ToString(format: null, CultureInfo.InvariantCulture) : v.Value),
            StringComparer.Ordinal);
}
