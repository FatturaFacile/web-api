// <copyright file="ResolvedReturnLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// A return line resolved against its source document, priced as the goods were sold.
/// </summary>
/// <param name="DeliveryNoteItemId">The delivery note line.</param>
/// <param name="InvoiceItemId">The invoice line.</param>
/// <param name="SalesOrderItemId">The order line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The returned quantity.</param>
/// <param name="UnitPrice">The unit price the goods were sold at.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="DiscountPercentage">The discount percentage.</param>
/// <param name="Condition">The condition of the goods.</param>
/// <param name="Restock">Whether the goods go back into stock.</param>
public sealed record ResolvedReturnLine(
    Guid? DeliveryNoteItemId,
    Guid? InvoiceItemId,
    Guid? SalesOrderItemId,
    Guid? ProductId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal DiscountPercentage,
    string Condition,
    bool Restock);
