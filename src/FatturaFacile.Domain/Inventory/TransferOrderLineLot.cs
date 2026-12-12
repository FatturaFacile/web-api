// <copyright file="TransferOrderLineLot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A lot (or the lot-less stock, when the lot is empty) that left the source warehouse for a transfer order line, and how much of it
/// has been received at the destination so far (table "transfer_order_line_lots").
/// </summary>
/// <param name="transferOrderLineId">The line.</param>
/// <param name="lotId">The lot, if any.</param>
/// <param name="quantityShipped">The quantity that left the source warehouse.</param>
public sealed class TransferOrderLineLot(Guid transferOrderLineId, Guid? lotId, decimal quantityShipped) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the line.
    /// </summary>
    public Guid TransferOrderLineId { get; } = transferOrderLineId;

    /// <summary>
    /// Gets the lot, if any.
    /// </summary>
    public Guid? LotId { get; } = lotId;

    /// <summary>
    /// Gets the quantity that left the source warehouse.
    /// </summary>
    public decimal QuantityShipped { get; private set; } = quantityShipped;

    /// <summary>
    /// Gets the quantity received at the destination.
    /// </summary>
    public decimal QuantityReceived { get; private set; }

    /// <summary>
    /// Gets the quantity settled by a manager after a discrepancy.
    /// </summary>
    public decimal QuantityResolved { get; private set; }

    /// <summary>
    /// Gets the quantity still on the transit bin.
    /// </summary>
    public decimal Open => QuantityShipped - QuantityReceived - QuantityResolved;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Adds a quantity that was shipped.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    public void AddShipped(decimal quantity) => QuantityShipped += quantity;

    /// <summary>
    /// Records a quantity taken out of the transit bin by a receipt.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    public void MarkReceived(decimal quantity) => QuantityReceived += quantity;

    /// <summary>
    /// Records a quantity taken out of the transit bin by the decision of a manager.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    public void MarkResolved(decimal quantity) => QuantityResolved += quantity;
}
