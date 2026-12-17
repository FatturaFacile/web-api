// <copyright file="MpsPlanningHorizon.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MasterSchedule;

/// <summary>The window, buckets and time fences of a master production schedule.</summary>
public sealed class MpsPlanningHorizon : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the horizon is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly HorizonStart { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly HorizonEnd { get; set; }

    /// <summary>Gets or sets the day the time fences start from.</summary>
    public DateOnly AnchorDate { get; set; }

    /// <summary>Gets or sets the bucket granularity.</summary>
    public string BucketGranularity { get; set; } = MpsVocabulary.Weekly;

    /// <summary>Gets or sets the days of the frozen zone.</summary>
    public int FrozenTimeFenceDays { get; set; }

    /// <summary>Gets or sets the days of the slushy zone.</summary>
    public int SlushyTimeFenceDays { get; set; }

    /// <summary>Gets or sets the days of the liquid zone.</summary>
    public int LiquidTimeFenceDays { get; set; }

    /// <summary>Gets or sets the forecast consumption rule.</summary>
    public string NetDemandConsumptionRule { get; set; } = MpsVocabulary.MaxOfForecastOrActual;

    /// <summary>Gets or sets the backward consumption window.</summary>
    public int ConsumptionBackwardBuckets { get; set; } = 1;

    /// <summary>Gets or sets the forward consumption window.</summary>
    public int ConsumptionForwardBuckets { get; set; } = 1;

    /// <summary>Gets or sets the factory calendar.</summary>
    public Guid? WorkingCalendarId { get; set; }

    /// <summary>Gets or sets the last demand import.</summary>
    public DateTime? LastImportAt { get; set; }

    /// <summary>Gets or sets the last recalculation.</summary>
    public DateTime? LastRecalculatedAt { get; set; }

    /// <summary>Gets or sets the last release.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
