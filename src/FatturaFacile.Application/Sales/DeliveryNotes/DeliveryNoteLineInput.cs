// <copyright file="DeliveryNoteLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// A line to write on a delivery note: copied from an order line (with the quantity shipped) or from a quote line.
/// </summary>
/// <param name="SalesOrderItemId">The order line the quantity ships, when any.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The shipped quantity (greater than zero).</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="Uom">The unit of measure.</param>
public sealed record DeliveryNoteLineInput(
    Guid? SalesOrderItemId,
    Guid? ProductId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    string? Uom);
