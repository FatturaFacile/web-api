// <copyright file="PayableErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The rule violations of the supplier ledger (Laravel "AccountsPayableException"), each with a stable code whose translation
/// lives in the "problems" group: 404 for a missing item or batch, 409 for a state conflict, 403 for the segregation of duties
/// and 422 for a batch without items.
/// </summary>
public static class PayableErrors
{
    /// <summary>The code of a missing open item.</summary>
    public const string OpenItemNotFound = "open_item_not_found";

    /// <summary>The code of an item that is already held.</summary>
    public const string OpenItemAlreadyHeld = "open_item_already_held";

    /// <summary>The code of an item that is already settled.</summary>
    public const string OpenItemSettled = "open_item_settled";

    /// <summary>The code of an item that is not held.</summary>
    public const string OpenItemNotHeld = "open_item_not_held";

    /// <summary>The code of a missing payment run.</summary>
    public const string PaymentRunNotFound = "payment_run_not_found";

    /// <summary>The code of a batch criteria that matches nothing.</summary>
    public const string NoItemsMatch = "no_items_match";

    /// <summary>The code of an operation that the status of the run does not allow.</summary>
    public const string RunStatusInvalid = "run_status_invalid";

    /// <summary>The code of the execution of a run that is not authorized.</summary>
    public const string RunNotAuthorized = "run_not_authorized";

    /// <summary>The code of a run that holds items in dispute or blocked.</summary>
    public const string RunContainsHeldItems = "run_contains_held_items";

    /// <summary>The code of a run that holds invoices not approved for payment.</summary>
    public const string RunContainsUnapprovedInvoices = "run_contains_unapproved_invoices";

    /// <summary>The code of a run whose item changed since it was prepared.</summary>
    public const string RunItemChanged = "run_item_changed";

    /// <summary>The code of the segregation of duties violation.</summary>
    public const string SegregationOfDuties = "segregation_of_duties";

    /// <summary>The code of a missing cash-discount agreement.</summary>
    public const string SupplierTermNotFound = "supplier_term_not_found";

    /// <summary>The code of a payment clause that carries no cash discount.</summary>
    public const string ClauseNotUnderstood = "clause_not_understood";

    /// <summary>The code of cash-discount terms without a usable percentage or days.</summary>
    public const string SkontoTermsInvalid = "skonto_terms_invalid";

    /// <summary>The code of an item that is not part of the payment run.</summary>
    public const string RunItemNotFound = "run_item_not_found";

    /// <summary>The code of a credit note offset that cannot be removed on its own.</summary>
    public const string CreditNoteRowNotRemovable = "credit_note_row_not_removable";

    /// <summary>
    /// The open item does not exist for the tenant.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ItemNotFound() =>
        new(OpenItemNotFound, "The open item does not exist.", parameters: null);

    /// <summary>
    /// The payment run does not exist for the tenant.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException RunNotFound() =>
        new(PaymentRunNotFound, "The payment run does not exist.", parameters: null);

    /// <summary>
    /// The item is already in dispute or blocked.
    /// </summary>
    /// <param name="status">The current hold status.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException AlreadyHeld(string status) =>
        new(OpenItemAlreadyHeld, $"The open item is already {status}: release it before changing its hold.", Parameters("status", status));

    /// <summary>
    /// The item is settled and cannot be put on hold.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException Settled() =>
        new(OpenItemSettled, "The open item is already settled and cannot be put on hold.");

    /// <summary>
    /// The item is not in dispute or blocked.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException NotHeld() =>
        new(OpenItemNotHeld, "The open item is not in dispute or blocked.");

    /// <summary>
    /// No open item matches the criteria of the batch.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoItems() =>
        new(NoItemsMatch, "No open supplier item matches the payment run criteria.");

    /// <summary>
    /// The status of the run does not allow the operation.
    /// </summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException StatusInvalid(string status) =>
        new(RunStatusInvalid, $"The payment run is {status}: the operation is not allowed in this state.", Parameters("status", status));

    /// <summary>
    /// Only an authorized run can be executed.
    /// </summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException NotAuthorized(string status) =>
        new(RunNotAuthorized, $"The payment run is {status}: only an authorized run can be executed.", Parameters("status", status));

    /// <summary>
    /// The run holds items in dispute or under block.
    /// </summary>
    /// <param name="documents">The numbers of the held documents.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException HeldItems(string documents) =>
        new(RunContainsHeldItems, $"The payment run holds items in dispute or under block ({documents}): remove them or release them first.", Parameters("documents", documents));

    /// <summary>
    /// The run holds invoices that are not approved for payment.
    /// </summary>
    /// <param name="documents">The numbers of the documents.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException UnapprovedInvoices(string documents) =>
        new(RunContainsUnapprovedInvoices, $"The payment run holds invoices that are not approved for payment ({documents}).", Parameters("documents", documents));

    /// <summary>
    /// The balance or the status of an item changed since the run was prepared.
    /// </summary>
    /// <param name="document">The number of the document.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ItemChanged(string document) =>
        new(RunItemChanged, $"The balance or the status of {document} changed since the run was prepared: prepare a new run.", Parameters("document", document));

    /// <summary>
    /// The approver prepared or submitted the run.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException Segregation() =>
        new(SegregationOfDuties, "Segregation of duties: a payment run must be approved by someone other than the person who prepared or submitted it.");

    /// <summary>
    /// The cash-discount agreement does not exist for the tenant.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SupplierTermMissing() =>
        new(SupplierTermNotFound, "The cash-discount agreement does not exist.", parameters: null);

    /// <summary>
    /// The payment clause carries no cash discount.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ClauseUnreadable() =>
        new(ClauseNotUnderstood, "The payment clause carries no cash discount (for example: 30 days from invoice date, 2% discount within 10 days).");

    /// <summary>
    /// The agreement has no percentage between 0 and 100 or no days.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SkontoInvalid() =>
        new(SkontoTermsInvalid, "The cash discount needs a percentage between 0 and 100 and the days within which it applies.");

    /// <summary>
    /// The item is not part of the payment run.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException RunItemMissing() =>
        new(RunItemNotFound, "The item is not part of the payment run.", parameters: null);

    /// <summary>
    /// A credit note offset cannot be removed on its own.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CreditRowNotRemovable() =>
        new(CreditNoteRowNotRemovable, "A credit note offset cannot be removed on its own: remove the invoice it is offset against.");

    private static Dictionary<string, object?> Parameters(string name, string value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
