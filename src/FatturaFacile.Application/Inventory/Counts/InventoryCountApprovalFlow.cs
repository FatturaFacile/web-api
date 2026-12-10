// <copyright file="InventoryCountApprovalFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The multi-level approval of the differences of a count (the legacy "InventoryCountService::approveLevel" and "rejectLevel"): level 1
/// is the warehouse manager, level 2 the finance approver, who waits for level 1. With segregation of duties the submitter cannot
/// approve and each level needs a different person. The last approval posts the stock movements and reconciles the session.
/// </summary>
/// <param name="sessions">The count sessions.</param>
/// <param name="adjustments">The adjustments.</param>
/// <param name="adjustmentLines">The adjustment lines.</param>
/// <param name="approvals">The approval levels.</param>
/// <param name="poster">The stock poster of the adjustments.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
public sealed class InventoryCountApprovalFlow(
    IRepository<InventoryCountSession> sessions,
    IRepository<InventoryAdjustment> adjustments,
    IRepository<InventoryAdjustmentLine> adjustmentLines,
    IRepository<InventoryCountApproval> approvals,
    InventoryAdjustmentPoster poster,
    InventoryCountAudit audit,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Approves one level of the differences of a session.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="level">The level (1 or 2).</param>
    /// <param name="policy">The counting policy.</param>
    /// <param name="decision">Who decides and the notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the level is approved (and the differences posted, for the last level).</returns>
    public Task ApproveAsync(InventoryCountSession session, int level, InventoryCountPolicy policy, CountDecision decision, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(decision);
        return ApproveCoreAsync(session, level, policy, decision, cancellationToken);
    }

    /// <summary>
    /// Rejects one level: nothing is posted, the adjustment is rejected and the session goes back in progress (still frozen when it
    /// froze stock) to be recounted and submitted again.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="level">The level (1 or 2).</param>
    /// <param name="policy">The counting policy.</param>
    /// <param name="decision">Who decides and the reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the level is rejected.</returns>
    public Task RejectAsync(InventoryCountSession session, int level, InventoryCountPolicy policy, CountDecision decision, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(decision);
        return RejectCoreAsync(session, level, policy, decision, cancellationToken);
    }

    private static Dictionary<string, object?> Payload(params (string Key, object? Value)[] items) =>
        items.ToDictionary(item => item.Key, item => item.Value, StringComparer.Ordinal);

    private async Task ApproveCoreAsync(InventoryCountSession session, int level, InventoryCountPolicy policy, CountDecision decision, CancellationToken cancellationToken)
    {
        var (adjustment, levels, approval) = await PendingAsync(session, level, policy, decision.UserId, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        approval.Approve(decision.UserId, now, decision.Text);
        approvals.Update(approval);
        await audit.RecordAsync(session.Id, InventoryCountEvent.LevelApproved, decision.UserId, Payload(("level", level), ("notes", decision.Text)), lineId: null, cancellationToken).ConfigureAwait(false);
        if (levels.Any(l => l.Id != approval.Id && string.Equals(l.Status, InventoryCountApproval.Pending, StringComparison.Ordinal)))
        {
            return;
        }

        var lines = await adjustmentLines.ListAsync(l => l.InventoryAdjustmentId == adjustment.Id, cancellationToken).ConfigureAwait(false);
        adjustment.Approve(decision.UserId, now);
        adjustments.Update(adjustment);
        await poster.PostAsync(adjustment, lines, decision.UserId, cancellationToken).ConfigureAwait(false);
        session.Reconcile(decision.UserId, now);
        sessions.Update(session);
        await audit.RecordAsync(session.Id, InventoryCountEvent.DifferencesPosted, decision.UserId, Payload(("adjustment_id", adjustment.Id)), lineId: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task RejectCoreAsync(InventoryCountSession session, int level, InventoryCountPolicy policy, CountDecision decision, CancellationToken cancellationToken)
    {
        var (adjustment, levels, approval) = await PendingAsync(session, level, policy, decision.UserId, cancellationToken).ConfigureAwait(false);
        approval.Reject(decision.UserId, clock.UtcNow, decision.Text ?? string.Empty);
        approvals.Update(approval);
        foreach (var other in levels.Where(l => l.Id != approval.Id && string.Equals(l.Status, InventoryCountApproval.Pending, StringComparison.Ordinal)))
        {
            other.Cancel();
            approvals.Update(other);
        }

        adjustment.Reject();
        adjustments.Update(adjustment);
        session.ReturnToCounting();
        sessions.Update(session);
        await audit.RecordAsync(session.Id, InventoryCountEvent.LevelRejected, decision.UserId, Payload(("level", level), ("reason", decision.Text), ("adjustment_id", adjustment.Id)), lineId: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<(InventoryAdjustment Adjustment, IReadOnlyList<InventoryCountApproval> Levels, InventoryCountApproval Approval)> PendingAsync(
        InventoryCountSession session,
        int level,
        InventoryCountPolicy policy,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        if (!string.Equals(session.Status, InventoryCountSession.PendingApproval, StringComparison.Ordinal)
            || !string.Equals(session.ApprovalMode, InventoryCountPolicy.ModeMultiLevel, StringComparison.Ordinal)
            || session.InventoryAdjustmentId is not { } adjustmentId)
        {
            throw InventoryCountErrors.NotWaiting();
        }

        var adjustment = await adjustments.GetByIdAsync(adjustmentId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(InventoryAdjustment), adjustmentId);
        var levels = await approvals.ListAsync(a => a.InventoryAdjustmentId == adjustmentId, cancellationToken).ConfigureAwait(false);
        var approval = levels.FirstOrDefault(a => a.Level == level) ?? throw InventoryCountErrors.UnneededLevel(level);
        if (!string.Equals(approval.Status, InventoryCountApproval.Pending, StringComparison.Ordinal))
        {
            throw InventoryCountErrors.AlreadyDecided(level, approval.Status);
        }

        if (level > 1 && !levels.Any(a => a.Level == level - 1 && string.Equals(a.Status, InventoryCountApproval.Approved, StringComparison.Ordinal)))
        {
            throw InventoryCountErrors.LowerLevelFirst();
        }

        if (policy.EnforceSegregationOfDuties && userId is not null)
        {
            if (adjustment.CreatedByUserId == userId)
            {
                throw InventoryCountErrors.SubmitterApproving();
            }

            if (levels.Any(a => a.Level != level && a.DecidedBy == userId))
            {
                throw InventoryCountErrors.SamePersonTwice();
            }
        }

        return (adjustment, levels, approval);
    }
}
