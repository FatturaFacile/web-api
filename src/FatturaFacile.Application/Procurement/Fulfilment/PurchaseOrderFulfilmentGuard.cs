// <copyright file="PurchaseOrderFulfilmentGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The rules of the Laravel purchase order policy for the fulfilment actions (close, reopen, dispatch, confirm, review a
/// confirmation, remind and receive). A refused action is a 403, as a policy refusal is in Laravel.
/// </summary>
public static class PurchaseOrderFulfilmentGuard
{
    /// <summary>
    /// Gets the statuses of an order the supplier can still deliver against: the order can be sent again and the review of a
    /// confirmation is still possible.
    /// </summary>
    public static IReadOnlyList<string> OpenStatuses { get; } =
        [PurchaseOrderStatus.Approved, PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.PartiallyReceived];

    /// <summary>
    /// Gets the statuses a supplier confirmation moves to confirmed.
    /// </summary>
    public static IReadOnlyList<string> ConfirmableStatuses { get; } =
        [PurchaseOrderStatus.Approved, PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed];

    /// <summary>
    /// Gets the statuses in which a supplier can be reminded of an order.
    /// </summary>
    public static IReadOnlyList<string> RemindableStatuses { get; } =
        [PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.PartiallyReceived];

    /// <summary>
    /// Requires a status the state machine lets move to closed (Laravel policy "close").
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The order is closed already or its status does not allow it.</exception>
    public static void RequireClosable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (string.Equals(order.Status, PurchaseOrderStatus.Closed, StringComparison.Ordinal)
            || !PurchaseOrderStatus.Machine.Allows(order.Status, PurchaseOrderStatus.Closed))
        {
            throw ProcurementErrors.PurchaseOrderIsNotClosable();
        }
    }

    /// <summary>
    /// Requires a closed order (Laravel policy "reopen").
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The order is not closed.</exception>
    public static void RequireReopenable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!string.Equals(order.Status, PurchaseOrderStatus.Closed, StringComparison.Ordinal))
        {
            throw ProcurementErrors.PurchaseOrderIsNotReopenable();
        }
    }

    /// <summary>
    /// Requires an approved, sent, confirmed or partially received order (Laravel policy "dispatch").
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The status does not allow the transmission.</exception>
    public static void RequireDispatchable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!OpenStatuses.Contains(order.Status, StringComparer.Ordinal))
        {
            throw ProcurementErrors.PurchaseOrderIsNotDispatchable();
        }
    }

    /// <summary>
    /// Requires an approved, sent or confirmed order (Laravel policy "confirm").
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The status does not allow a confirmation.</exception>
    public static void RequireConfirmable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!ConfirmableStatuses.Contains(order.Status, StringComparer.Ordinal))
        {
            throw ProcurementErrors.PurchaseOrderIsNotConfirmable();
        }
    }

    /// <summary>
    /// Requires an order that still accepts the review of a confirmation (Laravel policy "reviewConfirmation").
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The status does not allow the review.</exception>
    public static void RequireReviewable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!OpenStatuses.Contains(order.Status, StringComparer.Ordinal))
        {
            throw ProcurementErrors.PurchaseOrderIsNotReviewable();
        }
    }

    /// <summary>
    /// Requires an order the supplier holds and still owes goods for (Laravel policy "remind").
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The status does not allow a reminder.</exception>
    public static void RequireRemindable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!RemindableStatuses.Contains(order.Status, StringComparer.Ordinal))
        {
            throw ProcurementErrors.PurchaseOrderIsNotRemindable();
        }
    }

    /// <summary>
    /// Requires goods that can be received on the order by the user: the status must allow receiving and the creator of the
    /// order cannot sign off as the receiver (segregation of duties, Laravel policy "receive").
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="receiver">The receiving user.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user created the order, or the status does not allow receiving.</exception>
    public static void RequireReceivable(PurchaseOrder order, Guid receiver)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.CreatedBy is { } creator && creator == receiver)
        {
            throw ProcurementErrors.PurchaseOrderIsNotReceivable();
        }

        if (!PurchaseOrderStatus.IsReceivable(order.Status))
        {
            throw ProcurementErrors.PurchaseOrderIsNotReceivable();
        }
    }
}
