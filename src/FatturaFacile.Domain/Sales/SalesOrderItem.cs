// <copyright file="SalesOrderItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A line of a <see cref="SalesOrder"/> (table "sales_order_items"). The tenant is copied from the order.
/// </summary>
/// <param name="salesOrderId">The owning order.</param>
/// <param name="description">The line description.</param>
/// <param name="quantity">The quantity (greater than zero).</param>
/// <param name="unitPrice">The unit price before tax and discount (not negative).</param>
/// <param name="taxRate">The VAT rate percentage (0 to 100).</param>
public sealed class SalesOrderItem(Guid salesOrderId, string description, decimal quantity, decimal unitPrice, decimal taxRate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>
    /// The maximum length of the unit of measure.
    /// </summary>
    public const int UomMaxLength = 20;

    /// <summary>
    /// The unit of measure of a line created without one.
    /// </summary>
    public const string DefaultUom = "EA";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning order.
    /// </summary>
    public Guid SalesOrderId { get; } = salesOrderId;

    /// <summary>
    /// Gets the position of the line inside the order (the order the lines were sent in; a column of this API only).
    /// </summary>
    public int Position { get; private set; }

    /// <summary>
    /// Gets the linked product, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the line of the blanket agreement a call-off line consumes.
    /// </summary>
    public Guid? BlanketAgreementLineId { get; private set; }

    /// <summary>
    /// Gets the line description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the ordered quantity.
    /// </summary>
    public decimal Quantity { get; } = quantity > 0
        ? quantity
        : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>
    /// Gets the unit price before tax and discount.
    /// </summary>
    public decimal UnitPrice { get; } = unitPrice >= 0
        ? unitPrice
        : throw new ArgumentOutOfRangeException(nameof(unitPrice), unitPrice, "The unit price cannot be negative.");

    /// <summary>
    /// Gets the VAT rate percentage.
    /// </summary>
    public decimal TaxRate { get; } = taxRate is >= 0 and <= 100
        ? taxRate
        : throw new ArgumentOutOfRangeException(nameof(taxRate), taxRate, "The tax rate must be between 0 and 100.");

    /// <summary>
    /// Gets the discount percentage (0 to 100).
    /// </summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>
    /// Gets the taxable line total after discount.
    /// </summary>
    public decimal LineTotal { get; private set; }

    /// <summary>
    /// Gets the quantity delivered through delivery notes.
    /// </summary>
    public decimal QuantityDelivered { get; private set; }

    /// <summary>
    /// Gets the quantity reserved in stock.
    /// </summary>
    public decimal QuantityReserved { get; private set; }

    /// <summary>
    /// Gets the quantity invoiced.
    /// </summary>
    public decimal QuantityInvoiced { get; private set; }

    /// <summary>
    /// Gets the tax code of the line (owned by the tax slice, not ported yet).
    /// </summary>
    public Guid? TaxCodeId { get; }

    /// <summary>
    /// Gets the cost price of the unit.
    /// </summary>
    public decimal CostPrice { get; private set; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string Uom { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the line notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a delivery or an invoice already points at the line.
    /// </summary>
    public bool HasMovements => QuantityDelivered > 0 || QuantityInvoiced > 0;

    /// <summary>
    /// Gets a value indicating whether the line was delivered, invoiced or reserved, so it cannot be replaced.
    /// </summary>
    public bool IsLocked => HasMovements || QuantityReserved > 0;

    /// <summary>
    /// Gets the quantity still to deliver (ordered less delivered).
    /// </summary>
    public decimal OpenQuantity => Math.Round(Quantity - QuantityDelivered, 4, MidpointRounding.AwayFromZero);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the position of the line inside the order.
    /// </summary>
    /// <param name="position">The zero-based position.</param>
    public void SetPosition(int position)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(position);
        Position = position;
    }

    /// <summary>
    /// Links the line to a product.
    /// </summary>
    /// <param name="productId">The product, or <see langword="null"/>.</param>
    public void SetProduct(Guid? productId) => ProductId = productId;

    /// <summary>
    /// Links the line to the blanket agreement line it consumes.
    /// </summary>
    /// <param name="blanketAgreementLineId">The agreement line, or <see langword="null"/>.</param>
    public void LinkBlanketLine(Guid? blanketAgreementLineId) => BlanketAgreementLineId = blanketAgreementLineId;

    /// <summary>
    /// Stores the computed amounts of the line.
    /// </summary>
    /// <param name="discountPercentage">The discount percentage (0 to 100).</param>
    /// <param name="lineTotal">The taxable total of the line after discount.</param>
    /// <exception cref="ArgumentOutOfRangeException">The discount is not between 0 and 100.</exception>
    public void SetAmounts(decimal discountPercentage, decimal lineTotal)
    {
        DiscountPercentage = discountPercentage is >= 0 and <= 100
            ? discountPercentage
            : throw new ArgumentOutOfRangeException(nameof(discountPercentage), discountPercentage, "The discount must be between 0 and 100.");
        LineTotal = lineTotal;
    }

    /// <summary>
    /// Sets the cost price of the unit.
    /// </summary>
    /// <param name="costPrice">The cost price (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">The cost is negative.</exception>
    public void SetCostPrice(decimal costPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(costPrice);
        CostPrice = costPrice;
    }

    /// <summary>
    /// Sets the unit of measure.
    /// </summary>
    /// <param name="uom">The unit, or <see langword="null"/> to restore the default.</param>
    public void SetUom(string? uom) => Uom = CatalogText.Optional(uom, UomMaxLength, nameof(uom)) ?? DefaultUom;

    /// <summary>
    /// Sets the notes of the line.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));

    /// <summary>
    /// Records the fulfillment progress of the line; the delivery, stock and invoicing slices call it.
    /// </summary>
    /// <param name="delivered">The quantity delivered (not negative).</param>
    /// <param name="reserved">The quantity reserved (not negative).</param>
    /// <param name="invoiced">The quantity invoiced (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">A quantity is negative.</exception>
    public void SetFulfillment(decimal delivered, decimal reserved, decimal invoiced)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(delivered);
        ArgumentOutOfRangeException.ThrowIfNegative(reserved);
        ArgumentOutOfRangeException.ThrowIfNegative(invoiced);
        QuantityDelivered = delivered;
        QuantityReserved = reserved;
        QuantityInvoiced = invoiced;
    }
}
