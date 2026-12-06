// <copyright file="SalesOrderLineRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// A row of the cross-order line list: a line joined with the header fields of its order.
/// </summary>
public sealed record SalesOrderLineRow
{
    /// <summary>
    /// Gets the line identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the owning order.
    /// </summary>
    public Guid SalesOrderId { get; init; }

    /// <summary>
    /// Gets the number of the order.
    /// </summary>
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the date of the order.
    /// </summary>
    public DateOnly OrderDate { get; init; }

    /// <summary>
    /// Gets the customer of the order.
    /// </summary>
    public Guid ContactId { get; init; }

    /// <summary>
    /// Gets the linked product.
    /// </summary>
    public Guid? ProductId { get; init; }

    /// <summary>
    /// Gets the line description.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Gets the ordered quantity.
    /// </summary>
    public decimal Quantity { get; init; }

    /// <summary>
    /// Gets the delivered quantity.
    /// </summary>
    public decimal QuantityDelivered { get; init; }

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public decimal UnitPrice { get; init; }

    /// <summary>
    /// Gets the VAT rate percentage.
    /// </summary>
    public decimal TaxRate { get; init; }

    /// <summary>
    /// Gets the discount percentage.
    /// </summary>
    public decimal DiscountPercentage { get; init; }

    /// <summary>
    /// Gets the taxable total of the line.
    /// </summary>
    public decimal LineTotal { get; init; }

    /// <summary>
    /// Gets the creation time of the line.
    /// </summary>
    public DateTime? CreatedAt { get; init; }
}
