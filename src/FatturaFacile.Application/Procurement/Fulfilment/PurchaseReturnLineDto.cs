// <copyright file="PurchaseReturnLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A line of a purchase return.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="PurchaseReturnId">The return.</param>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="PurchaseReceiptLineId">The receipt line the goods were taken from.</param>
/// <param name="QuantityReturned">The quantity sent back (four decimals).</param>
/// <param name="UnitPrice">The unit price of the order line (four decimals).</param>
/// <param name="LineTotal">The value of the line (two decimals).</param>
/// <param name="Reason">The reason of the return of the line.</param>
public sealed record PurchaseReturnLineDto(
    Guid Id,
    Guid PurchaseReturnId,
    Guid PurchaseOrderLineId,
    Guid? PurchaseReceiptLineId,
    string QuantityReturned,
    string UnitPrice,
    string LineTotal,
    string? Reason);
