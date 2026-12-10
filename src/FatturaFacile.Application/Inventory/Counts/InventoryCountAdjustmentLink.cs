// <copyright file="InventoryCountAdjustmentLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The link between an adjustment and the count that submitted it: the adjustment endpoints decide the single-threshold ("workflow")
/// differences of a count, and the approval levels of a multi-level count are decided only through the count endpoints.
/// </summary>
/// <param name="sessions">The count sessions.</param>
/// <param name="approvals">The approval levels.</param>
/// <param name="audit">The audit trail.</param>
public sealed class InventoryCountAdjustmentLink(IRepository<InventoryCountSession> sessions, IRepository<InventoryCountApproval> approvals, InventoryCountAudit audit)
{
    /// <summary>
    /// Requires that the adjustment is not decided through the approval levels of a count.
    /// </summary>
    /// <param name="adjustmentId">The adjustment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the adjustment may be decided here.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The adjustment has approval levels.</exception>
    public async Task EnsureNotManagedByLevelsAsync(Guid adjustmentId, CancellationToken cancellationToken)
    {
        if (await approvals.AnyAsync(a => a.InventoryAdjustmentId == adjustmentId, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryCountErrors.ManagedByCount();
        }
    }

    /// <summary>
    /// Reconciles the count whose differences the adjustment carries, once the adjustment is approved and posted.
    /// </summary>
    /// <param name="adjustmentId">The adjustment.</param>
    /// <param name="userId">The approver.</param>
    /// <param name="at">When it was approved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the count is reconciled.</returns>
    public async Task ReconcileAsync(Guid adjustmentId, Guid? userId, DateTime at, CancellationToken cancellationToken)
    {
        var waiting = await sessions.ListAsync(s => s.InventoryAdjustmentId == adjustmentId && s.Status == InventoryCountSession.PendingApproval, cancellationToken).ConfigureAwait(false);
        foreach (var session in waiting)
        {
            session.Reconcile(userId, at);
            sessions.Update(session);
            await audit.RecordAsync(
                session.Id,
                InventoryCountEvent.DifferencesPosted,
                userId,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["adjustment_id"] = adjustmentId },
                lineId: null,
                cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Puts the count whose differences the adjustment carries back in progress, once the adjustment is rejected.
    /// </summary>
    /// <param name="adjustmentId">The adjustment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the count is back in progress.</returns>
    public async Task ReopenAsync(Guid adjustmentId, CancellationToken cancellationToken)
    {
        var waiting = await sessions.ListAsync(s => s.InventoryAdjustmentId == adjustmentId && s.Status == InventoryCountSession.PendingApproval, cancellationToken).ConfigureAwait(false);
        foreach (var session in waiting)
        {
            session.ReturnToCounting();
            sessions.Update(session);
        }
    }
}
