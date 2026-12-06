// <copyright file="PurchaseOrderItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// A line of a <see cref="PurchaseOrder"/> (table "purchase_order_items"). The tenant is copied from the order.
/// </summary>
/// <param name="purchaseOrderId">The owning order.</param>
/// <param name="description">The line description.</param>
/// <param name="quantity">The quantity (greater than zero).</param>
/// <param name="unitPrice">The unit price before tax (not negative).</param>
/// <param name="taxRate">The VAT rate percentage (0 to 100).</param>
public sealed class PurchaseOrderItem(Guid purchaseOrderId, string description, decimal quantity, decimal unitPrice, decimal taxRate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning order.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the position of the line inside the order (the order the lines were sent in; a column of this API only).
    /// </summary>
    public int Position { get; private set; }

    /// <summary>
    /// Gets the linked product, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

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
    /// Gets the unit price before tax.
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
    /// Gets the taxable line total.
    /// </summary>
    public decimal LineTotal { get; private set; }

    /// <summary>
    /// Gets the quantity received through goods receipts.
    /// </summary>
    public decimal QuantityReceived { get; private set; }

    /// <summary>
    /// Gets the quantity still to receive (ordered less received).
    /// </summary>
    public decimal OpenQuantity => Math.Round(Quantity - QuantityReceived, 4, MidpointRounding.AwayFromZero);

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
    /// Stores the computed taxable total of the line.
    /// </summary>
    /// <param name="lineTotal">The taxable total.</param>
    public void SetLineTotal(decimal lineTotal) => LineTotal = lineTotal;

    /// <summary>
    /// Records goods received against the line.
    /// </summary>
    /// <param name="quantity">The quantity received (greater than zero).</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is not greater than zero or exceeds the open quantity.</exception>
    public void Receive(decimal quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(quantity, 0m);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(quantity, OpenQuantity);
        QuantityReceived += quantity;
    }
}
