// <copyright file="GoodsReceiptItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// A line of a <see cref="GoodsReceipt"/> (table "goods_receipt_items"): the quantity received of an order line at the
/// unit price of the order. The tenant is copied from the receipt.
/// </summary>
/// <param name="goodsReceiptId">The owning receipt.</param>
/// <param name="description">The line description.</param>
/// <param name="quantity">The quantity received (greater than zero).</param>
/// <param name="unitCost">The unit cost (not negative).</param>
public sealed class GoodsReceiptItem(Guid goodsReceiptId, string description, decimal quantity, decimal unitCost) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning receipt.
    /// </summary>
    public Guid GoodsReceiptId { get; } = goodsReceiptId;

    /// <summary>
    /// Gets the order line the goods were received against.
    /// </summary>
    public Guid? PurchaseOrderItemId { get; private set; }

    /// <summary>
    /// Gets the linked product, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the line description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, PurchaseOrderItem.DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the quantity received.
    /// </summary>
    public decimal Quantity { get; } = quantity > 0
        ? quantity
        : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>
    /// Gets the unit cost.
    /// </summary>
    public decimal UnitCost { get; } = unitCost >= 0
        ? unitCost
        : throw new ArgumentOutOfRangeException(nameof(unitCost), unitCost, "The unit cost cannot be negative.");

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the line to the order line and the product it comes from.
    /// </summary>
    /// <param name="purchaseOrderItemId">The order line, or <see langword="null"/>.</param>
    /// <param name="productId">The product, or <see langword="null"/>.</param>
    public void SetSource(Guid? purchaseOrderItemId, Guid? productId)
    {
        PurchaseOrderItemId = purchaseOrderItemId;
        ProductId = productId;
    }
}
