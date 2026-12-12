// <copyright file="InventoryCostLayerConsumption.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// What an issue took from a cost layer (table "inventory_cost_layer_consumptions"): the trace of the cost of goods sold of a stock
/// movement.
/// </summary>
/// <param name="layerId">The cost layer.</param>
/// <param name="stockItemId">The stock item.</param>
/// <param name="issueMovementId">The stock movement that issued the stock.</param>
/// <param name="quantity">The quantity taken from the layer.</param>
/// <param name="unitCost">The cost of a unit.</param>
/// <param name="cogsAmount">The cost of the quantity.</param>
/// <param name="consumedAt">When the stock was consumed (UTC).</param>
public sealed class InventoryCostLayerConsumption(Guid layerId, Guid stockItemId, Guid issueMovementId, decimal quantity, decimal unitCost, decimal cogsAmount, DateTime consumedAt)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company, if any.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the cost layer.
    /// </summary>
    public Guid LayerId { get; } = layerId;

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the stock movement that issued the stock.
    /// </summary>
    public Guid IssueMovementId { get; } = issueMovementId;

    /// <summary>
    /// Gets the quantity taken from the layer.
    /// </summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>
    /// Gets the cost of a unit.
    /// </summary>
    public decimal UnitCost { get; } = unitCost;

    /// <summary>
    /// Gets the cost of the quantity.
    /// </summary>
    public decimal CogsAmount { get; } = cogsAmount;

    /// <summary>
    /// Gets when the stock was consumed (UTC).
    /// </summary>
    public DateTime ConsumedAt { get; } = consumedAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Scopes the consumption to a company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
