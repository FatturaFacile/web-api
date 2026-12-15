// <copyright file="SalesOrderLifecycleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// The rules that guard the changes of a sales order: which status moves the state machine allows, and when the lines,
/// the confirmation and the deletion are locked (Laravel "SaveSalesDocument", "SalesOrderService" and
/// "SalesOrderController"). Violations are reported on the same fields as Laravel does.
/// </summary>
public static class SalesOrderLifecycleRules
{
    /// <summary>
    /// Refuses a status change the state machine does not allow.
    /// </summary>
    /// <param name="from">The stored status.</param>
    /// <param name="to">The requested status.</param>
    /// <exception cref="RequestValidationException">The move is not allowed (error on "status").</exception>
    public static void AssertTransition(string from, string to)
    {
        if (!SalesOrderStatus.Machine.Allows(from, to))
        {
            throw RequestValidationException.ForField("status", $"A document in status {from} cannot move to {to}.");
        }
    }

    /// <summary>
    /// Refuses to replace the lines of an order that was delivered, invoiced, reserved or closed: the documents
    /// downstream point at those lines.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="lines">The stored lines of the order.</param>
    /// <exception cref="RequestValidationException">The lines are locked (error on "items").</exception>
    public static void AssertLinesReplaceable(SalesOrder order, IReadOnlyList<SalesOrderItem> lines)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(lines);
        if (lines.Any(line => line.IsLocked) || SalesOrderStatus.AreLinesLocked(order.Status))
        {
            throw RequestValidationException.ForField("items", "The lines of an order already delivered, invoiced, reserved or closed cannot be replaced.");
        }
    }

    /// <summary>
    /// Refuses to delete an order with delivered or invoiced quantities: it must be cancelled instead.
    /// </summary>
    /// <param name="lines">The stored lines of the order.</param>
    /// <exception cref="RequestValidationException">A line has movements (error on "order").</exception>
    public static void AssertDeletable(IReadOnlyList<SalesOrderItem> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        if (lines.Any(line => line.HasMovements))
        {
            throw RequestValidationException.ForField("order", "An order with delivered or invoiced quantities cannot be deleted: cancel it instead.");
        }
    }

    /// <summary>
    /// Refuses to confirm an order on hold (a manager releases the hold) or one that cannot become confirmed.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="RequestValidationException">The order cannot be confirmed (error on "status").</exception>
    public static void AssertConfirmable(SalesOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (string.Equals(order.Status, SalesOrderStatus.OnHold, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("status", "The order is on credit hold: a credit manager must release the hold.");
        }

        AssertTransition(order.Status, SalesOrderStatus.Confirmed);
    }

    /// <summary>
    /// Refuses to deliver a draft order or one that cannot move to in fulfillment or shipped (on hold, closed).
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="RequestValidationException">The order cannot be delivered (error on "sales_order_id").</exception>
    public static void AssertDeliverable(SalesOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        var deliverable = !string.Equals(order.Status, SalesOrderStatus.Draft, StringComparison.Ordinal)
            && (SalesOrderStatus.Machine.Allows(order.Status, SalesOrderStatus.InFulfillment) || SalesOrderStatus.Machine.Allows(order.Status, SalesOrderStatus.Shipped));
        if (!deliverable)
        {
            throw RequestValidationException.ForField("sales_order_id", "Only confirmed orders can be delivered.");
        }
    }

    /// <summary>
    /// Refuses to cancel an order that cannot become cancelled (shipped, completed, already cancelled or rejected).
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="RequestValidationException">The order cannot be cancelled (error on "status").</exception>
    public static void AssertCancellable(SalesOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (SalesOrderStatus.Machine.IsFinal(order.Status))
        {
            throw RequestValidationException.ForField("status", $"A document in status {order.Status} cannot move to {SalesOrderStatus.Cancelled}.");
        }

        AssertTransition(order.Status, SalesOrderStatus.Cancelled);
    }
}
