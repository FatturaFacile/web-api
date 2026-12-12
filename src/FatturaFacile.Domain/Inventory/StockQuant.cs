// <copyright file="StockQuant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The on-hand balance of one stock item (and lot) in one bin (table "stock_quants"); there is at most one quant per bin, item
/// and lot.
/// </summary>
/// <param name="warehouseBinId">The bin.</param>
/// <param name="stockItemId">The stock item.</param>
/// <param name="lotId">The lot, if the item is tracked by lot.</param>
public sealed class StockQuant(Guid warehouseBinId, Guid stockItemId, Guid? lotId) : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>
    /// Gets the version that refuses a concurrent change of the same stock record, whatever the database engine.
    /// </summary>
    public int LockVersion { get; }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the quant belongs to, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the bin.
    /// </summary>
    public Guid WarehouseBinId { get; } = warehouseBinId;

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the lot, if any.
    /// </summary>
    public Guid? LotId { get; } = lotId;

    /// <summary>
    /// Gets the quantity on hand.
    /// </summary>
    public decimal QuantityOnHand { get; private set; }

    /// <summary>
    /// Gets the quantity reserved.
    /// </summary>
    public decimal QuantityReserved { get; private set; }

    /// <summary>
    /// Gets the quantity that can still be allocated: what is on hand and not reserved, never negative.
    /// </summary>
    public decimal QuantityAvailable => Math.Max(0m, QuantityOnHand - QuantityReserved);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Scopes the quant to a company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Adds (or, with a negative quantity, removes) stock.
    /// </summary>
    /// <param name="quantity">The quantity to add.</param>
    public void Add(decimal quantity) => QuantityOnHand += quantity;

    /// <summary>
    /// Sets the reserved quantity.
    /// </summary>
    /// <param name="quantityReserved">The reserved quantity.</param>
    public void SetReserved(decimal quantityReserved) => QuantityReserved = quantityReserved;
}
