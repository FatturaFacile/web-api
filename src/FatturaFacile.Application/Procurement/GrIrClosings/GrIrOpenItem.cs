// <copyright file="GrIrOpenItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// What was received, returned and invoiced of an order line up to a date.
/// </summary>
/// <param name="PurchaseOrderId">The purchase order.</param>
/// <param name="PurchaseOrderLineId">The purchase order line.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Currency">The currency of the order.</param>
/// <param name="ExchangeRate">The exchange rate to the accounting currency.</param>
/// <param name="OrderedQuantity">The ordered quantity.</param>
/// <param name="ReceivedQuantity">The accepted quantity of the receipts.</param>
/// <param name="ReturnedQuantity">The quantity sent back to the supplier.</param>
/// <param name="InvoicedQuantity">The quantity of the supplier invoices.</param>
/// <param name="UnitPrice">The unit price of the order line.</param>
public sealed record GrIrOpenItem(
    Guid PurchaseOrderId,
    Guid PurchaseOrderLineId,
    Guid? SupplierId,
    string? Currency,
    decimal ExchangeRate,
    decimal OrderedQuantity,
    decimal ReceivedQuantity,
    decimal ReturnedQuantity,
    decimal InvoicedQuantity,
    decimal UnitPrice);
