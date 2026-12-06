// <copyright file="DeliveryNoteLifecycleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// The rules that guard the deletion, the dispatch and the delivery confirmation of a delivery note (Laravel
/// "DeliveryNotePolicy::delete" and "DeliveryFulfillmentService").
/// </summary>
public static class DeliveryNoteLifecycleRules
{
    /// <summary>
    /// Refuses to delete an invoiced note (403) or an issued one (422): the goods left with it, and goods that come back
    /// are a sales return.
    /// </summary>
    /// <param name="note">The delivery note.</param>
    /// <exception cref="ForbiddenAccessException">The note is invoiced.</exception>
    /// <exception cref="RequestValidationException">The note is issued (error on "status").</exception>
    public static void AssertDeletable(DeliveryNote note)
    {
        ArgumentNullException.ThrowIfNull(note);
        if (string.Equals(note.Status, DeliveryNoteStatus.Invoiced, StringComparison.Ordinal))
        {
            throw new ForbiddenAccessException("An invoiced delivery note cannot be deleted.");
        }

        if (note.IsIssued)
        {
            throw RequestValidationException.ForField("status", "An issued delivery note cannot be deleted: goods that come back are a sales return.");
        }
    }

    /// <summary>
    /// Refuses to dispatch a note whose goods already left or that was invoiced: a note leaves once.
    /// </summary>
    /// <param name="note">The delivery note.</param>
    /// <exception cref="RequestValidationException">The note is no longer a draft (error on "status").</exception>
    public static void AssertDispatchable(DeliveryNote note)
    {
        ArgumentNullException.ThrowIfNull(note);
        if (note.IsIssued)
        {
            throw RequestValidationException.ForField("status", "This delivery note has already been dispatched.");
        }
    }

    /// <summary>
    /// Refuses to confirm the delivery of a note whose goods did not leave.
    /// </summary>
    /// <param name="note">The delivery note.</param>
    /// <exception cref="RequestValidationException">The note was not dispatched (error on "status").</exception>
    public static void AssertConfirmable(DeliveryNote note)
    {
        ArgumentNullException.ThrowIfNull(note);
        if (!string.Equals(note.ShippingStatus, DeliveryShippingStatus.Dispatched, StringComparison.Ordinal)
            && !string.Equals(note.ShippingStatus, DeliveryShippingStatus.Delivered, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("status", "This delivery note has not been dispatched.");
        }
    }

    /// <summary>
    /// Refuses to give quantities back to an order that is shipped or closed.
    /// </summary>
    /// <param name="order">The order of the note.</param>
    /// <exception cref="RequestValidationException">The order is shipped or closed (error on "status").</exception>
    public static void AssertOrderOpen(SalesOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (string.Equals(order.Status, SalesOrderStatus.Shipped, StringComparison.Ordinal) || SalesOrderStatus.Machine.IsFinal(order.Status))
        {
            throw RequestValidationException.ForField("status", "The order of this delivery note is shipped or closed.");
        }
    }
}
