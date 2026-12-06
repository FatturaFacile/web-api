// <copyright file="GoodsReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// The receipt of goods against a purchase order (table "goods_receipts"; the "bollettino d'entrata"). The number comes
/// from the gapless "goods_receipt" series.
/// </summary>
/// <param name="supplierId">The supplier contact.</param>
/// <param name="receiptNumber">The number taken from the receipt series.</param>
/// <param name="date">The receipt date.</param>
public sealed class GoodsReceipt(Guid supplierId, string receiptNumber, DateOnly date) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the receipt number.
    /// </summary>
    public const int NumberMaxLength = 255;

    /// <summary>
    /// The maximum length of the notes a request may send.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the supplier contact.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the purchase order the goods were received against.
    /// </summary>
    public Guid? PurchaseOrderId { get; private set; }

    /// <summary>
    /// Gets the number taken from the receipt series.
    /// </summary>
    public string ReceiptNumber { get; } = CatalogText.Required(receiptNumber, NumberMaxLength, nameof(receiptNumber));

    /// <summary>
    /// Gets the receipt date.
    /// </summary>
    public DateOnly Date { get; } = date;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the receipt to its purchase order.
    /// </summary>
    /// <param name="purchaseOrderId">The purchase order, or <see langword="null"/>.</param>
    public void SetPurchaseOrder(Guid? purchaseOrderId) => PurchaseOrderId = purchaseOrderId;

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));
}
