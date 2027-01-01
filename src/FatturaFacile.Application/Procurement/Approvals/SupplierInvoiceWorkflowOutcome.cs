// <copyright file="SupplierInvoiceWorkflowOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// Applies the end of an approval workflow to its supplier invoice: approved or rejected, or back to "pending" when the
/// approval was cancelled or ran out of time.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierInvoiceWorkflowOutcome(IRepository<PassiveInvoice> invoices, IDateTimeProvider clock) : IWorkflowOutcomeHandler
{
    /// <inheritdoc/>
    public string SubjectType => ProcurementWorkflows.InvoiceSubject;

    /// <inheritdoc/>
    public Task<bool> ApplyAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return ApplyCoreAsync(instance, cancellationToken);
    }

    private async Task<bool> ApplyCoreAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(instance.ApprovableId, cancellationToken).ConfigureAwait(false);
        if (invoice is null || invoice.ApprovalWorkflowInstanceId != instance.Id)
        {
            return false;
        }

        switch (instance.Status)
        {
            case WorkflowInstanceStatuses.Approved:
                invoice.DecideApproval(approved: true, clock.UtcNow);
                break;
            case WorkflowInstanceStatuses.Rejected:
                invoice.DecideApproval(approved: false, clock.UtcNow);
                break;
            default:
                invoice.ResetApproval();
                break;
        }

        invoices.Update(invoice);
        return false;
    }
}
