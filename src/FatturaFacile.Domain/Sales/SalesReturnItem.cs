// <copyright file="SalesReturnItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A line of a <see cref="SalesReturn"/> (table "sales_return_items"): a quantity of one line of the delivery note or of the
/// invoice the goods came with, priced as it was sold. The tenant is copied from the return.
/// </summary>
/// <param name="salesReturnId">The owning return.</param>
/// <param name="description">The line description.</param>
/// <param name="quantity">The returned quantity (greater than zero).</param>
public sealed class SalesReturnItem(Guid salesReturnId, string description, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning return.
    /// </summary>
    public Guid SalesReturnId { get; } = salesReturnId;

    /// <summary>
    /// Gets the delivery note line the goods came with.
    /// </summary>
    public Guid? DeliveryNoteItemId { get; private set; }

    /// <summary>
    /// Gets the invoice line the goods came with.
    /// </summary>
    public Guid? InvoiceItemId { get; private set; }

    /// <summary>
    /// Gets the order line of the goods.
    /// </summary>
    public Guid? SalesOrderItemId { get; private set; }

    /// <summary>
    /// Gets the product, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the line description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the returned quantity.
    /// </summary>
    public decimal Quantity { get; } = quantity > 0
        ? quantity
        : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>
    /// Gets the quantity the warehouse received.
    /// </summary>
    public decimal QuantityReceived { get; private set; }

    /// <summary>
    /// Gets the unit price the goods were sold at.
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Gets the VAT rate percentage.
    /// </summary>
    public decimal TaxRate { get; private set; }

    /// <summary>
    /// Gets the discount percentage the goods were sold with.
    /// </summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>
    /// Gets the condition of the goods (see <see cref="SalesReturnConditions"/>).
    /// </summary>
    public string? Condition { get; private set; } = SalesReturnConditions.Resellable;

    /// <summary>
    /// Gets a value indicating whether the goods go back into stock when received.
    /// </summary>
    public bool Restock { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the document line the goods came with.
    /// </summary>
    /// <param name="deliveryNoteItemId">The delivery note line, when any.</param>
    /// <param name="invoiceItemId">The invoice line, when any.</param>
    /// <param name="salesOrderItemId">The order line, when any.</param>
    /// <param name="productId">The product, when any.</param>
    public void SetSources(Guid? deliveryNoteItemId, Guid? invoiceItemId, Guid? salesOrderItemId, Guid? productId)
    {
        DeliveryNoteItemId = deliveryNoteItemId;
        InvoiceItemId = invoiceItemId;
        SalesOrderItemId = salesOrderItemId;
        ProductId = productId;
    }

    /// <summary>
    /// Sets the price the goods were sold at.
    /// </summary>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="taxRate">The VAT rate percentage.</param>
    /// <param name="discountPercentage">The discount percentage.</param>
    public void SetPricing(decimal unitPrice, decimal taxRate, decimal discountPercentage)
    {
        UnitPrice = unitPrice;
        TaxRate = taxRate;
        DiscountPercentage = discountPercentage;
    }

    /// <summary>
    /// Sets how the goods are handled.
    /// </summary>
    /// <param name="condition">The condition (see <see cref="SalesReturnConditions"/>), or <see langword="null"/> to keep the current one.</param>
    /// <param name="restock">Whether the goods go back into stock, or <see langword="null"/> to keep the current choice.</param>
    /// <exception cref="ArgumentException">The condition is not valid.</exception>
    public void SetHandling(string? condition, bool? restock)
    {
        if (condition is not null)
        {
            Condition = SalesReturnConditions.IsValid(condition)
                ? condition
                : throw new ArgumentException("The condition is not valid.", nameof(condition));
        }

        Restock = restock ?? Restock;
    }

    /// <summary>
    /// Records the quantity the warehouse received.
    /// </summary>
    /// <param name="received">The received quantity (0 up to the returned quantity).</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is negative or above the returned one.</exception>
    public void Receive(decimal received)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(received);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(received, Quantity);
        QuantityReceived = received;
    }
}
