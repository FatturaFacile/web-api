// <copyright file="SalesReturnItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// A line of a sales return, as the sales API returns it.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="DeliveryNoteItemId">The delivery note line the goods came with.</param>
/// <param name="InvoiceItemId">The invoice line the goods came with.</param>
/// <param name="SalesOrderItemId">The order line of the goods.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The returned quantity.</param>
/// <param name="QuantityReceived">The quantity the warehouse received.</param>
/// <param name="UnitPrice">The unit price the goods were sold at.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="DiscountPercentage">The discount percentage.</param>
/// <param name="Condition">The condition of the goods ("resellable" or "damaged").</param>
/// <param name="Restock">Whether the goods go back into stock when received.</param>
public sealed record SalesReturnItemDto(
    Guid Id,
    Guid? DeliveryNoteItemId,
    Guid? InvoiceItemId,
    Guid? SalesOrderItemId,
    Guid? ProductId,
    string Description,
    decimal Quantity,
    decimal QuantityReceived,
    decimal UnitPrice,
    decimal TaxRate,
    decimal DiscountPercentage,
    string? Condition,
    bool Restock);
