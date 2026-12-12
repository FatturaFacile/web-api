// <copyright file="TransferOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One item of a transfer order (table "transfer_order_lines"): the requested quantity (optionally of one lot), what left the source
/// warehouse and what reached the destination so far. The lots that were shipped are kept per line, so the receipt puts back exactly
/// the lots that travelled.
/// </summary>
/// <param name="transferOrderId">The order.</param>
/// <param name="stockItemId">The item.</param>
/// <param name="lotId">The lot, if the line asks for one.</param>
/// <param name="quantity">The requested quantity.</param>
public sealed class TransferOrderLine(Guid transferOrderId, Guid stockItemId, Guid? lotId, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the discrepancy reason.
    /// </summary>
    public const int ReasonMaxLength = 500;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the order.
    /// </summary>
    public Guid TransferOrderId { get; } = transferOrderId;

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the lot the line asks for, if any.
    /// </summary>
    public Guid? LotId { get; } = lotId;

    /// <summary>
    /// Gets the requested quantity.
    /// </summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>
    /// Gets the quantity that left the source warehouse.
    /// </summary>
    public decimal QuantityShipped { get; private set; }

    /// <summary>
    /// Gets the quantity received in good condition.
    /// </summary>
    public decimal QuantityReceived { get; private set; }

    /// <summary>
    /// Gets the quantity that arrived damaged.
    /// </summary>
    public decimal QuantityDamaged { get; private set; }

    /// <summary>
    /// Gets the quantity missing or damaged at the end of the receipts.
    /// </summary>
    public decimal DiscrepancyQty { get; private set; }

    /// <summary>
    /// Gets the reason of the discrepancy, if any.
    /// </summary>
    public string? DiscrepancyReason { get; private set; }

    /// <summary>
    /// Gets the units shipped and not yet accounted for: not received in good condition and not reported damaged.
    /// </summary>
    public decimal Outstanding => QuantityShipped - QuantityReceived - QuantityDamaged;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records that the whole requested quantity left the source warehouse.
    /// </summary>
    public void Ship() => QuantityShipped = Quantity;

    /// <summary>
    /// Records a receipt of the line.
    /// </summary>
    /// <param name="good">The units received in good condition.</param>
    /// <param name="damaged">The units that arrived damaged.</param>
    /// <param name="reason">The reason of the discrepancy; the previous one when <see langword="null"/>.</param>
    public void Receive(decimal good, decimal damaged, string? reason)
    {
        QuantityReceived += good;
        QuantityDamaged += damaged;
        DiscrepancyReason = reason ?? DiscrepancyReason;
    }

    /// <summary>
    /// Records the discrepancy at the end of the receipts.
    /// </summary>
    /// <param name="variance">The units missing or damaged.</param>
    public void Settle(decimal variance)
    {
        DiscrepancyQty = variance;
        DiscrepancyReason = variance > 0m ? DiscrepancyReason : null;
    }
}
