// <copyright file="ProcurementTierSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// Feeds the approval nodes of the procurement workflows from the procurement approval matrices.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="orderPlanner">The planner of the orders.</param>
/// <param name="invoicePlanner">The planner of the invoices.</param>
/// <param name="approvers">The approvers.</param>
public sealed class ProcurementTierSource(
    IRepository<PurchaseOrder> orders,
    IRepository<PassiveInvoice> invoices,
    PurchaseOrderApprovalPlanner orderPlanner,
    InvoiceApprovalPlanner invoicePlanner,
    ProcurementApprovers approvers) : IWorkflowTierSource
{
    /// <inheritdoc/>
    public bool Handles(string subjectType, WorkflowNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return string.Equals(node.NodeKey, ProcurementWorkflows.MatchNodeKey, StringComparison.Ordinal)
            ? string.Equals(subjectType, ProcurementWorkflows.MatchSubject, StringComparison.Ordinal)
            : string.Equals(node.NodeKey, ProcurementWorkflows.MatrixNodeKey, StringComparison.Ordinal) && IsDocument(subjectType);
    }

    /// <inheritdoc/>
    public Task<WorkflowMatrixResult> PlanAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return PlanCoreAsync(instance, cancellationToken);
    }

    private static bool IsDocument(string subjectType) =>
        string.Equals(subjectType, ProcurementWorkflows.OrderSubject, StringComparison.Ordinal)
        || string.Equals(subjectType, ProcurementWorkflows.InvoiceSubject, StringComparison.Ordinal);

    private async Task<WorkflowMatrixResult> PlanCoreAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var levels = await LevelsAsync(instance, cancellationToken).ConfigureAwait(false);
        List<Guid> excluded = [instance.InitiatorUserId, .. WorkflowMakers.Read(instance.ContextSnapshotJson)];
        var tiers = await approvers.TiersAsync(levels, excluded, cancellationToken).ConfigureAwait(false);
        return new WorkflowMatrixResult(Matrix: null, tiers, UsedDefault: false, UsedFallback: false, AutoApproved: tiers.Count == 0);
    }

    private async Task<IReadOnlyList<ApprovalLevel>> LevelsAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        switch (instance.ApprovableType)
        {
            case ProcurementWorkflows.OrderSubject:
                var order = await orders.GetByIdAsync(instance.ApprovableId, cancellationToken).ConfigureAwait(false);
                return order is null ? [] : await orderPlanner.PlanAsync(order, cancellationToken).ConfigureAwait(false);
            case ProcurementWorkflows.InvoiceSubject:
                var invoice = await invoices.GetByIdAsync(instance.ApprovableId, cancellationToken).ConfigureAwait(false);
                return invoice is null ? [] : await invoicePlanner.PlanAsync(invoice, invoice.CostCenterId, cancellationToken).ConfigureAwait(false);
            default:
                return [new ApprovalLevel(1, WorkflowMatrixApproverTypes.Role, TenantRoles.Admin)];
        }
    }
}
