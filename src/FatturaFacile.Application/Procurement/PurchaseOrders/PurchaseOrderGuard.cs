// <copyright file="PurchaseOrderGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Who may act on a purchase order, by status and by the four-eyes rule (Laravel "PurchaseOrderPolicy"): the tenant and
/// company checks are the query filters of the repositories, so only the status rules remain. A refused action is a 403.
/// </summary>
public static class PurchaseOrderGuard
{
    /// <summary>
    /// Requires a draft that no approval locks (update and delete).
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The order is not an unlocked draft.</exception>
    public static void RequireEditable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!order.IsEditableDraft())
        {
            throw ProcurementErrors.PurchaseOrderIsNotEditable();
        }
    }

    /// <summary>
    /// Requires a draft that no approval locks (submission for approval).
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The order is not an unlocked draft.</exception>
    public static void RequireSubmittable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!order.IsEditableDraft())
        {
            throw ProcurementErrors.PurchaseOrderIsNotSubmittable();
        }
    }

    /// <summary>
    /// Requires an order that waits for approval and was not created by the approver.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="approver">The approving user.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user created the order, or the order waits for no approval.</exception>
    public static void RequireApprovable(PurchaseOrder order, Guid? approver)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.CreatedBy is { } creator && creator == approver)
        {
            throw ProcurementErrors.PurchaseOrderFourEyesViolated();
        }

        if (!string.Equals(order.Status, PurchaseOrderStatus.PendingApproval, StringComparison.Ordinal))
        {
            throw ProcurementErrors.PurchaseOrderIsNotApprovable();
        }
    }

    /// <summary>
    /// Requires an order that waits for approval.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The order waits for no approval.</exception>
    public static void RequireRejectable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!string.Equals(order.Status, PurchaseOrderStatus.PendingApproval, StringComparison.Ordinal))
        {
            throw ProcurementErrors.PurchaseOrderIsNotRejectable();
        }
    }

    /// <summary>
    /// Requires a status the state machine lets move to cancelled.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The order is cancelled already or its status does not allow it.</exception>
    public static void RequireCancellable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (string.Equals(order.Status, PurchaseOrderStatus.Cancelled, StringComparison.Ordinal)
            || !PurchaseOrderStatus.Machine.Allows(order.Status, PurchaseOrderStatus.Cancelled))
        {
            throw ProcurementErrors.PurchaseOrderIsNotCancellable();
        }
    }

    /// <summary>
    /// Requires a status the state machine lets move to another one, other than staying in it (Laravel lifecycle
    /// "transition").
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="target">The target status.</param>
    /// <exception cref="Exceptions.RequestValidationException">The move is not allowed (422 on the status).</exception>
    public static void RequireTransition(PurchaseOrder order, string target)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(target);
        if (string.Equals(order.Status, target, StringComparison.Ordinal) || !PurchaseOrderStatus.Machine.Allows(order.Status, target))
        {
            throw ProcurementErrors.RuleViolation("status", $"An order in status {order.Status} cannot move to {target}.");
        }
    }
}
