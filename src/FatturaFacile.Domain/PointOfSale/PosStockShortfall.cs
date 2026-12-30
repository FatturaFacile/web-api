// <copyright file="PosStockShortfall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>
/// Goods sold at a till beyond the stock on hand (table "pos_stock_shortfalls"). The open part is shown as missing stock and
/// is taken out of the next stock of the product that a sale of the warehouse finds.
/// </summary>
public sealed class PosStockShortfall : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order that sold the goods.</summary>
    public Guid PosOrderId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid WarehouseId { get; set; }

    /// <summary>Gets or sets the missing quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the part not yet taken out of later stock.</summary>
    public decimal OpenQuantity { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
