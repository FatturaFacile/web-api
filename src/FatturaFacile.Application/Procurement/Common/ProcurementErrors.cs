// <copyright file="ProcurementErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// The errors of the procurement slices: stable codes (translated under "problems.*") with their English messages.
/// </summary>
public static class ProcurementErrors
{
    /// <summary>
    /// The code of a supplier that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string SupplierNotFound = "supplier_not_found";

    /// <summary>
    /// The code of a supplier that a workflow locked against changes.
    /// </summary>
    public const string SupplierLocked = "supplier_locked";

    /// <summary>
    /// The code of a catalogue entry that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string CatalogNotFound = "supplier_catalog_not_found";

    /// <summary>
    /// The code of a supplier contract that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string ContractNotFound = "supplier_contract_not_found";

    /// <summary>
    /// The code of a supplier contract that a workflow locked against changes.
    /// </summary>
    public const string ContractLocked = "supplier_contract_locked";

    /// <summary>
    /// The code of an approval matrix that does not exist (or belongs to another tenant).
    /// </summary>
    public const string ApprovalMatrixNotFound = "approval_matrix_not_found";

    /// <summary>
    /// The code of a purchase order that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string PurchaseOrderNotFound = "purchase_order_not_found";

    /// <summary>
    /// The code of a purchase order that cannot be changed because it is not an unlocked draft.
    /// </summary>
    public const string PurchaseOrderNotEditable = "purchase_order_not_editable";

    /// <summary>
    /// The code of a purchase order that cannot be submitted because it is not an unlocked draft.
    /// </summary>
    public const string PurchaseOrderNotSubmittable = "purchase_order_not_submittable";

    /// <summary>
    /// The code of a purchase order that waits for no approval.
    /// </summary>
    public const string PurchaseOrderNotApprovable = "purchase_order_not_approvable";

    /// <summary>
    /// The code of an approval refused by the four-eyes rule.
    /// </summary>
    public const string PurchaseOrderFourEyes = "purchase_order_four_eyes_violation";

    /// <summary>
    /// The code of a purchase order that waits for no decision to be rejected.
    /// </summary>
    public const string PurchaseOrderNotRejectable = "purchase_order_not_rejectable";

    /// <summary>
    /// The code of a purchase order that its status does not allow to cancel.
    /// </summary>
    public const string PurchaseOrderNotCancellable = "purchase_order_not_cancellable";

    /// <summary>
    /// The code of a supplier confirmation that does not exist for the order.
    /// </summary>
    public const string PurchaseOrderConfirmationNotFound = "purchase_order_confirmation_not_found";

    /// <summary>
    /// The code of a goods receipt that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string PurchaseReceiptNotFound = "purchase_receipt_not_found";

    /// <summary>
    /// The code of a supplier qualification document that does not exist (or belongs to another tenant).
    /// </summary>
    public const string SupplierDocumentNotFound = "supplier_document_not_found";

    /// <summary>
    /// The code of a purchase suggestion that does not exist (or belongs to another tenant).
    /// </summary>
    public const string PurchaseSuggestionNotFound = "purchase_suggestion_not_found";

    /// <summary>
    /// The code of a document that the document flow cannot find.
    /// </summary>
    public const string DocumentFlowNotFound = "document_flow_not_found";

    /// <summary>
    /// The field of the rule violations that name no field (Laravel "ProcurementRuleViolation" default).
    /// </summary>
    public const string GeneralField = "procurement";

    /// <summary>
    /// The code of a purchase return that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string PurchaseReturnNotFound = "purchase_return_not_found";

    /// <summary>
    /// The code of a purchase order that its status does not allow to close.
    /// </summary>
    public const string PurchaseOrderNotClosable = "purchase_order_not_closable";

    /// <summary>
    /// The code of a purchase order that is not closed and cannot be reopened.
    /// </summary>
    public const string PurchaseOrderNotReopenable = "purchase_order_not_reopenable";

    /// <summary>
    /// The code of a purchase order that cannot be sent to the supplier in its status.
    /// </summary>
    public const string PurchaseOrderNotDispatchable = "purchase_order_not_dispatchable";

    /// <summary>
    /// The code of a purchase order that the supplier cannot confirm in its status.
    /// </summary>
    public const string PurchaseOrderNotConfirmable = "purchase_order_not_confirmable";

    /// <summary>
    /// The code of a purchase order that no longer accepts the review of a confirmation.
    /// </summary>
    public const string PurchaseOrderNotReviewable = "purchase_order_not_reviewable";

    /// <summary>
    /// The code of a purchase order that cannot be reminded in its status.
    /// </summary>
    public const string PurchaseOrderNotRemindable = "purchase_order_not_remindable";

    /// <summary>
    /// The code of goods that cannot be received on the order by this user or in its status.
    /// </summary>
    public const string PurchaseOrderNotReceivable = "purchase_order_not_receivable";

    /// <summary>
    /// The message of an approver user who is not a member of the tenant.
    /// </summary>
    public const string ApproverNotMemberMessage = "This user is not a member of the company.";

    /// <summary>
    /// The field of the qualification status in a validation error.
    /// </summary>
    public const string QualificationStatusField = "qualification_status";

