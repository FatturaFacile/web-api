// <copyright file="PurchaseOrderRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// The rules that guard the changes of a purchase order (Laravel "SavePurchaseOrder" and "ReceiveGoods"); the violations are
/// reported on the same fields as Laravel does.
/// </summary>
public static class PurchaseOrderRules
{
    /// <summary>
    /// Refuses to edit an order that is not a draft or sent.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="RequestValidationException">The order is locked (error on "order").</exception>
    public static void AssertEditable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!PurchaseOrderStatus.IsEditable(order.Status))
        {
            throw RequestValidationException.ForField(nameof(order), "Only draft or sent purchase orders can be edited.");
        }
    }

    /// <summary>
    /// Refuses to confirm an order that is not a draft or approved.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="RequestValidationException">The order cannot be confirmed (error on "order").</exception>
    public static void AssertConfirmable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!PurchaseOrderStatus.IsConfirmable(order.Status))
        {
            throw RequestValidationException.ForField(nameof(order), "Only draft purchase orders can be confirmed.");
        }
    }

    /// <summary>
    /// Refuses to receive goods against an order that is not sent, approved, confirmed or partially received.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <exception cref="RequestValidationException">The order cannot receive goods (error on "order").</exception>
    public static void AssertReceivable(PurchaseOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!PurchaseOrderStatus.IsReceivable(order.Status))
        {
            throw RequestValidationException.ForField(nameof(order), "Goods can only be received against sent or partially received orders.");
        }
    }
}
