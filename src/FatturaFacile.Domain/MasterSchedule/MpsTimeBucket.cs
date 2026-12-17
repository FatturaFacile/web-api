// <copyright file="MpsTimeBucket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MasterSchedule;

/// <summary>One cell of the schedule matrix: an item in a period.</summary>
public sealed class MpsTimeBucket : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the item schedule.</summary>
    public Guid ScheduleId { get; set; }

    /// <summary>Gets or sets the horizon.</summary>
    public Guid HorizonId { get; set; }

    /// <summary>Gets or sets the position in the horizon.</summary>
    public int BucketIndex { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the working days.</summary>
    public int WorkingDaysCount { get; set; }

    /// <summary>Gets or sets the time fence zone.</summary>
    public string TimeFenceZone { get; set; } = MpsVocabulary.Liquid;

    /// <summary>Gets or sets a value indicating whether the receipt is not recalculated.</summary>
    public bool IsFrozen { get; set; }

    /// <summary>Gets or sets a value indicating whether a planner locked the bucket.</summary>
    public bool IsManuallyLocked { get; set; }

    /// <summary>Gets or sets the forecast.</summary>
    public decimal ForecastDemandQty { get; set; }

    /// <summary>Gets or sets a value indicating whether the forecast was typed.</summary>
    public bool ForecastIsManual { get; set; }

    /// <summary>Gets or sets the confirmed customer orders.</summary>
    public decimal FirmSalesOrderQty { get; set; }

    /// <summary>Gets or sets the forecast consumed by orders.</summary>
    public decimal ConsumedForecastQty { get; set; }

    /// <summary>Gets or sets the net demand.</summary>
    public decimal NetDemandQty { get; set; }

    /// <summary>Gets or sets the suggested receipt.</summary>
    public decimal SuggestedMpsReceiptQty { get; set; }

    /// <summary>Gets or sets the confirmed receipt.</summary>
    public decimal? ConfirmedMpsReceiptQty { get; set; }

    /// <summary>Gets or sets a value indicating whether the receipt was typed.</summary>
    public bool ConfirmedIsManual { get; set; }

    /// <summary>Gets or sets the projected available balance.</summary>
    public decimal ProjectedAvailableBalancePab { get; set; }

    /// <summary>Gets or sets the available to promise.</summary>
    public decimal? AvailableToPromiseAtp { get; set; }

    /// <summary>Gets or sets the note of the last management override.</summary>
    public string? OverrideReason { get; set; }

    /// <summary>Gets or sets the release time.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
