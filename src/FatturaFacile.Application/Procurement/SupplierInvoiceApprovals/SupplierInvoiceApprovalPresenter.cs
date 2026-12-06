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
    /// <param name="steps">The levels the approval goes through (only while it is running).</param>
    /// <returns>The resource.</returns>
    public static SupplierInvoiceApprovalDto Map(PassiveInvoice invoice, IReadOnlyList<InvoiceApprovalStep> steps)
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
            [
                .. steps.OrderBy(step => step.TierLevel).Select(step => new SupplierInvoiceApprovalStepDto(
                    Id: null,
                    step.TierLevel,
                    string.Equals(step.ApproverType, ApproverTypes.Role, StringComparison.Ordinal) ? step.ApproverValue : null,
                    string.Equals(step.ApproverType, ApproverTypes.User, StringComparison.Ordinal) ? step.ApproverValue : null,
                    PendingStep)),
            ]);
    }
}
