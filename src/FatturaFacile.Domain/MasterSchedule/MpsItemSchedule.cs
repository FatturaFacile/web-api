// <copyright file="MpsItemSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MasterSchedule;

/// <summary>An item planned in a horizon, with its lot sizing and stock parameters.</summary>
public sealed class MpsItemSchedule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the horizon.</summary>
    public Guid HorizonId { get; set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid MfgItemId { get; set; }

    /// <summary>Gets or sets the catalog product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the lot sizing policy.</summary>
    public string LotSizingPolicy { get; set; } = MpsVocabulary.LotForLot;

    /// <summary>Gets or sets the fixed order quantity.</summary>
    public decimal FixedOrderQty { get; set; }

    /// <summary>Gets or sets the economic order quantity.</summary>
    public decimal EoqQty { get; set; }

    /// <summary>Gets or sets the buckets covered by a period order.</summary>
    public int PeriodOrderBuckets { get; set; } = 1;

    /// <summary>Gets or sets the minimum order quantity.</summary>
    public decimal MinimumOrderQty { get; set; }

    /// <summary>Gets or sets the order multiple.</summary>
    public decimal OrderMultipleQty { get; set; }

    /// <summary>Gets or sets the lead time.</summary>
    public int LeadTimeDays { get; set; }

    /// <summary>Gets or sets the safety stock.</summary>
    public decimal SafetyStockQty { get; set; }

    /// <summary>Gets or sets the opening stock.</summary>
    public decimal InitialOnHandQty { get; set; }

    /// <summary>Gets or sets the consumption rule overriding the one of the horizon.</summary>
    public string? NetDemandConsumptionRule { get; set; }

    /// <summary>Gets or sets the share of the sales targets taken by the item.</summary>
    public decimal SalesQuotaSharePct { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = MpsVocabulary.Draft;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
