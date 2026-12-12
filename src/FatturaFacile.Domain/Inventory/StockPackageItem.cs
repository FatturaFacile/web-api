// <copyright file="StockPackageItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// What a package holds (table "stock_package_items"): a quantity of an item and lot.
/// </summary>
/// <param name="stockPackageId">The package.</param>
/// <param name="stockItemId">The stock item.</param>
/// <param name="lotId">The lot, if any.</param>
/// <param name="quantity">The quantity.</param>
/// <param name="netWeightKg">The weight of the quantity in kilograms.</param>
public sealed class StockPackageItem(Guid stockPackageId, Guid stockItemId, Guid? lotId, decimal quantity, decimal netWeightKg) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the package.</summary>
    public Guid StockPackageId { get; } = stockPackageId;

    /// <summary>Gets the stock item.</summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; } = lotId;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>Gets the weight of the quantity in kilograms.</summary>
    public decimal NetWeightKg { get; } = netWeightKg;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
