// <copyright file="ProcurementWorkflows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// The workflow codes, subject types and node keys of the procurement approvals (Laravel "ProcurementApprovalService",
/// "PassiveInvoiceApprovalService" and "EscalateWorkflowOnThreeWayMatchFailedListener").
/// </summary>
public static class ProcurementWorkflows
{
    /// <summary>The workflow of a purchase order with matrix levels.</summary>
    public const string OrderCode = "PROCUREMENT_PO_MATRIX_APPROVAL";

    /// <summary>The workflow of a supplier invoice.</summary>
    public const string InvoiceCode = "PASSIVE_INVOICE_APPROVAL";

    /// <summary>The workflow of a three-way match discrepancy.</summary>
    public const string MatchCode = "THREE_WAY_MATCH_DISCREPANCY_APPROVAL";

    /// <summary>The subject type of a purchase order.</summary>
    public const string OrderSubject = "purchase_order";

    /// <summary>The subject type of a supplier invoice.</summary>
    public const string InvoiceSubject = "passive_invoice";

    /// <summary>The subject type of a three-way match log.</summary>
    public const string MatchSubject = "three_way_match";

    /// <summary>The key of an approval node fed by the procurement approval matrices.</summary>
    public const string MatrixNodeKey = "procurement_matrix_approval";

    /// <summary>The key of the approval node of a discrepancy: an administrator, else the owner.</summary>
    public const string MatchNodeKey = "procurement_match_approval";

    /// <summary>The closing reason of an instance the requester rejected.</summary>
    public const string RejectedByRequester = "rejected_by_requester";
}
