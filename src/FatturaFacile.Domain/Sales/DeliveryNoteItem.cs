// <copyright file="DeliveryNoteItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A line of a <see cref="DeliveryNote"/> (table "delivery_note_items"). The tenant is copied from the note. The batch,
/// serial number, bin and weighbridge references of the logistics module are not ported.
/// </summary>
/// <param name="deliveryNoteId">The owning delivery note.</param>
/// <param name="description">The line description.</param>
/// <param name="quantity">The shipped quantity (greater than zero).</param>
/// <param name="unitPrice">The unit price (not negative).</param>
/// <param name="taxRate">The VAT rate percentage (0 to 100).</param>
public sealed class DeliveryNoteItem(Guid deliveryNoteId, string description, decimal quantity, decimal unitPrice, decimal taxRate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>
    /// The maximum length of the unit of measure.
    /// </summary>
    public const int UomMaxLength = 20;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning delivery note.
    /// </summary>
    public Guid DeliveryNoteId { get; } = deliveryNoteId;

    /// <summary>
    /// Gets the position of the line inside the note (the order the lines were written in; a column of this API only).
    /// </summary>
    public int Position { get; private set; }

    /// <summary>
    /// Gets the order line the quantity ships, when any.
    /// </summary>
    public Guid? SalesOrderItemId { get; private set; }

    /// <summary>
    /// Gets the linked product, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the line description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the shipped quantity.
    /// </summary>
    public decimal Quantity { get; private set; } = quantity > 0
        ? quantity
        : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>
    /// Gets the unit price.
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
    /// Gets the unit of measure.
    /// </summary>
    public string? Uom { get; private set; }

    /// <summary>
    /// Gets the quantity invoiced so far (the invoices are not ported, so it stays zero).
    /// </summary>
    public decimal InvoicedQuantity { get; }

    /// <summary>
    /// Gets the weighbridge ticket the quantity of the line was weighed on, if any.
    /// </summary>
    public Guid? WeighbridgeTicketId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the position of the line inside the note.
    /// </summary>
    /// <param name="position">The zero-based position.</param>
    public void SetPosition(int position)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(position);
        Position = position;
    }

    /// <summary>
    /// Links the line to the order line it ships and to a product.
    /// </summary>
    /// <param name="salesOrderItemId">The order line, or <see langword="null"/>.</param>
    /// <param name="productId">The product, or <see langword="null"/>.</param>
    public void SetReferences(Guid? salesOrderItemId, Guid? productId)
    {
        SalesOrderItemId = salesOrderItemId;
        ProductId = productId;
    }

    /// <summary>
    /// Sets the unit of measure.
    /// </summary>
    /// <param name="uom">The unit, or <see langword="null"/>.</param>
    public void SetUom(string? uom) => Uom = CatalogText.Optional(uom, UomMaxLength, nameof(uom));

    /// <summary>
    /// Sets the quantity and the unit from a weighing: the weighbridge ticket billed on the line.
    /// </summary>
    /// <param name="quantity">The weighed quantity, greater than zero.</param>
    /// <param name="uom">The unit the quantity is in.</param>
    /// <param name="weighbridgeTicketId">The ticket.</param>
    public void SetWeighed(decimal quantity, string uom, Guid weighbridgeTicketId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        Quantity = quantity;
        SetUom(uom);
        WeighbridgeTicketId = weighbridgeTicketId;
    }
}
