// <copyright file="ThreeWayMatchWorkflowOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// Applies the end of a discrepancy workflow (Laravel "WorkflowApprovalProcurementListener"): an approved variance releases
/// the supplier invoice, a rejected one keeps it blocked.
/// </summary>
/// <param name="logs">The match logs.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="definitions">The workflow definitions.</param>
/// <param name="holds">The hold gateway of the supplier ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class ThreeWayMatchWorkflowOutcome(
    IRepository<ThreeWayMatchLog> logs,
    IRepository<PassiveInvoice> invoices,
    IRepository<WorkflowDefinition> definitions,
    IInvoiceHoldGateway holds,
    IDateTimeProvider clock) : IWorkflowOutcomeHandler
{
    /// <summary>The reason recorded on a variance approved through a workflow.</summary>
    public const string ApprovalReason = "Approved through workflow";

    /// <inheritdoc/>
    public string SubjectType => ProcurementWorkflows.MatchSubject;

    /// <inheritdoc/>
    public Task<bool> ApplyAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return ApplyCoreAsync(instance, actorId, cancellationToken);
    }

    private async Task<bool> ApplyCoreAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken)
    {
        // Only the discrepancy workflow decides a variance: any other definition on a log has no say.
        var definition = await definitions.GetByIdAsync(instance.WorkflowDefinitionId, cancellationToken).ConfigureAwait(false);
        var log = await logs.GetByIdAsync(instance.ApprovableId, cancellationToken).ConfigureAwait(false);
        if (log is null
            || !string.Equals(definition?.Code, ProcurementWorkflows.MatchCode, StringComparison.Ordinal)
            || !ThreeWayMatchStatuses.Approvable.Contains(log.MatchStatus, StringComparer.Ordinal))
        {
            return false;
        }

        if (string.Equals(instance.Status, WorkflowInstanceStatuses.Approved, StringComparison.Ordinal))
        {
            log.ApproveVariance(actorId, ApprovalReason, clock.UtcNow);
            await ReleaseAsync(log, cancellationToken).ConfigureAwait(false);
        }
        else if (string.Equals(instance.Status, WorkflowInstanceStatuses.Rejected, StringComparison.Ordinal))
        {
            log.RejectVariance(actorId, clock.UtcNow);
        }
        else
        {
            return false;
        }

        logs.Update(log);
        return false;
    }

    private async Task ReleaseAsync(ThreeWayMatchLog log, CancellationToken cancellationToken)
    {
        // A later match of the same invoice overrules this one.
        var invoiceId = log.PassiveInvoiceId;
        var evaluatedAt = log.EvaluatedAt;
        if (await logs.AnyAsync(l => l.PassiveInvoiceId == invoiceId && l.EvaluatedAt > evaluatedAt, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not null)
        {
            invoice.ReleaseMatchBlock(ThreeWayMatchStatuses.OverrideApproved);
            invoices.Update(invoice);
        }

        _ = await holds.ReleaseAsync(invoiceId, ThreeWayMatchStatuses.OverrideApproved, cancellationToken).ConfigureAwait(false);
    }
}
