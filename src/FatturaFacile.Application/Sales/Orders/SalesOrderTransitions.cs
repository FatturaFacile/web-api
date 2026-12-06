// <copyright file="SalesOrderTransitions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Confirms and cancels sales orders (Laravel "SalesOrderService::submitOrder" and "cancelOrder"). Confirming runs the
/// credit check of the company: an order the check refuses is put on hold with a credit hold, one it approves (or approves
/// with a warning) is confirmed, and with the check switched off the order is recorded as not checked. The margin
/// guardrail, the declaration of intent coverage and the stock reservations belong to modules that are not ported yet, so
/// cancelling only marks the stock as released. Cancelling a call-off order gives its undelivered quantity back to its
/// blanket agreement.
/// </summary>
/// <param name="events">The document timeline.</param>
/// <param name="clock">The clock.</param>
/// <param name="blanketBalance">The balance of the blanket agreements.</param>
/// <param name="credit">The credit check.</param>
/// <param name="holds">The credit holds of the orders.</param>
/// <param name="currentUser">The signed-in user.</param>
public sealed class SalesOrderTransitions(
    IDocumentEventRecorder events,
    IDateTimeProvider clock,
    BlanketAgreementBalance blanketBalance,
    CustomerCreditEvaluator credit,
    OrderHolds holds,
    ICurrentUserService currentUser)
{
    /// <summary>
    /// Confirms an order, or puts it on credit hold when the credit check refuses it; nothing but the credit profile is saved.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order is confirmed and the timeline entry is tracked.</returns>
    public Task ConfirmAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        SalesOrderLifecycleRules.AssertConfirmable(order);
        return ConfirmCoreAsync(order, cancellationToken);
    }

    /// <summary>
    /// Cancels an order and keeps the reason in its notes; nothing is saved.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="reason">The reason of the cancellation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order is cancelled and the timeline entry is tracked.</returns>
    public Task CancelAsync(SalesOrder order, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        SalesOrderLifecycleRules.AssertCancellable(order);
        order.Cancel(reason);
        return CancelCoreAsync(order, reason, cancellationToken);
    }

    private async Task ConfirmCoreAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        var check = await credit.CheckOrderAsync(order, cancellationToken).ConfigureAwait(false);
        if (check.Approved)
        {
            order.Confirm(clock.UtcNow, check.Status, check.Reason);
            await events.RecordAsync(DocumentTypes.SalesOrder, order.Id, "confirmed", payload: null, cancellationToken).ConfigureAwait(false);
            return;
        }

        var reason = check.Reason ?? "The customer is on credit hold.";
        _ = await holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, reason, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(
            DocumentTypes.SalesOrder,
            order.Id,
            "credit_blocked",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason, ["exposure"] = check.Exposure, ["limit"] = check.Limit },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task CancelCoreAsync(SalesOrder order, string reason, CancellationToken cancellationToken)
    {
        await blanketBalance.RestoreAsync(order, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(
            DocumentTypes.SalesOrder,
            order.Id,
            "cancelled",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason },
            cancellationToken).ConfigureAwait(false);
    }
}
