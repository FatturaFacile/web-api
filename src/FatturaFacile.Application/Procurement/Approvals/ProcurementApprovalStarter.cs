// <copyright file="ProcurementApprovalStarter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// Starts the workflow of a purchase order or of a supplier invoice that has matrix levels. The preparation runs before
/// the document changes; it refuses an approval nobody could complete.
/// </summary>
/// <param name="approvers">The approvers.</param>
/// <param name="provisioner">The definitions.</param>
/// <param name="starter">Starts the instance.</param>
public sealed class ProcurementApprovalStarter(
    ProcurementApprovers approvers,
    WorkflowDefinitionProvisioner provisioner,
    WorkflowStarter starter)
{
    /// <summary>Checks the levels and gives the definition of a purchase order.</summary>
    /// <param name="levels">The levels.</param>
    /// <param name="submitterId">Who submits.</param>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The definition.</returns>
    public Task<WorkflowDefinition> PrepareAsync(
        IReadOnlyList<ApprovalLevel> levels,
        Guid submitterId,
        PurchaseOrder order,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PrepareOrderAsync(levels, submitterId, order, cancellationToken);
    }

    /// <summary>Checks the levels and gives the definition of a supplier invoice.</summary>
    /// <param name="levels">The levels.</param>
    /// <param name="submitterId">Who submits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The definition.</returns>
    public async Task<WorkflowDefinition> PrepareInvoiceAsync(IReadOnlyList<ApprovalLevel> levels, Guid submitterId, CancellationToken cancellationToken)
    {
        await approvers.EnsureApprovableAsync(levels, submitterId, [], cancellationToken).ConfigureAwait(false);
        return await EnsureAsync(ProcurementWorkflows.InvoiceCode, "Supplier invoice approval", ProcurementWorkflows.InvoiceSubject, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Starts the approval of a purchase order; the order already waits for approval.</summary>
    /// <param name="definition">The definition.</param>
    /// <param name="order">The order.</param>
    /// <param name="submitterId">Who submits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task StartAsync(WorkflowDefinition definition, PurchaseOrder order, Guid submitterId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        var context = Context(order.TotalAmount, order.Currency, order.CostCenterId);
        WorkflowMakers.Write(context, Makers(order, submitterId));
        return StartCoreAsync(definition, order.Id, submitterId, context, order.AttachWorkflow, cancellationToken);
    }

    /// <summary>Starts the approval of a supplier invoice; the invoice is already in approval.</summary>
    /// <param name="definition">The definition.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="submitterId">Who submits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task StartAsync(WorkflowDefinition definition, PassiveInvoice invoice, Guid submitterId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var context = Context(invoice.TotalAmount, invoice.Currency, invoice.CostCenterId);
        return StartCoreAsync(definition, invoice.Id, submitterId, context, invoice.AttachWorkflow, cancellationToken);
    }

    private static Guid[] Makers(PurchaseOrder order, Guid submitterId) =>
        order.CreatedBy is { } creator ? [creator, submitterId] : [submitterId];

    private static JsonObject Context(decimal amount, string currency, Guid? costCenterId) => new()
    {
        ["amount"] = amount,
        ["currency"] = currency,
        ["cost_center_id"] = costCenterId?.ToString(),
    };

    private async Task<WorkflowDefinition> EnsureAsync(string code, string name, string subject, CancellationToken cancellationToken) =>
        (await provisioner.EnsureAsync(code, name, subject, ProcurementWorkflows.MatrixNodeKey, recreate: true, cancellationToken).ConfigureAwait(false))!;

    private async Task StartCoreAsync(
        WorkflowDefinition definition,
        Guid documentId,
        Guid submitterId,
        JsonObject context,
        Action<Guid> attach,
        CancellationToken cancellationToken)
    {
        var instance = await starter.StartAsync(definition, documentId, submitterId, context, attach, cancellationToken).ConfigureAwait(false);
        if (instance.BlockedReason is { } reason)
        {
            throw WorkflowErrors.CannotStart(reason);
        }
    }

    private async Task<WorkflowDefinition> PrepareOrderAsync(
        IReadOnlyList<ApprovalLevel> levels,
        Guid submitterId,
        PurchaseOrder order,
        CancellationToken cancellationToken)
    {
        await approvers.EnsureApprovableAsync(levels, submitterId, Makers(order, submitterId), cancellationToken).ConfigureAwait(false);
        return await EnsureAsync(ProcurementWorkflows.OrderCode, "Purchase order approval by matrix", ProcurementWorkflows.OrderSubject, cancellationToken)
            .ConfigureAwait(false);
    }
}
