// <copyright file="GrIrClosingLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// An order line accrued by a GR/IR closing (the amounts are decimal strings: quantities with four decimals, the rate and
/// the price with six, the amounts with two).
/// </summary>
/// <param name="Id">The closing line.</param>
/// <param name="PurchaseOrderId">The purchase order.</param>
/// <param name="PurchaseOrderLineId">The purchase order line.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Currency">The currency of the order.</param>
/// <param name="ExchangeRate">The exchange rate to the accounting currency.</param>
/// <param name="OrderedQuantity">The ordered quantity.</param>
/// <param name="ReceivedQuantity">The received quantity.</param>
/// <param name="ReturnedQuantity">The quantity sent back.</param>
/// <param name="InvoicedQuantity">The invoiced quantity.</param>
/// <param name="OpenQuantity">The quantity received and not invoiced.</param>
/// <param name="OverInvoicedQuantity">The quantity invoiced beyond the goods received.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="Amount">The accrued amount in the order currency.</param>
/// <param name="AmountBase">The accrued amount in the accounting currency.</param>
public sealed record GrIrClosingLineDto(
    Guid Id,
    Guid PurchaseOrderId,
    Guid PurchaseOrderLineId,
    Guid? SupplierId,
    string? Currency,
    string ExchangeRate,
    string OrderedQuantity,
    string ReceivedQuantity,
    string ReturnedQuantity,
    string InvoicedQuantity,
    string OpenQuantity,
    string OverInvoicedQuantity,
    string UnitPrice,
    string Amount,
    string AmountBase);