    /// <summary>
    /// Builds the error of a supplier that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException SupplierMissing() =>
        new(SupplierNotFound, "The supplier does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a supplier that is locked.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException SupplierIsLocked() =>
        new(SupplierLocked, "The supplier is locked by a workflow and cannot be changed.");

    /// <summary>
    /// Builds the error of a catalogue entry that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException CatalogMissing() =>
        new(CatalogNotFound, "The supplier catalogue entry does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a supplier contract that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException ContractMissing() =>
        new(ContractNotFound, "The supplier contract does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a supplier contract that is locked.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException ContractIsLocked() =>
        new(ContractLocked, "The supplier contract is locked by a workflow and cannot be changed.");

    /// <summary>
    /// Builds the error of an approval matrix that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException ApprovalMatrixMissing() =>
        new(ApprovalMatrixNotFound, "The approval matrix does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a purchase order that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException PurchaseOrderMissing() =>
        new(PurchaseOrderNotFound, "The purchase order does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a purchase order that is not an unlocked draft (Laravel policy "update" and "delete").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotEditable() =>
        new(PurchaseOrderNotEditable, "Only a draft purchase order that no approval locks can be changed.");

    /// <summary>
    /// Builds the error of a purchase order that cannot be submitted for approval (Laravel policy "submitApproval").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotSubmittable() =>
        new(PurchaseOrderNotSubmittable, "Only a draft purchase order that no approval locks can be submitted for approval.");

    /// <summary>
    /// Builds the error of a purchase order that waits for no approval (Laravel policy "approve").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotApprovable() =>
        new(PurchaseOrderNotApprovable, "Only a purchase order that waits for approval can be approved.");

    /// <summary>
    /// Builds the error of an approval by the creator of the order (the four-eyes rule).
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderFourEyesViolated() =>
        new(PurchaseOrderFourEyes, "Four-eyes rule: the creator of a purchase order cannot approve it.");

    /// <summary>
    /// Builds the error of a purchase order that waits for no decision (Laravel policy "reject").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotRejectable() =>
        new(PurchaseOrderNotRejectable, "Only a purchase order that waits for approval can be rejected.");

    /// <summary>
    /// Builds the error of a purchase order that cannot be cancelled in its status (Laravel policy "cancel").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotCancellable() =>
        new(PurchaseOrderNotCancellable, "The purchase order cannot be cancelled in its current status.");

    /// <summary>
    /// Builds the error of a supplier confirmation that does not exist for the order.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException ConfirmationMissing() =>
        new(PurchaseOrderConfirmationNotFound, "The supplier confirmation does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a goods receipt that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException PurchaseReceiptMissing() =>
        new(PurchaseReceiptNotFound, "The goods receipt does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a supplier qualification document that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException SupplierDocumentMissing() =>
        new(SupplierDocumentNotFound, "The supplier document does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a purchase suggestion that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException PurchaseSuggestionMissing() =>
        new(PurchaseSuggestionNotFound, "The purchase suggestion does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a document that the document flow cannot find.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException DocumentFlowMissing() =>
        new(DocumentFlowNotFound, "Document not found for the document flow.", parameters: null);

    /// <summary>
    /// Builds the error of a purchase return that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException PurchaseReturnMissing() =>
        new(PurchaseReturnNotFound, "The purchase return does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a purchase order that its status does not allow to close (Laravel policy "close").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotClosable() =>
        new(PurchaseOrderNotClosable, "The purchase order cannot be closed in its current status.");

    /// <summary>
    /// Builds the error of a purchase order that is not closed (Laravel policy "reopen").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotReopenable() =>
        new(PurchaseOrderNotReopenable, "Only a closed purchase order can be reopened.");

    /// <summary>
    /// Builds the error of a purchase order that cannot be sent to the supplier in its status (Laravel policy "dispatch").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotDispatchable() =>
        new(PurchaseOrderNotDispatchable, "The purchase order cannot be sent to the supplier in its current status.");

    /// <summary>
    /// Builds the error of a purchase order that the supplier cannot confirm in its status (Laravel policy "confirm").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotConfirmable() =>
        new(PurchaseOrderNotConfirmable, "The supplier cannot confirm the purchase order in its current status.");

    /// <summary>
    /// Builds the error of a purchase order that no longer accepts the review of a confirmation (Laravel policy "reviewConfirmation").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotReviewable() =>
        new(PurchaseOrderNotReviewable, "The purchase order no longer accepts the review of a supplier confirmation.");

    /// <summary>
    /// Builds the error of a purchase order that cannot be reminded in its status (Laravel policy "remind").
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotRemindable() =>
        new(PurchaseOrderNotRemindable, "The supplier cannot be reminded of the purchase order in its current status.");

    /// <summary>
    /// Builds the error of goods that cannot be received by this user or in the status of the order (Laravel policy
    /// "receive": the creator of the order cannot receive its goods).
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException PurchaseOrderIsNotReceivable() =>
        new(PurchaseOrderNotReceivable, "Goods cannot be received on this purchase order by this user or in its current status.");

    /// <summary>
    /// Builds a business rule violation reported on a field (Laravel "ProcurementRuleViolation").
    /// </summary>
    /// <param name="field">The field of the request the rule concerns.</param>
    /// <param name="message">The English message.</param>
    /// <returns>The error (422 on the field).</returns>
    public static RequestValidationException RuleViolation(string field, string message) =>
        RequestValidationException.ForField(field, message);

    /// <summary>
    /// Builds the error of a qualification that is refused because a mandatory document expired.
    /// </summary>
    /// <returns>The error (422 on the qualification status).</returns>
    public static RequestValidationException MandatoryDocumentExpired() =>
        RequestValidationException.ForField(QualificationStatusField, "A mandatory qualification document is expired: renew it before qualifying the supplier.");
}
