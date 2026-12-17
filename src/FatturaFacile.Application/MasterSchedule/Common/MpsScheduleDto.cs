// <copyright file="MpsScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>An item schedule.</summary>
public sealed record MpsScheduleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the horizon.</summary>
    public Guid HorizonId { get; init; }

    /// <summary>Gets the manufacturing item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the lot sizing policy.</summary>
    public string LotSizingPolicy { get; init; } = string.Empty;

    /// <summary>Gets the fixed order quantity.</summary>
    public decimal FixedOrderQty { get; init; }

    /// <summary>Gets the economic order quantity.</summary>
    public decimal EoqQty { get; init; }

    /// <summary>Gets the buckets of a period order.</summary>
    public int PeriodOrderBuckets { get; init; }

    /// <summary>Gets the minimum order quantity.</summary>
    public decimal MinimumOrderQty { get; init; }

    /// <summary>Gets the order multiple.</summary>
    public decimal OrderMultipleQty { get; init; }

    /// <summary>Gets the lead time.</summary>
    public int LeadTimeDays { get; init; }

    /// <summary>Gets the safety stock.</summary>
    public decimal SafetyStockQty { get; init; }

    /// <summary>Gets the opening stock.</summary>
    public decimal InitialOnHandQty { get; init; }

    /// <summary>Gets the own consumption rule.</summary>
    public string? NetDemandConsumptionRule { get; init; }

    /// <summary>Gets the sales target share.</summary>
    public decimal SalesQuotaSharePct { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the warehouse name, in the matrix only.</summary>
    public string? WarehouseName { get; init; }

    /// <summary>Gets the item code, in the matrix only.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name, in the matrix only.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the unit of measure, in the matrix only.</summary>
    public string? Uom { get; init; }
}
