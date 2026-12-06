// <copyright file="SalesReturnTransitions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Moves a return through its states and records the move on its timeline (Laravel "SalesReturnService::transition"): asking
/// for the state the return is already in changes nothing and records nothing.
/// </summary>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="events">The document timeline.</param>
public sealed class SalesReturnTransitions(IDateTimeProvider clock, ICurrentUserService currentUser, IDocumentEventRecorder events)
{
    /// <summary>
    /// Authorises a requested return; nothing is saved.
    /// </summary>
    /// <param name="salesReturn">The tracked return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the return is approved and the timeline entry is tracked.</returns>
    public Task ApproveAsync(SalesReturn salesReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(salesReturn);
        return string.Equals(salesReturn.Status, SalesReturnStatus.Approved, StringComparison.Ordinal)
            ? Task.CompletedTask
            : MoveAsync(salesReturn, () => salesReturn.Approve(clock.UtcNow, currentUser.UserId), "approved", cancellationToken);
    }

    /// <summary>
    /// Refuses a requested return; nothing is saved.
    /// </summary>
    /// <param name="salesReturn">The tracked return.</param>
    /// <param name="reason">The reason told to the customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the return is rejected and the timeline entry is tracked.</returns>
    public Task RejectAsync(SalesReturn salesReturn, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(salesReturn);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        return string.Equals(salesReturn.Status, SalesReturnStatus.Rejected, StringComparison.Ordinal)
            ? Task.CompletedTask
            : MoveAsync(salesReturn, () => salesReturn.Reject(reason), "rejected", cancellationToken);
    }

    /// <summary>
    /// Cancels a return that was not received yet; nothing is saved.
    /// </summary>
    /// <param name="salesReturn">The tracked return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the return is cancelled and the timeline entry is tracked.</returns>
    public Task CancelAsync(SalesReturn salesReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(salesReturn);
        return string.Equals(salesReturn.Status, SalesReturnStatus.Cancelled, StringComparison.Ordinal)
            ? Task.CompletedTask
            : MoveAsync(salesReturn, salesReturn.Cancel, "cancelled", cancellationToken);
    }

    private Task MoveAsync(SalesReturn salesReturn, Action move, string eventName, CancellationToken cancellationToken)
    {
        move();
        return events.RecordAsync(DocumentTypes.SalesReturn, salesReturn.Id, eventName, payload: null, cancellationToken);
    }
}
