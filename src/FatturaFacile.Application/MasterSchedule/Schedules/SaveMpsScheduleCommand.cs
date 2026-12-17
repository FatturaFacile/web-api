// <copyright file="SaveMpsScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MasterSchedule.Schedules;

/// <summary>Adds an item to a horizon, or changes its parameters when <see cref="Id"/> is set.</summary>
public sealed record SaveMpsScheduleCommand : ICommand<MpsScheduleDto>, ITransactionalRequest
{
    /// <summary>Gets the horizon of a new schedule.</summary>
    public Guid? HorizonId { get; init; }

    /// <summary>Gets the schedule to change.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid? MfgItemId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the lot sizing policy.</summary>
    public string? LotSizingPolicy { get; init; }

    /// <summary>Gets the fixed order quantity.</summary>
    public decimal? FixedOrderQty { get; init; }

    /// <summary>Gets the economic order quantity.</summary>
    public decimal? EoqQty { get; init; }

    /// <summary>Gets the buckets of a period order.</summary>
    public int? PeriodOrderBuckets { get; init; }

    /// <summary>Gets the minimum order quantity.</summary>
    public decimal? MinimumOrderQty { get; init; }

    /// <summary>Gets the order multiple.</summary>
    public decimal? OrderMultipleQty { get; init; }

    /// <summary>Gets the lead time.</summary>
    public int? LeadTimeDays { get; init; }

    /// <summary>Gets the safety stock.</summary>
    public decimal? SafetyStockQty { get; init; }

    /// <summary>Gets the opening stock; read from the warehouse when null.</summary>
    public decimal? InitialOnHandQty { get; init; }

    /// <summary>Gets the sales target share.</summary>
    public decimal? SalesQuotaSharePct { get; init; }
}
