// <copyright file="MpsHorizonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>A planning horizon.</summary>
public sealed record MpsHorizonDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the horizon is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly HorizonStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly HorizonEnd { get; init; }

    /// <summary>Gets the anchor date.</summary>
    public DateOnly AnchorDate { get; init; }

    /// <summary>Gets the granularity.</summary>
    public string BucketGranularity { get; init; } = string.Empty;

    /// <summary>Gets the frozen days.</summary>
    public int FrozenTimeFenceDays { get; init; }

    /// <summary>Gets the slushy days.</summary>
    public int SlushyTimeFenceDays { get; init; }

    /// <summary>Gets the liquid days.</summary>
    public int LiquidTimeFenceDays { get; init; }

    /// <summary>Gets the consumption rule.</summary>
    public string NetDemandConsumptionRule { get; init; } = string.Empty;

    /// <summary>Gets the backward window.</summary>
    public int ConsumptionBackwardBuckets { get; init; }

    /// <summary>Gets the forward window.</summary>
    public int ConsumptionForwardBuckets { get; init; }

    /// <summary>Gets the factory calendar.</summary>
    public Guid? WorkingCalendarId { get; init; }

    /// <summary>Gets the last import.</summary>
    public DateTime? LastImportAt { get; init; }

    /// <summary>Gets the last recalculation.</summary>
    public DateTime? LastRecalculatedAt { get; init; }

    /// <summary>Gets the last release.</summary>
    public DateTime? ReleasedAt { get; init; }

    /// <summary>Gets the planned items, in the list only.</summary>
    public int? SchedulesCount { get; init; }
}
