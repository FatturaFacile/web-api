// <copyright file="SupplierInvoiceApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// The approval state of a supplier invoice (Laravel "InvoiceApprovalResource").
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="ApprovalStatus">The approval status.</param>
/// <param name="IsPaymentBlocked">Whether the approval status blocks the payment.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="WorkflowInstanceId">The workflow instance.</param>
/// <param name="DecidedAt">When the approval was decided.</param>
/// <param name="Steps">The steps the approval goes through.</param>
public sealed record SupplierInvoiceApprovalDto(
    Guid InvoiceId,
    string ApprovalStatus,
    bool IsPaymentBlocked,
    Guid? CostCenterId,
    Guid? WorkflowInstanceId,
    DateTime? DecidedAt,
    IReadOnlyList<SupplierInvoiceApprovalStepDto> Steps);
