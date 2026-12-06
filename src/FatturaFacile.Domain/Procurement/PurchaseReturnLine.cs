// <copyright file="PurchaseReturnLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// One line of a purchase return (table "purchase_return_lines").
/// </summary>
/// <param name="purchaseReturnId">The return.</param>
/// <param name="purchaseOrderLineId">The order line the goods were received for.</param>
/// <param name="quantityReturned">The quantity sent back.</param>
/// <param name="unitPrice">The unit price of the order line.</param>
/// <param name="lineTotal">The value of the line.</param>
public sealed class PurchaseReturnLine(Guid purchaseReturnId, Guid purchaseOrderLineId, decimal quantityReturned, decimal unitPrice, decimal lineTotal)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the return.
    /// </summary>
    public Guid PurchaseReturnId { get; } = purchaseReturnId;

    /// <summary>
    /// Gets the order line the goods were received for.
    /// </summary>
    public Guid PurchaseOrderLineId { get; } = purchaseOrderLineId;

    /// <summary>
    /// Gets the receipt line the goods were taken from.
    /// </summary>
    public Guid? PurchaseReceiptLineId { get; private set; }

    /// <summary>
    /// Gets the quantity sent back.
    /// </summary>
    public decimal QuantityReturned { get; } = quantityReturned;

    /// <summary>
    /// Gets the unit price of the order line.
    /// </summary>
    public decimal UnitPrice { get; } = unitPrice;

    /// <summary>
    /// Gets the value of the line.
    /// </summary>
    public decimal LineTotal { get; } = lineTotal;

    /// <summary>
    /// Gets the reason of the return of the line.
    /// </summary>
    public string? Reason { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the line to the receipt line it takes goods from and gives the reason.
    /// </summary>
    /// <param name="purchaseReceiptLineId">The receipt line.</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    public void Describe(Guid? purchaseReceiptLineId, string? reason)
    {
        PurchaseReceiptLineId = purchaseReceiptLineId;
        Reason = CatalogText.Optional(reason, ReasonMaxLength, nameof(reason));
    }
}
