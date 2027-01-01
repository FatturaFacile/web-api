// <copyright file="SupplierInvoiceApprovalPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Maps the approval state of an invoice to its resource.
/// </summary>
public static class SupplierInvoiceApprovalPresenter
{
    /// <summary>
    /// The status of a step that waits for its approver.
    /// </summary>
    public const string PendingStep = "pending";

    /// <summary>
    /// Maps the approval of an invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="steps">The steps of the approval.</param>
    /// <returns>The resource.</returns>
    public static SupplierInvoiceApprovalDto Map(PassiveInvoice invoice, IReadOnlyList<SupplierInvoiceApprovalStepDto> steps)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(steps);
        return new SupplierInvoiceApprovalDto(
            invoice.Id,
            invoice.ApprovalStatus,
            invoice.IsPaymentBlocked,
            invoice.CostCenterId,
            invoice.ApprovalWorkflowInstanceId,
            invoice.ApprovalDecidedAt,
            steps);
    }

    /// <summary>
    /// Maps a level that has no step yet.
    /// </summary>
    /// <param name="level">The level.</param>
    /// <param name="approverType">"role" or "user".</param>
    /// <param name="approverValue">The role or the user.</param>
    /// <returns>The pending step.</returns>
    public static SupplierInvoiceApprovalStepDto Step(int level, string approverType, string approverValue) => new(
        Id: null,
        level,
        string.Equals(approverType, ApproverTypes.Role, StringComparison.Ordinal) ? approverValue : null,
        string.Equals(approverType, ApproverTypes.User, StringComparison.Ordinal) ? approverValue : null,
        PendingStep);
}
