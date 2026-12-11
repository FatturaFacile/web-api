// <copyright file="StockReorderRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A min/max reorder rule (table "stock_reorder_rules"): when the stock an item has available in a warehouse falls to the reorder point,
/// the item should be replenished by the economic order quantity, or up to the maximum level when more is missing.
/// </summary>
/// <param name="warehouseId">The warehouse the rule watches.</param>
/// <param name="stockItemId">The item the rule watches.</param>
public sealed class StockReorderRule(Guid warehouseId, Guid stockItemId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The lead time of a rule that names none, in days.
    /// </summary>
    public const int DefaultLeadTimeDays = 7;

    /// <summary>
    /// The longest lead time a rule can take, in days.
    /// </summary>
    public const int MaxLeadTimeDays = 3650;

    private StockReorderRule()
        : this(Guid.Empty, Guid.Empty)
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning company, if any.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the warehouse the rule watches.
    /// </summary>
    public Guid WarehouseId { get; private set; } = warehouseId;

    /// <summary>
    /// Gets the item the rule watches.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the minimum stock level.
    /// </summary>
    public decimal MinStockLevel { get; private set; }

    /// <summary>
    /// Gets the available quantity at or below which the item needs replenishment.
    /// </summary>
    public decimal ReorderPoint { get; private set; }

    /// <summary>
    /// Gets the maximum stock level.
    /// </summary>
    public decimal MaxStockLevel { get; private set; }

    /// <summary>
    /// Gets the economic order quantity.
    /// </summary>
    public decimal EconomicOrderQuantity { get; private set; }

    /// <summary>
    /// Gets the lead time of the supplier, in days.
    /// </summary>
    public int LeadTimeDays { get; private set; } = DefaultLeadTimeDays;

    /// <summary>
    /// Gets the preferred supplier, if any.
    /// </summary>
    public Guid? PreferredSupplierId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a requisition is triggered automatically.
    /// </summary>
    public bool AutoTriggerRequisition { get; private set; } = true;

    /// <summary>
    /// Gets since when the available stock is below the minimum level, if it is.
    /// </summary>
    public DateTime? BelowMinimumSince { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the owning company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the warehouse the rule watches.
    /// </summary>
    /// <param name="newWarehouseId">The warehouse.</param>
    public void MoveTo(Guid newWarehouseId) => WarehouseId = newWarehouseId;

    /// <summary>
    /// Records since when the available stock is below the minimum level (or that it is not any more).
    /// </summary>
    /// <param name="since">The moment the stock fell below the minimum, or <see langword="null"/> when it is back above it.</param>
    public void TrackBelowMinimum(DateTime? since) => BelowMinimumSince = since;

    /// <summary>
    /// Sets the stock levels.
    /// </summary>
    /// <param name="minimum">The minimum stock level.</param>
    /// <param name="reorderPoint">The reorder point.</param>
    /// <param name="maximum">The maximum stock level.</param>
    /// <param name="economicOrderQuantity">The economic order quantity.</param>
    public void SetLevels(decimal minimum, decimal reorderPoint, decimal maximum, decimal economicOrderQuantity)
    {
        MinStockLevel = minimum;
        ReorderPoint = reorderPoint;
        MaxStockLevel = maximum;
        EconomicOrderQuantity = economicOrderQuantity;
    }

    /// <summary>
    /// Sets how the replenishment is supplied.
    /// </summary>
    /// <param name="leadTimeDays">The lead time in days.</param>
    /// <param name="preferredSupplierId">The preferred supplier.</param>
    /// <param name="autoTriggerRequisition">Whether a requisition is triggered automatically.</param>
    public void SetSupply(int leadTimeDays, Guid? preferredSupplierId, bool autoTriggerRequisition)
    {
        LeadTimeDays = leadTimeDays;
        PreferredSupplierId = preferredSupplierId;
        AutoTriggerRequisition = autoTriggerRequisition;
    }
}
