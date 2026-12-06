// <copyright file="PassiveInvoiceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// The vocabularies of a received supplier document ("passive_invoices"): the payment status, the approval status that can
/// block the payment, the document type of a supplier credit note and the sources of a cost account.
/// </summary>
public static class PassiveInvoiceStatuses
{
    /// <summary>
    /// Nothing was paid.
    /// </summary>
    public const string Unpaid = "unpaid";

    /// <summary>
    /// Part of the amount due was paid.
    /// </summary>
    public const string PartiallyPaid = "partially_paid";

    /// <summary>
    /// The whole amount due was paid.
    /// </summary>
    public const string Paid = "paid";

    /// <summary>
    /// The document needs no approval.
    /// </summary>
    public const string ApprovalNotRequired = "not_required";

    /// <summary>
    /// The document waits for a submission to the approval workflow.
    /// </summary>
    public const string ApprovalPending = "pending";

    /// <summary>
    /// The document is in the approval workflow.
    /// </summary>
    public const string ApprovalInApproval = "in_approval";

    /// <summary>
    /// The document was approved.
    /// </summary>
    public const string ApprovalApproved = "approved";

    /// <summary>
    /// The document was refused.
    /// </summary>
    public const string ApprovalRejected = "rejected";

    /// <summary>
    /// The document does not match the purchase order and the goods received (three-way match beyond tolerance).
    /// </summary>
    public const string ApprovalMatchBlocked = "match_blocked";

    /// <summary>
    /// The FatturaPA document type of a supplier credit note.
    /// </summary>
    public const string CreditNoteDocumentType = "TD04";

    /// <summary>
    /// The FatturaPA document type of a plain supplier invoice.
    /// </summary>
    public const string InvoiceDocumentType = "TD01";

    /// <summary>
    /// The source of a cost account assigned by a supplier cost rule.
    /// </summary>
    public const string CostSourceRule = "rule";

    /// <summary>
    /// The source of a cost account chosen by a user.
    /// </summary>
    public const string CostSourceManual = "manual";

    /// <summary>
    /// Gets the approval statuses in which the document cannot be paid.
    /// </summary>
    public static IReadOnlyList<string> PaymentBlocking { get; } = [ApprovalPending, ApprovalInApproval, ApprovalRejected, ApprovalMatchBlocked];
}
