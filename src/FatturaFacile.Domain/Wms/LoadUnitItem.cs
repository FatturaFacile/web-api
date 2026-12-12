// <copyright file="LoadUnitItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A quantity of a stock item (and lot) packed in a load unit, table "wms_load_unit_items" (Laravel "WmsLoadUnitItem").
/// </summary>
public sealed class LoadUnitItem : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LoadUnitItem"/> class.
    /// </summary>
    /// <param name="loadUnitId">The load unit.</param>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="lotId">The lot, if the item is lot tracked.</param>
    /// <param name="quantity">The quantity packed.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is not positive.</exception>
    public LoadUnitItem(Guid loadUnitId, Guid stockItemId, Guid? lotId, decimal quantity)
    {
        LoadUnitId = loadUnitId;
        StockItemId = stockItemId;
        LotId = lotId;
        Quantity = quantity > 0m
            ? quantity
            : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");
    }

    /// <summary>Initializes a new instance of the <see cref="LoadUnitItem"/> class for the persistence layer.</summary>
    private LoadUnitItem()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the load unit.</summary>
    public Guid LoadUnitId { get; private set; }

    /// <summary>Gets the stock item.</summary>
    public Guid StockItemId { get; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; private set; }

    /// <summary>Gets the quantity packed.</summary>
    public decimal Quantity { get; private set; }

    /// <summary>Changes the quantity packed.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is not positive.</exception>
    public void ChangeQuantity(decimal quantity) =>
        Quantity = quantity > 0m ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>Hands the content to another unit.</summary>
    /// <param name="loadUnitId">The unit.</param>
    public void MoveTo(Guid loadUnitId) => LoadUnitId = loadUnitId;

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
