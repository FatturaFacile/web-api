// <copyright file="InventoryLandedCostReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A goods receipt a landed cost document is spread over (table "inventory_landed_cost_receipts").
/// </summary>
/// <param name="documentId">The landed cost document.</param>
/// <param name="purchaseReceiptId">The purchase receipt.</param>
public sealed class InventoryLandedCostReceipt(Guid documentId, Guid purchaseReceiptId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the landed cost document.</summary>
    public Guid DocumentId { get; } = documentId;

    /// <summary>Gets the purchase receipt.</summary>
    public Guid PurchaseReceiptId { get; } = purchaseReceiptId;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
