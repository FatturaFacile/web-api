// <copyright file="PayableItemHolds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The disputes and administrative blocks of the supplier open items (Laravel "OpenItemService::hold" and "release"): the rule
/// shared by the two contracts that expose it. Nothing is saved: the caller saves with its unit of work.
/// </summary>
/// <param name="reader">The item reader.</param>
/// <param name="log">The audit history of the items.</param>
/// <param name="runItems">The rows of the payment runs.</param>
/// <param name="runs">The payment runs.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class PayableItemHolds(
    PayableItemReader reader,
    PayableEventLog log,
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayablePaymentRun> runs,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Puts an item in dispute or under administrative block: it leaves every payment proposal until it is released.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="dispute"><see langword="true"/> for a dispute, <see langword="false"/> for an administrative block.</param>
    /// <param name="reason">The audited reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked item, on hold.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The item does not exist for the tenant.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The item is already held or settled.</exception>
    public async Task<PayableOpenItem> HoldAsync(Guid itemId, bool dispute, string reason, CancellationToken cancellationToken)
    {
        // The balance may have changed outside the module (a bank reconciliation): refresh it before testing it.
        var item = await reader.FindItemAsync(itemId, cancellationToken).ConfigureAwait(false);
        if (item.IsHeld)
        {
            throw PayableErrors.AlreadyHeld(item.Status);
        }

        if (string.Equals(item.Status, PayableItemStatuses.Paid, StringComparison.Ordinal) || !item.HasOpenBalance)
        {
            throw PayableErrors.Settled();
        }

        var hold = dispute ? PayableItemStatuses.Disputed : PayableItemStatuses.Blocked;
        var from = item.Status;
        item.PutOnHold(hold, reason, clock.UtcNow, currentUser.UserId);
        await log.RecordAsync(item, dispute ? PayableOpenItemEvent.Disputed : PayableOpenItemEvent.Blocked, from, hold, reason, currentUser.UserId, context: null, cancellationToken).ConfigureAwait(false);
        return item;
    }

    /// <summary>
    /// Lifts a dispute or a block with an audited reason. The item goes back to the run it was in, or to open.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="reason">The audited reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked item, released.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The item does not exist for the tenant.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The item is not held.</exception>
    public async Task<PayableOpenItem> ReleaseAsync(Guid itemId, string? reason, CancellationToken cancellationToken)
    {
        var item = await reader.FindItemAsync(itemId, cancellationToken).ConfigureAwait(false);
        if (!item.IsHeld)
        {
            throw PayableErrors.NotHeld();
        }

        var from = item.Status;
        var to = await StatusAfterReleaseAsync(item, cancellationToken).ConfigureAwait(false);
        item.ReleaseHold(to);
        var context = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["held_reason"] = string.Equals(from, PayableItemStatuses.Disputed, StringComparison.Ordinal) ? "dispute" : "administrative_block",
        };
        await log.RecordAsync(item, PayableOpenItemEvent.Released, from, to, reason, currentUser.UserId, context, cancellationToken).ConfigureAwait(false);
        return item;
    }

    private async Task<string> StatusAfterReleaseAsync(PayableOpenItem item, CancellationToken cancellationToken)
    {
        var before = PayableItemStatuses.IsReserved(item.StatusBeforeHold) ? item.StatusBeforeHold! : PayableItemStatuses.Open;
        if (!PayableItemStatuses.IsReserved(before))
        {
            return PayableItemStatuses.Open;
        }

        var itemId = item.Id;
        var runIds = (await runItems.ListAsync(r => r.OpenItemId == itemId, cancellationToken).ConfigureAwait(false)).Select(r => r.PaymentRunId).ToList();
        var inActiveRun = (await runs.ListAsync(r => runIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).Any(r => PaymentRunStatuses.IsActive(r.Status));
        return inActiveRun ? before : PayableItemStatuses.Open;
    }
}
