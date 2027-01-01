// <copyright file="SupplierInvoiceApprovalReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Reads the approval of an invoice: the steps of its workflow instance, with the levels not opened yet as pending. An
/// invoice left "in_approval" without an instance shows the planned levels.
/// </summary>
/// <param name="steps">The workflow steps.</param>
/// <param name="planner">The approval planner.</param>
public sealed class SupplierInvoiceApprovalReader(IRepository<WorkflowInstanceStep> steps, InvoiceApprovalPlanner planner)
{
    /// <summary>
    /// Reads the approval of an invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<SupplierInvoiceApprovalDto> ReadAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return ReadCoreAsync(invoice, cancellationToken);
    }

    private static IEnumerable<SupplierInvoiceApprovalStepDto> Later(IReadOnlyList<WorkflowInstanceStep> found)
    {
        var pending = found
            .FirstOrDefault(s => string.Equals(s.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal) && s.PendingTiersJson is not null);
        var tiers = pending is null ? [] : JsonSerializer.Deserialize<List<WorkflowMatrixTier>>(pending.PendingTiersJson!) ?? [];
        return tiers.Select(t => SupplierInvoiceApprovalPresenter.Step(t.TierLevel, t.ApproverType, t.ApproverValue));
    }

    private async Task<SupplierInvoiceApprovalDto> ReadCoreAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        var running = string.Equals(invoice.ApprovalStatus, PassiveInvoiceStatuses.ApprovalInApproval, StringComparison.Ordinal);
        if (invoice.ApprovalWorkflowInstanceId is { } instanceId
            && invoice.ApprovalStatus is not (PassiveInvoiceStatuses.ApprovalPending or PassiveInvoiceStatuses.ApprovalNotRequired))
        {
            var found = await steps.ListAsync(s => s.WorkflowInstanceId == instanceId, cancellationToken).ConfigureAwait(false);
            return SupplierInvoiceApprovalPresenter.Map(
                invoice,
                [
                    .. found
                        .OrderBy(s => s.Activation)
                        .ThenBy(s => s.TierLevel)
                        .Select(s => new SupplierInvoiceApprovalStepDto(s.Id, s.TierLevel, s.AssignedRole, s.AssignedUserId?.ToString(), s.Status)),
                    .. Later(found),
                ]);
        }

        var levels = running ? await planner.PlanAsync(invoice, invoice.CostCenterId, cancellationToken).ConfigureAwait(false) : [];
        return SupplierInvoiceApprovalPresenter.Map(
            invoice,
            [.. levels.OrderBy(l => l.TierLevel).Select(l => SupplierInvoiceApprovalPresenter.Step(l.TierLevel, l.ApproverType, l.ApproverValue))]);
    }
}
