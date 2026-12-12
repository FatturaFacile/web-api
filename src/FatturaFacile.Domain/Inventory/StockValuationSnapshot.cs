// <copyright file="StockValuationSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The valuation of one item in one warehouse on one day (Laravel "stock_valuation_snapshots"): the quantity on hand, the unit cost of the
/// valuation method and the total. A second capture on the same day replaces the figures.
/// </summary>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="stockItemId">The stock item.</param>
/// <param name="snapshotDate">The day of the snapshot.</param>
public sealed class StockValuationSnapshot(Guid warehouseId, Guid stockItemId, DateOnly snapshotDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The longest valuation method name.
    /// </summary>
    public const int MethodMaxLength = 30;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the item belongs to.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the day of the snapshot.
    /// </summary>
    public DateOnly SnapshotDate { get; } = snapshotDate;

    /// <summary>
    /// Gets the valuation method that was used.
    /// </summary>
    public string ValuationMethod { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the quantity on hand in the warehouse.
    /// </summary>
    public decimal QuantityOnHand { get; private set; }

    /// <summary>
    /// Gets the unit cost of the method.
    /// </summary>
    public decimal UnitCost { get; private set; }

    /// <summary>
    /// Gets the total valuation.
    /// </summary>
    public decimal TotalValuation { get; private set; }

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Records the figures of the snapshot.
    /// </summary>
    /// <param name="valuationMethod">The valuation method.</param>
    /// <param name="quantityOnHand">The quantity on hand.</param>
    /// <param name="unitCost">The unit cost.</param>
    /// <param name="totalValuation">The total valuation.</param>
    public void Record(string valuationMethod, decimal quantityOnHand, decimal unitCost, decimal totalValuation)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valuationMethod);
        ValuationMethod = valuationMethod;
        QuantityOnHand = quantityOnHand;
        UnitCost = unitCost;
        TotalValuation = totalValuation;
    }
}
