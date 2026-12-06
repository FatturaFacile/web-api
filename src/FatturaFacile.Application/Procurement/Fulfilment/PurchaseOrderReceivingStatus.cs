// <copyright file="PurchaseOrderReceivingStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Sets an order received or partially received from its lines (Laravel "ProcurementService::refreshReceivingStatus").
/// </summary>
public static class PurchaseOrderReceivingStatus
{
    /// <summary>
    /// Moves the order to received when every line is closed, to partially received when any line received goods, and keeps
    /// the status otherwise.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="lines">The lines of the order with the quantities received so far.</param>
    /// <exception cref="Exceptions.RequestValidationException">The state machine does not allow the move (422 on the status).</exception>
    public static void Refresh(PurchaseOrder order, IReadOnlyCollection<PurchaseOrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(lines);
        var target = Target(order, lines.Any(l => !l.IsClosed), lines.Any(l => l.QuantityReceived > 0m));
        if (!PurchaseOrderStatus.Machine.Allows(order.Status, target))
        {
            throw ProcurementErrors.RuleViolation("status", $"A document in status {order.Status} cannot move to {target}.");
        }

        order.ChangeStatus(target);
    }

    private static string Target(PurchaseOrder order, bool open, bool anyReceived)
    {
        var current = anyReceived ? PurchaseOrderStatus.PartiallyReceived : order.Status;
        return open ? current : PurchaseOrderStatus.Received;
    }
}
