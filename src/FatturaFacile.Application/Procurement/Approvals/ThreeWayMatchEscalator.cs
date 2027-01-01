// <copyright file="ThreeWayMatchEscalator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// Hands the discrepancy of a three-way match to a workflow (Laravel "EscalateWorkflowOnThreeWayMatchFailedListener").
/// Without anybody else to decide, or without an active definition, the discrepancy stays for the manual review.
/// </summary>
/// <param name="logs">The match logs.</param>
/// <param name="approvers">The approvers.</param>
/// <param name="provisioner">The definitions.</param>
/// <param name="starter">Starts the instance.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ThreeWayMatchEscalator(
    IRepository<ThreeWayMatchLog> logs,
    ProcurementApprovers approvers,
    WorkflowDefinitionProvisioner provisioner,
    WorkflowStarter starter,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Escalates a saved match log that shows a variance.</summary>
    /// <param name="log">The log.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task EscalateAsync(ThreeWayMatchLog log, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(log);
        var variance = string.Equals(log.MatchStatus, ThreeWayMatchStatuses.PriceVariance, StringComparison.Ordinal)
            || string.Equals(log.MatchStatus, ThreeWayMatchStatuses.QuantityVariance, StringComparison.Ordinal);
        return variance ? EscalateCoreAsync(log, cancellationToken) : Task.CompletedTask;
    }

    private async Task EscalateCoreAsync(ThreeWayMatchLog log, CancellationToken cancellationToken)
    {
        var initiator = currentUser.UserId ?? Guid.Empty;
        try
        {
            await approvers.EnsureApprovableAsync([new ApprovalLevel(1, WorkflowMatrixApproverTypes.Role, TenantRoles.Admin)], initiator, [], cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exceptions.RequestValidationException)
        {
            return;
        }

        var definition = await provisioner
            .EnsureAsync(
                ProcurementWorkflows.MatchCode,
                "Three-way match discrepancy approval",
                ProcurementWorkflows.MatchSubject,
                ProcurementWorkflows.MatchNodeKey,
                recreate: false,
                cancellationToken)
            .ConfigureAwait(false);
        if (definition is null)
        {
            return;
        }

        var context = new JsonObject
        {
            ["amount"] = log.InvoiceTotalAmount,
            ["purchase_order_id"] = log.PurchaseOrderId.ToString(),
            ["po_amount"] = log.PoTotalAmount,
            ["variance_amount"] = log.VarianceAmount,
            ["variance_percentage"] = log.VariancePercentage.ToString(CultureInfo.InvariantCulture),
        };
        var instance = await starter.StartAsync(definition, log.Id, initiator, context, _ => { }, cancellationToken).ConfigureAwait(false);
        if (instance.BlockedReason is { } reason)
        {
            instance.Status = WorkflowInstanceStatuses.Cancelled;
            instance.ClosingReason = reason;
            instance.CompletedAt = clock.UtcNow;
        }
        else if (string.Equals(instance.Status, WorkflowInstanceStatuses.Pending, StringComparison.Ordinal))
        {
            log.Escalate();
            logs.Update(log);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
