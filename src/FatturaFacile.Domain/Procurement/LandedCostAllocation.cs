// <copyright file="LandedCostAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The share of a landed cost that goes to one goods receipt line (table "procurement_landed_cost_allocations").
/// </summary>
/// <param name="landedCostId">The landed cost.</param>
/// <param name="purchaseReceiptId">The receipt of the line.</param>
/// <param name="purchaseReceiptLineId">The receipt line.</param>
/// <param name="basisValue">The basis the share was computed on (four decimals).</param>
/// <param name="allocatedAmount">The share (two decimals).</param>
public sealed class LandedCostAllocation(Guid landedCostId, Guid purchaseReceiptId, Guid purchaseReceiptLineId, decimal basisValue, decimal allocatedAmount)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the landed cost.
    /// </summary>
    public Guid LandedCostId { get; } = landedCostId;

    /// <summary>
    /// Gets the receipt of the line.
    /// </summary>
    public Guid PurchaseReceiptId { get; } = purchaseReceiptId;

    /// <summary>
    /// Gets the receipt line.
    /// </summary>
    public Guid PurchaseReceiptLineId { get; } = purchaseReceiptLineId;

    /// <summary>
    /// Gets the stock item that capitalised the share (always empty here: the inventory module is not ported).
    /// </summary>
    public Guid? StockItemId { get; }

    /// <summary>
    /// Gets the basis the share was computed on.
    /// </summary>
    public decimal BasisValue { get; } = basisValue;

    /// <summary>
    /// Gets the share of the cost.
    /// </summary>
    public decimal AllocatedAmount { get; } = allocatedAmount;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
